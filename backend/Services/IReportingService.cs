using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Services;

public interface IReportingService
{
    Task<CampaignReport?> GenerateCampaignReportAsync(Guid campaignId);
    Task<IEnumerable<InfluencerMetrics>> GetInfluencerMetricsAsync(Guid campaignId);
}

public class CampaignReport
{
    public Guid CampaignId { get; set; }
    public string CampaignTitle { get; set; } = string.Empty;
    public decimal TotalBudget { get; set; }
    public decimal BudgetSpent { get; set; }
    public decimal RemainingBudget { get; set; }
    public int InfluencerCount { get; set; }
    public int ApprovedContentCount { get; set; }
    public decimal ROIEstimate { get; set; }
    public List<InfluencerMetrics> InfluencerMetrics { get; set; } = new();
    public DateTime GeneratedAt { get; set; }
}

public class InfluencerMetrics
{
    public Guid InfluencerId { get; set; }
    public string InfluencerName { get; set; } = string.Empty;
    public decimal OfferedPrice { get; set; }
    public int EstimatedViews { get; set; }
    public int EstimatedLikes { get; set; }
    public int EstimatedComments { get; set; }
    public decimal EngagementRate { get; set; }
    public decimal EstimatedReach { get; set; }
}
