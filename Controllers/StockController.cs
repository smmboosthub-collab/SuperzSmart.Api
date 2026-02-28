using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperzSmart.Api.Data;

namespace SuperzSmart.Api.Controllers
{
    [Authorize(Roles = "Admin,Manager,Accountant")]
    [ApiController]
    [Route("api/stock")]
    public class StockController : ControllerBase
    {
        private readonly AppDbContext _db;
        public StockController(AppDbContext db) => _db = db;

        // GET api/stock/current
        [HttpGet("current")]
        public async Task<IActionResult> CurrentStock()
        {
            // Available stock = sum(QtyIn) - sum(QtyOut)
            var stock = await _db.StockLedger
                .AsNoTracking()
                .GroupBy(x => x.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    QtyIn = g.Sum(x => (decimal?)x.QtyIn) ?? 0m,
                    QtyOut = g.Sum(x => (decimal?)x.QtyOut) ?? 0m
                })
                .ToListAsync();

            var productIds = stock.Select(x => x.ProductId).ToList();

            var products = await _db.Products
                .AsNoTracking()
                .Where(p => productIds.Contains(p.ProductId))
                .Select(p => new { p.ProductId, p.Name })
                .ToListAsync();

            // Avg purchase cost for valuation
            var avgCosts = await _db.PurchaseItems
                .AsNoTracking()
                .Where(pi => productIds.Contains(pi.ProductId))
                .GroupBy(pi => pi.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    AvgCost = g.Average(x => (decimal?)x.UnitCost) ?? 0m
                })
                .ToListAsync();

            var result = stock.Select(s =>
            {
                var p = products.FirstOrDefault(x => x.ProductId == s.ProductId);
                var c = avgCosts.FirstOrDefault(x => x.ProductId == s.ProductId);

                var available = s.QtyIn - s.QtyOut;
                var avgCost = c?.AvgCost ?? 0m;
                var stockValue = available * avgCost;

                return new
                {
                    productId = s.ProductId,
                    productName = p?.Name ?? "(Unknown)",
                    qtyIn = s.QtyIn,
                    qtyOut = s.QtyOut,
                    availableQty = available,
                    avgCost,
                    stockValue
                };
            })
            .OrderBy(x => x.productName)
            .ToList();

            return Ok(result);
        }

        // GET api/stock/available?productId=1
        [HttpGet("available")]
        public async Task<IActionResult> Available([FromQuery] int productId)
        {
            if (productId <= 0) return BadRequest("productId is required.");

            var qtyIn = await _db.StockLedger
                .AsNoTracking()
                .Where(x => x.ProductId == productId)
                .SumAsync(x => (decimal?)x.QtyIn) ?? 0m;

            var qtyOut = await _db.StockLedger
                .AsNoTracking()
                .Where(x => x.ProductId == productId)
                .SumAsync(x => (decimal?)x.QtyOut) ?? 0m;

            return Ok(new
            {
                productId,
                availableQty = qtyIn - qtyOut
            });
        }
    }
}