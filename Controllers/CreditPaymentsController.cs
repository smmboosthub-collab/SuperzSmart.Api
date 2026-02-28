using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperzSmart.Api.Data;
using SuperzSmart.Api.Dtos;
using SuperzSmart.Api.Helpers;
using SuperzSmart.Api.Models;

namespace SuperzSmart.Api.Controllers
{
    [Authorize(Roles = "Admin,Accountant")]
    [ApiController]
    [Route("api/credit")]
    public class CreditPaymentsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public CreditPaymentsController(AppDbContext db) => _db = db;

        // POST api/credit/payment
        [HttpPost("payment")]
        public async Task<IActionResult> ReceivePayment(ReceiveCreditPaymentDto dto)
        {
            var userId = UserContext.GetUserId(User);
            if (userId == 0) return Unauthorized();

            if (dto.CustomerId <= 0) return BadRequest("CustomerId is required.");
            if (dto.Amount <= 0) return BadRequest("Amount must be > 0.");

            var acc = await _db.CustomerCreditAccounts
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.CustomerId == dto.CustomerId);

            if (acc == null)
                return BadRequest("Credit account not found for this customer.");

            _db.CustomerCreditTransactions.Add(new CustomerCreditTransaction
            {
                CustomerId = dto.CustomerId,
                TranDate = dto.PayDate,
                TranType = "PAYMENT",
                RefSaleId = null,
                Debit = 0,
                Credit = dto.Amount,   // ✅ Payment reduces balance
                CreatedBy = userId,
                Notes = string.IsNullOrWhiteSpace(dto.Notes) ? "Credit payment received" : dto.Notes
            });

            await _db.SaveChangesAsync();

            return Ok(new
            {
                message = "Payment received",
                customerId = dto.CustomerId,
                amount = dto.Amount
            });
        }

        // GET api/credit/summary?customerId=1
        [HttpGet("summary")]
        public async Task<IActionResult> Summary([FromQuery] int customerId)
        {
            var acc = await _db.CustomerCreditAccounts.AsNoTracking()
                .FirstOrDefaultAsync(x => x.CustomerId == customerId);

            if (acc == null) return BadRequest("Credit account not found.");

            var totals = await _db.CustomerCreditTransactions.AsNoTracking()
                .Where(x => x.CustomerId == customerId)
                .GroupBy(x => x.CustomerId)
                .Select(g => new { Debit = g.Sum(x => x.Debit), Credit = g.Sum(x => x.Credit) })
                .FirstOrDefaultAsync();

            var debit = totals?.Debit ?? 0m;
            var credit = totals?.Credit ?? 0m;

            var currentBalance = acc.OpeningBalance + debit - credit;
            var remainingLimit = acc.CreditLimit - currentBalance;

            return Ok(new
            {
                customerId,
                creditLimit = acc.CreditLimit,
                openingBalance = acc.OpeningBalance,
                debitTotal = debit,
                creditTotal = credit,
                currentBalance,
                remainingLimit
            });
        }

        // GET api/credit/statement?customerId=1&from=2026-02-01&to=2026-02-28
        [HttpGet("statement")]
        public async Task<IActionResult> Statement([FromQuery] int customerId, [FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var acc = await _db.CustomerCreditAccounts.AsNoTracking()
                .FirstOrDefaultAsync(x => x.CustomerId == customerId);

            if (acc == null) return BadRequest("Credit account not found.");

            var toInclusive = to.Date.AddDays(1);

            var tx = await _db.CustomerCreditTransactions.AsNoTracking()
                .Where(x => x.CustomerId == customerId && x.TranDate >= from && x.TranDate < toInclusive)
                .OrderBy(x => x.TranDate)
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

            var totals = await _db.CustomerCreditTransactions.AsNoTracking()
                .Where(x => x.CustomerId == customerId)
                .GroupBy(x => x.CustomerId)
                .Select(g => new { Debit = g.Sum(x => x.Debit), Credit = g.Sum(x => x.Credit) })
                .FirstOrDefaultAsync();

            var debit = totals?.Debit ?? 0m;
            var credit = totals?.Credit ?? 0m;

            var currentBalance = acc.OpeningBalance + debit - credit;
            var remainingLimit = acc.CreditLimit - currentBalance;

            return Ok(new
            {
                customerId,
                creditLimit = acc.CreditLimit,
                openingBalance = acc.OpeningBalance,
                currentBalance,
                remainingLimit,
                transactions = tx
            });
        }
    }
}