namespace InfluencerAdvertiserPlatform.Models;

public enum Platform
{
    Instagram
}

public class InfluencerProfile
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Platform Platform { get; set; } = Platform.Instagram;
    public string Username { get; set; } = string.Empty;
    public int FollowerCount { get; set; }
    public int AvgViews { get; set; }
    public decimal EngagementRate { get; set; }
    public string City { get; set; } = string.Empty;
    public string Niche { get; set; } = string.Empty;
    public decimal Score { get; set; } = 0;
    public bool IsBlacklisted { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public User? User { get; set; }
    public ICollection<CampaignApplication> Applications { get; set; } = new List<CampaignApplication>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
