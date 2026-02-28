using Microsoft.AspNetCore.Mvc;
using SuperzSmart.Api.Helpers;

namespace SuperzSmart.Api.Controllers
{
    [ApiController]
    [Route("api/dev")]
    public class DevController : ControllerBase
    {
        [HttpGet("hash")]
        public IActionResult Hash([FromQuery] string password)
            => Ok(new { password, hash = PasswordHasher.Hash(password) });
    }
}