namespace InfluencerAdvertiserPlatform.Models;

public class CreateUserRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public string? Username { get; set; }
    public string? CompanyName { get; set; }
}
