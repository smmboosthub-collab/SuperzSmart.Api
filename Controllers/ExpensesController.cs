using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperzSmart.Api.Data;
using SuperzSmart.Api.Models;

namespace SuperzSmart.Api.Controllers
{
    [ApiController]
    [Route("api/expenses")]
    public class ExpensesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ExpensesController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _db.Expenses
                .AsNoTracking()
                .Include(e => e.Account)
                .OrderByDescending(e => e.ExpenseDate)
                .ToListAsync();

            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Expense expense)
        {
            if (expense.Amount <= 0) return BadRequest("Amount must be > 0.");

            _db.Expenses.Add(expense);
            await _db.SaveChangesAsync();

            return Ok(expense);
        }
    }
}
