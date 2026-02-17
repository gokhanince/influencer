namespace InfluencerAdvertiserPlatform.Models;

public enum UserRole
{
    Company,
    Influencer,
    Admin
}

public enum UserStatus
{
    Active,
    Banned,
    Suspended
}

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public UserStatus Status { get; set; } = UserStatus.Active;
    public string? ProfilePictureUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public CompanyProfile? CompanyProfile { get; set; }
    public InfluencerProfile? InfluencerProfile { get; set; }
    public PricingSettings? PricingSettings { get; set; }
    public ICollection<SocialAccount> SocialAccounts { get; set; } = new List<SocialAccount>();
    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}
