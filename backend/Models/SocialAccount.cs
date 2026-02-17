namespace InfluencerAdvertiserPlatform.Models;

public enum SocialPlatform
{
    Instagram,
    TikTok,
    YouTube,
    Twitter,
    Facebook
}

public class SocialAccount
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public SocialPlatform Platform { get; set; }
    public string PlatformUserId { get; set; } = string.Empty; // Platform-specific user ID
    public string Username { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime TokenExpiresAt { get; set; }
    public string ProfileImageUrl { get; set; } = string.Empty;
    public long FollowersCount { get; set; }
    public long AverageViews { get; set; }
    public double EngagementRate { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime ConnectedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastSyncAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public User? User { get; set; }
}
