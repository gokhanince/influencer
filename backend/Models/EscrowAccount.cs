namespace InfluencerAdvertiserPlatform.Models;

public enum EscrowStatus
{
    Active,
    Closed,
    Reconciled
}

public class EscrowAccount
{
    public Guid Id { get; set; }
    public Guid CampaignId { get; set; }
    public decimal LockedAmount { get; set; }
    public decimal ReleasedAmount { get; set; } = 0;
    public EscrowStatus Status { get; set; } = EscrowStatus.Active;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public Campaign? Campaign { get; set; }
}
