using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperzSmart.Api.Auth;
using SuperzSmart.Api.Data;
using SuperzSmart.Api.Dtos;
using SuperzSmart.Api.Helpers;
using Microsoft.AspNetCore.Authorization;

namespace SuperzSmart.Api.Controllers
{
    [AllowAnonymous]
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly ITokenService _tokenService;

        public AuthController(AppDbContext db, ITokenService tokenService)
        {
            _db = db;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == dto.Username);
            if (user == null) return Unauthorized("Invalid username/password.");

            var hash = PasswordHasher.Hash(dto.Password);
            if (user.PasswordHash != hash) return Unauthorized("Invalid username/password.");

            var roles = await _db.UserRoles
                .Where(ur => ur.UserId == user.UserId)
                .Join(_db.Roles, ur => ur.RoleId, r => r.RoleId, (ur, r) => r.Name)
                .ToListAsync();

            var token = _tokenService.CreateToken(user, roles);

            return Ok(new
            {
                token,
                userId = user.UserId,
                username = user.Username,
                roles
            });
        }

        // quick test endpoint
        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            return Ok(new
            {
                userId = User.Claims.FirstOrDefault(c => c.Type == "uid")?.Value,
                username = User.Identity?.Name,
                roles = User.Claims.Where(c => c.Type.EndsWith("/role") || c.Type == System.Security.Claims.ClaimTypes.Role)
                                   .Select(c => c.Value)
                                   .ToList()
            });
        }
    }
}
