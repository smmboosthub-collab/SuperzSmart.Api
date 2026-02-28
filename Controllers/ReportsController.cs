using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperzSmart.Api.Data;

namespace SuperzSmart.Api.Controllers
{
    [Authorize(Roles = "Admin,Manager,Accountant")]
    [ApiController]
    [Route("api/reports")]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ReportsController(AppDbContext db) => _db = db;

        // GET api/reports/profit-loss?from=2026-02-01&to=2026-02-28
        [HttpGet("profit-loss")]
        public async Task<IActionResult> ProfitLoss([FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            if (to < from)
                return BadRequest("Invalid date range. 'to' must be greater than or equal to 'from'.");

            // Inclusive end-date (to 23:59:59...)
            var start = from.Date;
            var endExclusive = to.Date.AddDays(1);

            // Income: Sales net = TotalAmount - Discount
            var sales = await _db.Sales
                .AsNoTracking()
                .Where(s => s.SaleDate >= start && s.SaleDate < endExclusive)
                .Select(s => new { s.TotalAmount, s.Discount })
                .ToListAsync();

            var grossSales = sales.Sum(x => x.TotalAmount);
            var discounts = sales.Sum(x => x.Discount);
            var netSales = grossSales - discounts;

            // Expenses in range
            var expenses = await _db.Expenses
                .AsNoTracking()
                .Where(e => e.ExpenseDate >= start && e.ExpenseDate < endExclusive)
                .SumAsync(e => (decimal?)e.Amount) ?? 0m;

            // COGS: sum of (QtyOut * UnitCost) for SALE rows
            var cogs = await _db.StockLedger
                .AsNoTracking()
                .Where(x => x.TranType == "SALE"
                    && x.TranDate >= start && x.TranDate < endExclusive)
                .SumAsync(x => (decimal?)(x.QtyOut * (x.UnitCost ?? 0m))) ?? 0m;

            var profit = netSales - cogs - expenses;

            return Ok(new
            {
                from = start,
                to = to.Date,
                grossSales,
                discounts,
                netSales,
                cogs,
                expenses,
                profit
            });
        }

        // Optional: GET api/reports/sales-summary?from=2026-02-01&to=2026-02-28
        [HttpGet("sales-summary")]
        public async Task<IActionResult> SalesSummary([FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            if (to < from)
                return BadRequest("Invalid date range. 'to' must be greater than or equal to 'from'.");

            var start = from.Date;
            var endExclusive = to.Date.AddDays(1);

            var data = await _db.Sales
                .AsNoTracking()
                .Where(s => s.SaleDate >= start && s.SaleDate < endExclusive)
                .GroupBy(s => s.SaleDate.Date)
                .Select(g => new
                {
                    date = g.Key,
                    grossSales = g.Sum(x => x.TotalAmount),
                    discounts = g.Sum(x => x.Discount),
                    netSales = g.Sum(x => x.TotalAmount - x.Discount),
                    count = g.Count()
                })
                .OrderBy(x => x.date)
                .ToListAsync();

            return Ok(data);
        }
    }
}
