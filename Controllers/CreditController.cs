using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperzSmart.Api.Data;
using SuperzSmart.Api.Dtos;
using SuperzSmart.Api.Models;

namespace SuperzSmart.Api.Controllers
{
    [Authorize(Roles = "Admin,Accountant")]
    [ApiController]
    [Route("api/credit")]
    public class CreditController : ControllerBase
    {
        private readonly AppDbContext _db;
        public CreditController(AppDbContext db) => _db = db;
        // GET api/credit/statement/1
        [HttpGet("statement/{customerId:int}")]
        public async Task<IActionResult> GetStatement(int customerId)
        {
            var customer = await _db.Customers.AsNoTracking()
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);

            if (customer == null) return NotFound("Customer not found.");

            var txns = await _db.CustomerCreditTransactions
                .AsNoTracking()
                .Where(x => x.CustomerId == customerId)
                .OrderByDescending(x => x.TranDate)
                .Select(x => new
                {
                    x.CreditTranId,
                    x.TranDate,
                    x.TranType,
                    x.RefSaleId,
                    x.Debit,
                    x.Credit,
                    x.Notes
                })
                .ToListAsync();

            return Ok(new
            {
                customerId,
                customerName = customer.Name,
                transactions = txns
            });
        }

        // GET api/credit/summary
        [HttpGet("summary")]
        public async Task<IActionResult> Summary()
        {
            var data = await _db.Customers
                .AsNoTracking()
                .Where(c => c.IsActive)
                .Select(c => new
                {
                    c.CustomerId,
                    c.Name,
                    c.Phone,
                    c.VehicleNo,
                    creditLimit = c.CreditAccount != null ? c.CreditAccount.CreditLimit : 0,
                    openingBalance = c.CreditAccount != null ? c.CreditAccount.OpeningBalance : 0
                })
                .ToListAsync();

            // Now compute balances in one query
            var balances = await _db.CustomerCreditTransactions
                .AsNoTracking()
                .GroupBy(x => x.CustomerId)
                .Select(g => new
                {
                    CustomerId = g.Key,
                    Debit = g.Sum(x => x.Debit),
                    Credit = g.Sum(x => x.Credit)
                })
                .ToListAsync();

            var balanceDict = balances.ToDictionary(x => x.CustomerId);

            var result = data.Select(c =>
            {
                balanceDict.TryGetValue(c.CustomerId, out var b);
                var debit = b?.Debit ?? 0m;
                var credit = b?.Credit ?? 0m;

                var currentBalance = c.openingBalance + debit - credit;
                var remaining = c.creditLimit - currentBalance;

                return new
                {
                    c.CustomerId,
                    c.Name,
                    c.Phone,
                    c.VehicleNo,
                    c.creditLimit,
                    currentBalance,
                    remainingLimit = remaining
                };
            })
            .OrderByDescending(x => x.currentBalance)
            .ToList();

            return Ok(result);
        }


        // GET api/credit/balance/5
        [HttpGet("balance/{customerId:int}")]
        public async Task<IActionResult> GetBalance(int customerId)
        {
            var acc = await _db.CustomerCreditAccounts.AsNoTracking()
                .FirstOrDefaultAsync(x => x.CustomerId == customerId);

            if (acc == null) return NotFound("Credit account not found.");

            var totals = await _db.CustomerCreditTransactions
                .Where(x => x.CustomerId == customerId)
                .GroupBy(x => x.CustomerId)
                .Select(g => new
                {
                    Debit = g.Sum(x => x.Debit),
                    Credit = g.Sum(x => x.Credit)
                })
                .FirstOrDefaultAsync();

            var debit = totals?.Debit ?? 0m;
            var credit = totals?.Credit ?? 0m;

            var balance = acc.OpeningBalance + debit - credit;

            return Ok(new
            {
                customerId,
                creditLimit = acc.CreditLimit,
                openingBalance = acc.OpeningBalance,
                debit,
                credit,
                balance,
                remainingLimit = acc.CreditLimit - balance
            });
        }

        // POST api/credit/set-limit
        [HttpPost("set-limit")]
        public async Task<IActionResult> SetLimit(SetCreditLimitDto dto)
        {
            var acc = await _db.CustomerCreditAccounts.FirstOrDefaultAsync(x => x.CustomerId == dto.CustomerId);
            if (acc == null) return NotFound("Credit account not found.");

            acc.CreditLimit = dto.CreditLimit;
            await _db.SaveChangesAsync();

            return Ok(new { message = "Limit updated", dto.CustomerId, dto.CreditLimit });
        }

        // POST api/credit/payment
        [HttpPost("payment")]
        public async Task<IActionResult> AddPayment(CreditPaymentDto dto)
        {
            if (dto.Amount <= 0) return BadRequest("Amount must be > 0.");

            var acc = await _db.CustomerCreditAccounts.AsNoTracking()
                .FirstOrDefaultAsync(x => x.CustomerId == dto.CustomerId);

            if (acc == null) return NotFound("Credit account not found.");

            _db.CustomerCreditTransactions.Add(new CustomerCreditTransaction
            {
                CustomerId = dto.CustomerId,
                TranDate = dto.TranDate,
                TranType = "PAYMENT",
                Debit = 0,
                Credit = dto.Amount,
                CreatedBy = dto.CreatedBy,
                Notes = dto.Notes
            });

            await _db.SaveChangesAsync();

            return Ok(new { message = "Payment added" });
        }
    }
}
