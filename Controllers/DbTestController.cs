using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace SuperzSmart.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DbTestController : ControllerBase
    {
        private readonly IConfiguration _config;

        public DbTestController(IConfiguration config)
        {
            _config = config;
        }

        [HttpGet("ping")]
        public IActionResult Ping()
        {
            var cs = _config.GetConnectionString("DefaultConnection");

            using var conn = new SqlConnection(cs);
            conn.Open();

            using var cmd = new SqlCommand("SELECT 1", conn);
            var result = cmd.ExecuteScalar();

            return Ok(new { db = "connected", result });
        }
    }
}
