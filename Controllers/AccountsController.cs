using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperzSmart.Api.Data;

namespace SuperzSmart.Api.Controllers
{
    [ApiController]
    [Route("api/accounts")]
    public class AccountsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AccountsController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _db.ChartOfAccounts
                .AsNoTracking()
                .OrderBy(a => a.Code)
                .ToListAsync();

            return Ok(data);
        }
    }
}
