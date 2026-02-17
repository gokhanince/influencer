namespace InfluencerAdvertiserPlatform.Models;

public class CreateCampaignRequest
{
    public string CompanyId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? TargetCity { get; set; }
    public string? Sector { get; set; }
    public decimal TotalBudget { get; set; }
    public ContentType ContentType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int MinFollowers { get; set; }
    public string? CityFilter { get; set; }
    public string[]? MandatoryTags { get; set; }
    public string? CaptionTemplate { get; set; }
}
