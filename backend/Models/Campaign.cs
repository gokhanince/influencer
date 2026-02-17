namespace InfluencerAdvertiserPlatform.Models;

public enum CampaignType
{
    FixedPackage
}

public enum ContentType
{
    Post,
    Story,
    Reel,
    Video
}

public enum CampaignStatus
{
    Draft,
    Pending,
    Active,
    Closed,
    Completed
}

public class Campaign
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Platform Platform { get; set; } = Platform.Instagram;
    public string TargetCity { get; set; } = string.Empty;
    public string Sector { get; set; } = string.Empty;
    public decimal TotalBudget { get; set; }
    public decimal PlatformCommission { get; set; } // 15% of TotalBudget
    public decimal TaxProcessingFee { get; set; } // 5% of TotalBudget
    public decimal InfluencerPool { get; set; } // TotalBudget - Commission - Tax
    public CampaignType CampaignType { get; set; } = CampaignType.FixedPackage;
    public ContentType ContentType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int MinFollowers { get; set; }
    public string CityFilter { get; set; } = string.Empty;
    public string[] MandatoryTags { get; set; } = new string[0];
    public string? CaptionTemplate { get; set; }
    public CampaignStatus Status { get; set; } = CampaignStatus.Draft;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public CompanyProfile? Company { get; set; }
    public CampaignRule? Rule { get; set; }
    public EscrowAccount? EscrowAccount { get; set; }
    public ICollection<CampaignApplication> Applications { get; set; } = new List<CampaignApplication>();
    public ICollection<ContentSubmission> Submissions { get; set; } = new List<ContentSubmission>();
}
