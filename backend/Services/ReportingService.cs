using Microsoft.EntityFrameworkCore;
using InfluencerAdvertiserPlatform.Data;
using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Services;

public class ReportingService : IReportingService
{
    private readonly ApplicationDbContext _context;

    public ReportingService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CampaignReport?> GenerateCampaignReportAsync(Guid campaignId)
    {
        var campaign = await _context.Campaigns
            .Include(c => c.Applications)
            .ThenInclude(a => a.Influencer)
            .Include(c => c.Submissions)
            .Include(c => c.EscrowAccount)
            .FirstOrDefaultAsync(c => c.Id == campaignId);

        if (campaign == null)
        {
            return null;
        }

        // Calculate metrics
        var approvedApplications = campaign.Applications
            .Where(a => a.Status == ApplicationStatus.Approved)
            .ToList();

        var approvedSubmissions = campaign.Submissions
            .Where(s => s.ApprovalStatus == ApprovalStatus.Approved)
            .ToList();

        var budgetSpent = approvedApplications.Sum(a => a.OfferedPrice);
        var remainingBudget = campaign.TotalBudget - budgetSpent;
        var roiEstimate = campaign.TotalBudget > 0 ? (budgetSpent / campaign.TotalBudget) * 100 : 0;

        // Get influencer metrics
        var influencerMetrics = await GetInfluencerMetricsAsync(campaignId);

        var report = new CampaignReport
        {
            CampaignId = campaignId,
            CampaignTitle = campaign.Title,
            TotalBudget = campaign.TotalBudget,
            BudgetSpent = budgetSpent,
            RemainingBudget = remainingBudget,
            InfluencerCount = approvedApplications.Count,
            ApprovedContentCount = approvedSubmissions.Count,
            ROIEstimate = roiEstimate,
            InfluencerMetrics = influencerMetrics.ToList(),
            GeneratedAt = DateTime.UtcNow
        };

        return report;
    }

    public async Task<IEnumerable<InfluencerMetrics>> GetInfluencerMetricsAsync(Guid campaignId)
    {
        var applications = await _context.CampaignApplications
            .Where(a => a.CampaignId == campaignId && a.Status == ApplicationStatus.Approved)
            .Include(a => a.Influencer)
            .ToListAsync();

        var metrics = new List<InfluencerMetrics>();

        foreach (var application in applications)
        {
            if (application.Influencer == null)
            {
                continue;
            }

            // Estimate metrics based on influencer profile
            var estimatedViews = (int)(application.Influencer.AvgViews * 1.2m); // 20% boost for campaign
            var estimatedLikes = (int)(estimatedViews * (double)(application.Influencer.EngagementRate / 100) * 0.7);
            var estimatedComments = (int)(estimatedViews * (double)(application.Influencer.EngagementRate / 100) * 0.3);
            var estimatedReach = (int)(application.Influencer.FollowerCount * 0.6); // Assume 60% reach

            metrics.Add(new InfluencerMetrics
            {
                InfluencerId = application.InfluencerId,
                InfluencerName = application.Influencer.Username,
                OfferedPrice = application.OfferedPrice,
                EstimatedViews = estimatedViews,
                EstimatedLikes = estimatedLikes,
                EstimatedComments = estimatedComments,
                EngagementRate = application.Influencer.EngagementRate,
                EstimatedReach = estimatedReach
            });
        }

        return metrics;
    }
}
