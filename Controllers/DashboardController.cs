using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperzSmart.Api.Data;

namespace SuperzSmart.Api.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _db;
        public DashboardController(AppDbContext db) => _db = db;

        // GET api/dashboard/summary?date=2026-02-19
        [HttpGet("summary")]
        public async Task<IActionResult> Summary([FromQuery] DateTime date)
        {
            var start = date.Date;
            var endExclusive = start.AddDays(1);

            // ---- Sales (gross/discount/net) ----
            var salesRows = await _db.Sales
                .AsNoTracking()
                .Where(s => s.SaleDate >= start && s.SaleDate < endExclusive)
                .Select(s => new { s.TotalAmount, s.Discount })
                .ToListAsync();

            var grossSales = salesRows.Sum(x => x.TotalAmount);
            var discounts = salesRows.Sum(x => x.Discount);
            var netSales = grossSales - discounts;

            // ---- COGS (from StockLedger SALE rows) ----
            var cogs = await _db.StockLedger
                .AsNoTracking()
                .Where(x => x.TranType == "SALE" && x.TranDate >= start && x.TranDate < endExclusive)
                .SumAsync(x => (decimal?)(x.QtyOut * (x.UnitCost ?? 0m))) ?? 0m;

            // ---- Expenses ----
            var expenses = await _db.Expenses
                .AsNoTracking()
                .Where(e => e.ExpenseDate >= start && e.ExpenseDate < endExclusive)
                .SumAsync(e => (decimal?)e.Amount) ?? 0m;

            var profit = netSales - cogs - expenses;

            // ---- Total Credit Outstanding (all customers) ----
            // Outstanding = sum(debit - credit) + sum(openingBalance)
            var openingTotal = await _db.CustomerCreditAccounts
                .AsNoTracking()
                .SumAsync(x => (decimal?)x.OpeningBalance) ?? 0m;

            var creditTotals = await _db.CustomerCreditTransactions
                .AsNoTracking()
                .GroupBy(x => 1)
                .Select(g => new
                {
                    Debit = g.Sum(x => x.Debit),
                    Credit = g.Sum(x => x.Credit)
                })
                .FirstOrDefaultAsync();

            var creditDebit = creditTotals?.Debit ?? 0m;
            var creditCredit = creditTotals?.Credit ?? 0m;

            var totalCreditOutstanding = openingTotal + creditDebit - creditCredit;

            // ---- Top products sold today (by quantity) ----
            var topProducts = await _db.SaleItems
                .AsNoTracking()
                .Where(i => i.Sale != null && i.Sale.SaleDate >= start && i.Sale.SaleDate < endExclusive)
                .GroupBy(i => i.ProductId)
                .Select(g => new
                {
                    productId = g.Key,
                    qty = g.Sum(x => x.Quantity),
                    amount = g.Sum(x => x.Quantity * x.UnitPrice)
                })
                .OrderByDescending(x => x.qty)
                .Take(5)
                .ToListAsync();

            // Add product names
            var productIds = topProducts.Select(x => x.productId).ToList();

            var productNames = await _db.Products
                .AsNoTracking()
                .Where(p => productIds.Contains(p.ProductId))
                .Select(p => new { p.ProductId, p.Name })
                .ToDictionaryAsync(x => x.ProductId, x => x.Name);

            var topProductsWithNames = topProducts.Select(x => new
            {
                x.productId,
                name = productNames.ContainsKey(x.productId) ? productNames[x.productId] : "Unknown",
                x.qty,
                x.amount
            });

            return Ok(new
            {
                date = start,
                sales = new { grossSales, discounts, netSales },
                cogs,
                expenses,
                profit,
                totalCreditOutstanding,
                topProducts = topProductsWithNames
            });
        }
    }
}
