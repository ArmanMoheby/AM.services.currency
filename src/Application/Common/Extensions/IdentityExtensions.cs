using System.Security.Claims;
using System.Security.Principal;

namespace PSM.Services.Currency.Application.Common.Extensions;

public static class IdentityExtensions
{
    public static string? FindFirstValue(this ClaimsIdentity identity, string claimType)
    {
        return identity.FindFirst(claimType)?.Value;
    }

    public static string? FindFirstValue(this IIdentity identity, string claimType)
    {
        var claimsIdentity = identity as ClaimsIdentity;
        return claimsIdentity?.FindFirstValue(claimType);
    }

    public static string? GetUserId(this IIdentity identity)
        => identity?.FindFirstValue(ClaimTypes.NameIdentifier);


    public static string? GetUserName(this IIdentity identity)
        => identity.FindFirstValue(ClaimTypes.Name);
}