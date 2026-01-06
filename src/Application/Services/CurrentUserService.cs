using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using PSM.Services.Currency.Application.Contracts;

namespace PSM.Services.Currency.Application.Services;

internal sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public string UserIp => httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.MapToIPv4().ToString() ??
                            "0.0.0.0";
    public string? Username => httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Name);
    public string? PhoneNumber => httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Name);
    public string? UserId => httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
}