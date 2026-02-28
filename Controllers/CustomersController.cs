using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperzSmart.Api.Data;
using SuperzSmart.Api.Models;

namespace SuperzSmart.Api.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public class CustomersController : ControllerBase
    {
        private readonly AppDbContext _db;
        public CustomersController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _db.Customers
                .AsNoTracking()
                .Include(c => c.CreditAccount)
                .OrderBy(c => c.Name)
                .ToListAsync();

            return Ok(customers);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Customer customer)
        {
            using var trx = await _db.Database.BeginTransactionAsync();

            try
            {
                _db.Customers.Add(customer);
                await _db.SaveChangesAsync();

                // Create credit account row automatically
                _db.CustomerCreditAccounts.Add(new CustomerCreditAccount
                {
                    CustomerId = customer.CustomerId,
                    CreditLimit = 0,
                    OpeningBalance = 0
                });

                await _db.SaveChangesAsync();
                await trx.CommitAsync();

                return Ok(customer);
            }
            catch (Exception ex)
            {
                await trx.RollbackAsync();
                return StatusCode(500, new { message = "Error creating customer", error = ex.Message, inner = ex.InnerException?.Message });
            }
        }
    }
}
