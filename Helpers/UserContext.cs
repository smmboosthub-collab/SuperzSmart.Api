using System.Security.Claims;

namespace SuperzSmart.Api.Helpers
{
    public static class UserContext
    {
        public static int GetUserId(ClaimsPrincipal user)
        {
            var val = user.Claims.FirstOrDefault(c => c.Type == "uid")?.Value;
            return int.TryParse(val, out var id) ? id : 0;
        }
    }
}