namespace InfluencerAdvertiserPlatform.Models;

public enum ApplicationStatus
{
    Pending,
    Approved,
    Rejected,
    AutoAssigned
}

public class CampaignApplication
{
    public Guid Id { get; set; }
    public Guid CampaignId { get; set; }
    public Guid InfluencerId { get; set; }
    public decimal OfferedPrice { get; set; }
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public Campaign? Campaign { get; set; }
    public InfluencerProfile? Influencer { get; set; }
    public ICollection<ContentSubmission> Submissions { get; set; } = new List<ContentSubmission>();
}
