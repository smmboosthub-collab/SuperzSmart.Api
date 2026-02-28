using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperzSmart.Api.Data;
using SuperzSmart.Api.Dtos;
using SuperzSmart.Api.Helpers;
using SuperzSmart.Api.Models;

namespace SuperzSmart.Api.Controllers
{
    [Authorize(Roles = "Admin,Manager,Employee")]
    [ApiController]
    [Route("api/sales")]
    public class SalesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public SalesController(AppDbContext db) => _db = db;

        // ✅ Current available stock from StockLedger
        private async Task<decimal> GetAvailableStock(int productId)
        {
            var qtyIn = await _db.StockLedger
                .Where(x => x.ProductId == productId)
                .SumAsync(x => (decimal?)x.QtyIn) ?? 0m;

            var qtyOut = await _db.StockLedger
                .Where(x => x.ProductId == productId)
                .SumAsync(x => (decimal?)x.QtyOut) ?? 0m;

            return qtyIn - qtyOut;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSaleDto dto)
        {
            var userId = UserContext.GetUserId(User);
            if (userId == 0) return Unauthorized();

            if (dto.Items == null || dto.Items.Count == 0)
                return BadRequest("Sale must contain at least 1 item.");

            foreach (var item in dto.Items)
                if (item.Quantity <= 0) return BadRequest("Quantity must be > 0.");

            // ✅ STOCK VALIDATION (before doing anything)
            foreach (var item in dto.Items)
            {
                var available = await GetAvailableStock(item.ProductId);
                if (item.Quantity > available)
                {
                    return BadRequest(new
                    {
                        message = "Insufficient stock",
                        productId = item.ProductId,
                        availableQty = available,
                        requestedQty = item.Quantity
                    });
                }
            }

            using var trx = await _db.Database.BeginTransactionAsync();

            try
            {
                var total = dto.Items.Sum(x => x.Quantity * x.UnitPrice);
                var net = total - dto.Discount;
                if (net < 0) return BadRequest("Discount cannot be greater than total.");

                // ✅ If customerId exists => CREDIT SALE (check limit)
                if (dto.CustomerId.HasValue)
                {
                    var customerId = dto.CustomerId.Value;

                    var acc = await _db.CustomerCreditAccounts
                        .AsNoTracking()
                        .FirstOrDefaultAsync(x => x.CustomerId == customerId);

                    if (acc == null)
                        return BadRequest("Credit account not found for this customer.");

                    var totals = await _db.CustomerCreditTransactions
                        .Where(x => x.CustomerId == customerId)
                        .GroupBy(x => x.CustomerId)
                        .Select(g => new
                        {
                            Debit = g.Sum(x => x.Debit),
                            Credit = g.Sum(x => x.Credit)
                        })
                        .FirstOrDefaultAsync();

                    var debit = totals?.Debit ?? 0m;
                    var credit = totals?.Credit ?? 0m;

                    var currentBalance = acc.OpeningBalance + debit - credit;
                    var remainingLimit = acc.CreditLimit - currentBalance;

                    if (net > remainingLimit)
                    {
                        return BadRequest(new
                        {
                            message = "Credit limit exceeded",
                            creditLimit = acc.CreditLimit,
                            currentBalance,
                            remainingLimit,
                            requested = net
                        });
                    }
                }

                // ✅ Create Sale
                var sale = new Sale
                {
                    SaleDate = dto.SaleDate,
                    CreatedBy = userId,
                    Discount = dto.Discount,
                    TotalAmount = total,
                    CustomerId = dto.CustomerId
                };

                _db.Sales.Add(sale);
                await _db.SaveChangesAsync(); // get SaleId

                // ✅ Sale Items + StockLedger (QtyOut)
                foreach (var item in dto.Items)
                {
                    _db.SaleItems.Add(new SaleItem
                    {
                        SaleId = sale.SaleId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice
                    });

                    // ✅ Average purchase cost for this product (COGS)
                    var avgCost = await _db.PurchaseItems
                        .Where(p => p.ProductId == item.ProductId)
                        .Select(p => (decimal?)p.UnitCost)
                        .AverageAsync() ?? 0m;

                    _db.StockLedger.Add(new StockLedger
                    {
                        ProductId = item.ProductId,
                        TranDate = dto.SaleDate,
                        TranType = "SALE",
                        RefTable = "Sales",
                        RefId = sale.SaleId,
                        QtyIn = 0,
                        QtyOut = item.Quantity,
                        UnitCost = avgCost,      // ✅ COST (not selling price)
                        CreatedBy = userId
                    });
                }

                // ✅ If credit sale, insert CreditTransaction (Debit)
                if (dto.CustomerId.HasValue)
                {
                    _db.CustomerCreditTransactions.Add(new CustomerCreditTransaction
                    {
                        CustomerId = dto.CustomerId.Value,
                        TranDate = dto.SaleDate,
                        TranType = "SALE",
                        RefSaleId = sale.SaleId,
                        Debit = net,
                        Credit = 0,
                        CreatedBy = userId,
                        Notes = "Credit sale"
                    });
                }

                await _db.SaveChangesAsync();
                await trx.CommitAsync();

                return Ok(new
                {
                    saleId = sale.SaleId,
                    isCredit = dto.CustomerId.HasValue,
                    totalAmount = total,
                    discount = dto.Discount,
                    netAmount = net,
                    message = "Sale saved successfully"
                });
            }
            catch (Exception ex)
            {
                await trx.RollbackAsync();
                return StatusCode(500, new
                {
                    message = "Error saving sale",
                    error = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }
    }
}