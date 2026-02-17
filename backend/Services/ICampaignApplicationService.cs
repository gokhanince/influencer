using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Services;

public interface ICampaignApplicationService
{
    Task<CampaignApplication?> CreateApplicationAsync(Guid campaignId, Guid influencerId, decimal offeredPrice);
    Task<CampaignApplication?> GetApplicationAsync(Guid applicationId);
    Task<IEnumerable<CampaignApplication>> GetCampaignApplicationsAsync(Guid campaignId);
    Task<IEnumerable<CampaignApplication>> GetInfluencerApplicationsAsync(Guid influencerId);
    Task<(bool Success, string Message)> ApproveApplicationAsync(Guid applicationId);
    Task<(bool Success, string Message)> RejectApplicationAsync(Guid applicationId);
    Task<IEnumerable<InfluencerProfile>> GetMatchingInfluencersAsync(Guid campaignId);
    Task<bool> IsInfluencerQualifiedAsync(Guid influencerId, Guid campaignId);
}
