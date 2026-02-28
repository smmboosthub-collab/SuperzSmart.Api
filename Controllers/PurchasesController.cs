using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperzSmart.Api.Data;
using SuperzSmart.Api.Dtos;
using SuperzSmart.Api.Models;
using Microsoft.AspNetCore.Authorization;

namespace SuperzSmart.Api.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    [ApiController]
    [Route("api/purchases")]
    public class PurchasesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public PurchasesController(AppDbContext db) => _db = db;

        // GET: api/purchases (list)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var purchases = await _db.Purchases
                .AsNoTracking()
                .Include(p => p.Supplier)
                .Include(p => p.Items!)
                    .ThenInclude(i => i.Product)
                .OrderByDescending(p => p.PurchaseDate)
                .ToListAsync();

            return Ok(purchases);
        }

        // POST: api/purchases (create purchase + items + stock ledger)
        [HttpPost]
        public async Task<IActionResult> Create(CreatePurchaseDto dto)
        {
            if (dto.Items == null || dto.Items.Count == 0)
                return BadRequest("Purchase must contain at least 1 item.");

            // Basic validation
            foreach (var item in dto.Items)
            {
                if (item.Quantity <= 0) return BadRequest("Quantity must be > 0.");
                if (item.UnitCost < 0) return BadRequest("UnitCost must be >= 0.");
            }

            using var trx = await _db.Database.BeginTransactionAsync();

            try
            {
                var purchase = new Purchase
                {
                    SupplierId = dto.SupplierId,
                    InvoiceNo = dto.InvoiceNo,
                    PurchaseDate = dto.PurchaseDate,
                    CreatedBy = dto.CreatedBy,
                    Notes = dto.Notes,
                    Items = new List<PurchaseItem>()
                };

                _db.Purchases.Add(purchase);
                await _db.SaveChangesAsync(); // to get PurchaseId

                // Add items + stock ledger
                foreach (var it in dto.Items)
                {
                    var purchaseItem = new PurchaseItem
                    {
                        PurchaseId = purchase.PurchaseId,
                        ProductId = it.ProductId,
                        Quantity = it.Quantity,
                        UnitCost = it.UnitCost
                    };
                    _db.PurchaseItems.Add(purchaseItem);

                    var ledger = new StockLedger
                    {
                        ProductId = it.ProductId,
                        TranDate = dto.PurchaseDate,
                        TranType = "PURCHASE",
                        RefTable = "Purchases",
                        RefId = purchase.PurchaseId,
                        QtyIn = it.Quantity,
                        QtyOut = 0,
                        UnitCost = it.UnitCost,
                        CreatedBy = dto.CreatedBy,
                        Notes = dto.Notes
                    };
                    _db.StockLedger.Add(ledger);
                }

                await _db.SaveChangesAsync();
                await trx.CommitAsync();

                return Ok(new { purchaseId = purchase.PurchaseId, message = "Purchase saved successfully" });
            }
            catch (Exception ex)
            {
                await trx.RollbackAsync();

                return StatusCode(500, new
                {
                    message = "Error saving purchase",
                    error = ex.Message,
                    inner = ex.InnerException?.Message,
                    inner2 = ex.InnerException?.InnerException?.Message
                });
            }

        }
    }
}
