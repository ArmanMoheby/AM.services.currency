namespace PSM.Services.Currency.Application.Contracts;

public interface ICurrentUserService
{
    public string? UserIp { get; }
    string? Username { get; }
    string? PhoneNumber { get; }

    string? UserId { get; }
    // User? User { get; }
    // Task<User?> GetUserAsync();
}