using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Services;

public interface IInfluencerProfileService
{
    Task<InfluencerProfile?> GetProfileAsync(Guid userId);
    Task<(bool Success, string Message)> UpdateProfileAsync(Guid userId, string username, int followers, int avgViews, decimal engagement, string city, string niche);
    Task<decimal> CalculateScoreAsync(int followers, int avgViews, decimal engagement);
    Task<(bool Success, string Message)> BlacklistInfluencerAsync(Guid influencerId);
}
