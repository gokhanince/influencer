namespace InfluencerAdvertiserPlatform.Models;

public enum PaymentStatus
{
    Pending,
    Processing,
    Completed,
    Failed
}

public class Payment
{
    public Guid Id { get; set; }
    public Guid InfluencerId { get; set; }
    public Guid ContentSubmissionId { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string? IBAN { get; set; } // Encrypted
    public string? TransactionId { get; set; }
    public DateTime? PaidAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public InfluencerProfile? Influencer { get; set; }
    public ContentSubmission? ContentSubmission { get; set; }
}
