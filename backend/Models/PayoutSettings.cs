namespace InfluencerAdvertiserPlatform.Models;

public class PayoutSettings
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string IBAN { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;
    public string AccountHolder { get; set; } = string.Empty;
    public string SwiftCode { get; set; } = string.Empty;
    public string BankAddress { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public User? User { get; set; }
}
