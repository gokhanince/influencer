namespace InfluencerAdvertiserPlatform.Models;

public class PricingSettings
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public decimal StoryPrice { get; set; }
    public decimal ReelPrice { get; set; }
    public decimal PostPrice { get; set; }
    public decimal PackagePrice { get; set; }
    public PricingAvailability Availability { get; set; } = new PricingAvailability();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public User? User { get; set; }
}

public class PricingAvailability
{
    public bool Monday { get; set; }
    public bool Tuesday { get; set; }
    public bool Wednesday { get; set; }
    public bool Thursday { get; set; }
    public bool Friday { get; set; }
    public bool Saturday { get; set; }
    public bool Sunday { get; set; }
}
