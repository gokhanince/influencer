namespace InfluencerAdvertiserPlatform.Models;

public class UpdateComplaintStatusRequest
{
    public string Status { get; set; } = string.Empty;
    public string? AdminNote { get; set; }
}
