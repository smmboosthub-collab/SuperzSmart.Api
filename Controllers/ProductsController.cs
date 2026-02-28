using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperzSmart.Api.Data;
using SuperzSmart.Api.Models;

namespace SuperzSmart.Api.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ProductsController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _db.Products.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product model)
        {
            _db.Products.Add(model);
            await _db.SaveChangesAsync();
            return Ok(model);
        }
    }
}
