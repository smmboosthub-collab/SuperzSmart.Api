using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperzSmart.Api.Data;

namespace SuperzSmart.Api.Controllers
{
    [ApiController]
    [Route("api/shifts")]
    public class ShiftsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ShiftsController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> Get()
            => Ok(await _db.Shifts.AsNoTracking().ToListAsync());
    }
}
