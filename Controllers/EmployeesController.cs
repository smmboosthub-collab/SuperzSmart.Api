using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperzSmart.Api.Data;
using SuperzSmart.Api.Models;

namespace SuperzSmart.Api.Controllers
{
    [ApiController]
    [Route("api/employees")]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public EmployeesController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _db.Employees.AsNoTracking()
                .OrderBy(e => e.FullName)
                .ToListAsync();

            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Employee emp)
        {
            _db.Employees.Add(emp);
            await _db.SaveChangesAsync();
            return Ok(emp);
        }
    }
}
