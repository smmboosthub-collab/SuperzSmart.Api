using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperzSmart.Api.Data;
using SuperzSmart.Api.Dtos;
using SuperzSmart.Api.Models;

namespace SuperzSmart.Api.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    [ApiController]
    [Route("api/salary")]
    public class SalaryController : ControllerBase
    {
        private readonly AppDbContext _db;
        public SalaryController(AppDbContext db) => _db = db;

        // POST api/salary/pay?salariesAccountId=YOUR_ACCOUNT_ID
        [HttpPost("pay")]
        public async Task<IActionResult> Pay([FromQuery] int salariesAccountId, PaySalaryDto dto)
        {
            if (dto.Amount <= 0) return BadRequest("Amount must be > 0.");

            var emp = await _db.Employees.AsNoTracking()
                .FirstOrDefaultAsync(e => e.EmployeeId == dto.EmployeeId);

            if (emp == null) return NotFound("Employee not found.");

            var acc = await _db.ChartOfAccounts.AsNoTracking()
                .FirstOrDefaultAsync(a => a.AccountId == salariesAccountId);

            if (acc == null) return BadRequest("Invalid salariesAccountId.");

            using var trx = await _db.Database.BeginTransactionAsync();
            try
            {
                _db.SalaryPayments.Add(new SalaryPayment
                {
                    EmployeeId = dto.EmployeeId,
                    PayDate = dto.PayDate,
                    Amount = dto.Amount,
                    Notes = dto.Notes,
                    PaidBy = dto.PaidBy
                });

                _db.Expenses.Add(new Expense
                {
                    ExpenseDate = dto.PayDate,
                    AccountId = salariesAccountId,
                    Amount = dto.Amount,
                    Description = $"Salary paid to {emp.FullName}",
                    CreatedBy = dto.PaidBy
                });

                await _db.SaveChangesAsync();
                await trx.CommitAsync();

                return Ok(new { message = "Salary paid + expense recorded" });
            }
            catch (Exception ex)
            {
                await trx.RollbackAsync();
                return StatusCode(500, new { message = "Error paying salary", error = ex.Message, inner = ex.InnerException?.Message });
            }
        }
    }
}
