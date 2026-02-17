namespace InfluencerAdvertiserPlatform.Models;

public enum ApprovalStatus
{
    Pending,
    Approved,
    Rejected
}

public class ContentSubmission
{
    public Guid Id { get; set; }
    public Guid ApplicationId { get; set; }
    public string PostUrl { get; set; } = string.Empty;
    public string ScreenshotUrl { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public ApprovalStatus ApprovalStatus { get; set; } = ApprovalStatus.Pending;
    public string ValidationResult { get; set; } = string.Empty; // JSON stored as string
    public DateTime? ApprovedAt { get; set; }
    public string? RejectionReason { get; set; }

    // Navigation properties
    public CampaignApplication? Application { get; set; }
    public Payment? Payment { get; set; }
}
