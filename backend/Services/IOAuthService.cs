using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Services;

public interface IOAuthService
{
    Task<string> GetAuthorizationUrlAsync(SocialPlatform platform, string redirectUri);
    Task<SocialAccount?> ExchangeCodeForTokenAsync(SocialPlatform platform, string code, string redirectUri);
    Task<SocialAccount?> RefreshTokenAsync(SocialAccount socialAccount);
    Task<bool> ValidateTokenAsync(SocialAccount socialAccount);
    Task<SocialAccount?> GetUserInfoAsync(SocialPlatform platform, string accessToken);
}
