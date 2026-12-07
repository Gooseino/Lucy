using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace API1.Auth
{
    public static class ClaimsPrincipalExtensions
    {
        public static int? GetUserId(this ClaimsPrincipal user) =>
            int.TryParse(user.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : null;

        public static bool IsAdmin(this ClaimsPrincipal user) => user.IsInRole(AppRoles.Admin);
    }
}
