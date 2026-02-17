namespace InfluencerAdvertiserPlatform.Services;

public interface IAuthenticationService
{
    Task<(bool Success, string Message, string? Token)> RegisterAsync(string email, string password, string role);
    Task<(bool Success, string Message, string? Token)> LoginAsync(string email, string password);
    Task<bool> LogoutAsync(string token);
    Task<(bool Success, string? Token)> RefreshTokenAsync(string token);
}
