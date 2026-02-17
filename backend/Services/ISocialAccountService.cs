using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Services;

public interface ISocialAccountService
{
    Task<List<SocialAccount>> GetUserSocialAccountsAsync(Guid userId);
    Task<SocialAccount?> ConnectSocialAccountAsync(Guid userId, SocialPlatform platform, string code, string redirectUri);
    Task<bool> DisconnectSocialAccountAsync(Guid userId, SocialPlatform platform);
    Task<bool> SyncSocialAccountAsync(Guid socialAccountId);
    Task<SocialAccount?> GetSocialAccountAsync(Guid userId, SocialPlatform platform);
}
