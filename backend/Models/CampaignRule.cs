namespace InfluencerAdvertiserPlatform.Models;

public class CampaignRule
{
    public Guid Id { get; set; }
    public Guid CampaignId { get; set; }
    public int MinFollowers { get; set; }
    public string CityFilter { get; set; } = string.Empty;
    public ContentType ContentType { get; set; }
    public string MandatoryTags { get; set; } = string.Empty; // JSON array stored as string
    public string? CaptionTemplate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Campaign? Campaign { get; set; }
}
