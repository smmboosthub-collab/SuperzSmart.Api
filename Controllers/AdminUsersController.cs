using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperzSmart.Api.Data;
using SuperzSmart.Api.Dtos;
using SuperzSmart.Api.Helpers;
using SuperzSmart.Api.Models;

namespace SuperzSmart.Api.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin")]
    public class AdminUsersController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AdminUsersController(AppDbContext db) => _db = db;

        // GET api/admin/roles
        [HttpGet("roles")]
        public async Task<IActionResult> Roles()
        {
            var roles = await _db.Roles
                .AsNoTracking()
                .OrderBy(r => r.RoleId)
                .Select(r => new { r.RoleId, r.Name })
                .ToListAsync();

            return Ok(roles);
        }

        // GET api/admin/users
        [HttpGet("users")]
        public async Task<IActionResult> Users()
        {
            var users = await _db.Users
                .AsNoTracking()
                .OrderBy(u => u.UserId)
                .Select(u => new
                {
                    u.UserId,
                    u.Username
                })
                .ToListAsync();

            var userIds = users.Select(x => x.UserId).ToList();

            var rolesByUser = await _db.UserRoles
                .Where(ur => userIds.Contains(ur.UserId))
                .Join(_db.Roles, ur => ur.RoleId, r => r.RoleId,
                    (ur, r) => new { ur.UserId, r.RoleId, r.Name })
                .ToListAsync();

            var result = users.Select(u => new
            {
                u.UserId,
                u.Username,
                Roles = rolesByUser.Where(x => x.UserId == u.UserId)
                                   .Select(x => new { x.RoleId, x.Name })
                                   .ToList()
            });

            return Ok(result);
        }

        // POST api/admin/users  (create new user)
        [HttpPost("users")]
        public async Task<IActionResult> CreateUser(CreateUserDto dto)
        {
            dto.Username = dto.Username.Trim();

            if (string.IsNullOrWhiteSpace(dto.Username))
                return BadRequest("Username is required.");

            if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 4)
                return BadRequest("Password must be at least 4 characters.");

            var exists = await _db.Users.AnyAsync(x => x.Username == dto.Username);
            if (exists) return BadRequest("Username already exists.");

            var user = new User
            {
                Username = dto.Username,
                PasswordHash = PasswordHasher.Hash(dto.Password)
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return Ok(new { message = "User created", userId = user.UserId, user.Username });
        }

        // PUT api/admin/users/{id}/password  (reset password)
        [HttpPut("users/{id:int}/password")]
        public async Task<IActionResult> SetPassword(int id, SetPasswordDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 4)
                return BadRequest("Password must be at least 4 characters.");

            var user = await _db.Users.FirstOrDefaultAsync(x => x.UserId == id);
            if (user == null) return NotFound("User not found.");

            user.PasswordHash = PasswordHasher.Hash(dto.Password);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Password updated" });
        }

        // PUT api/admin/users/{id}/roles  (set roles)
        [HttpPut("users/{id:int}/roles")]
        public async Task<IActionResult> SetRoles(int id, SetUserRolesDto dto)
        {
            var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == id);
            if (user == null) return NotFound("User not found.");

            // validate role ids
            var validRoleIds = await _db.Roles.Select(r => r.RoleId).ToListAsync();
            if (dto.RoleIds.Any(rid => !validRoleIds.Contains(rid)))
                return BadRequest("One or more RoleIds are invalid.");

            // remove existing roles
            var existing = await _db.UserRoles.Where(x => x.UserId == id).ToListAsync();
            _db.UserRoles.RemoveRange(existing);

            // add new roles
            foreach (var rid in dto.RoleIds.Distinct())
                _db.UserRoles.Add(new UserRole { UserId = id, RoleId = rid });

            await _db.SaveChangesAsync();

            var roleNames = await _db.Roles
                .Where(r => dto.RoleIds.Contains(r.RoleId))
                .Select(r => r.Name)
                .ToListAsync();

            return Ok(new { message = "Roles updated", userId = id, roles = roleNames });
        }
    }
}