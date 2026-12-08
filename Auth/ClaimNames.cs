using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Investavimas.Api.Auth;

public static class ClaimNames
{
    public const string Role = "role";
    public const string Name = JwtRegisteredClaimNames.Name;
    public const string UserId = JwtRegisteredClaimNames.Sub;
}

public static class ClaimsPrincipalExtensions
{
    public static int? GetUserId(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirstValue(ClaimNames.UserId), out var id) ? id : null;
}
