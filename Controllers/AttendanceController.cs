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
    [Route("api/attendance")]
    public class AttendanceController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AttendanceController(AppDbContext db) => _db = db;

        // GET api/attendance?date=2026-02-19
        [HttpGet]
        public async Task<IActionResult> GetByDate([FromQuery] DateTime date)
        {
            var d = date.Date;

            var data = await _db.Attendance.AsNoTracking()
                .Include(a => a.Employee)
                .Include(a => a.Shift)
                .Where(a => a.AttDate == d)
                .OrderBy(a => a.Employee!.FullName)
                .ToListAsync();

            return Ok(data);
        }

        // POST api/attendance/mark  (upsert per employee per day)
        [HttpPost("mark")]
        public async Task<IActionResult> Mark(MarkAttendanceDto dto)
        {
            var d = dto.AttDate.Date;

            var row = await _db.Attendance
                .FirstOrDefaultAsync(a => a.EmployeeId == dto.EmployeeId && a.AttDate == d);

            if (row == null)
            {
                row = new Attendance
                {
                    EmployeeId = dto.EmployeeId,
                    AttDate = d,
                    ShiftId = dto.ShiftId,
                    Status = dto.Status,
                    CheckIn = dto.CheckIn,
                    CheckOut = dto.CheckOut,
                    MarkedBy = dto.MarkedBy,
                    Notes = dto.Notes
                };
                _db.Attendance.Add(row);
            }
            else
            {
                row.ShiftId = dto.ShiftId;
                row.Status = dto.Status;
                row.CheckIn = dto.CheckIn;
                row.CheckOut = dto.CheckOut;
                row.MarkedBy = dto.MarkedBy;
                row.Notes = dto.Notes;
            }
            var empExists = await _db.Employees.AnyAsync(e => e.EmployeeId == dto.EmployeeId);
            if (!empExists) return BadRequest("Invalid EmployeeId. Employee not found.");

            var shiftExists = await _db.Shifts.AnyAsync(s => s.ShiftId == dto.ShiftId);
            if (!shiftExists) return BadRequest("Invalid ShiftId. Shift not found.");

            var userExists = await _db.Users.AnyAsync(u => u.UserId == dto.MarkedBy);
            if (!userExists) return BadRequest("Invalid MarkedBy. User not found.");

            await _db.SaveChangesAsync();
            return Ok(new { message = "Attendance saved" });
        }
    }
}
