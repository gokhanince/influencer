using Microsoft.EntityFrameworkCore;
using InfluencerAdvertiserPlatform.Models;
using InfluencerAdvertiserPlatform.Data;

namespace InfluencerAdvertiserPlatform.Services;

public class SocialAccountService : ISocialAccountService
{
    private readonly ApplicationDbContext _context;
    private readonly IOAuthService _oauthService;
    private readonly ILogger<SocialAccountService> _logger;

    public SocialAccountService(ApplicationDbContext context, IOAuthService oauthService, ILogger<SocialAccountService> logger)
    {
        _context = context;
        _oauthService = oauthService;
        _logger = logger;
    }

    public async Task<List<SocialAccount>> GetUserSocialAccountsAsync(Guid userId)
    {
        return await _context.SocialAccounts
            .Where(sa => sa.UserId == userId && sa.IsActive)
            .OrderBy(sa => sa.ConnectedAt)
            .ToListAsync() ?? new List<SocialAccount>();
    }

    public async Task<SocialAccount?> ConnectSocialAccountAsync(Guid userId, SocialPlatform platform, string code, string redirectUri)
    {
        try
        {
            // Exchange authorization code for access token
            var socialAccount = await _oauthService.ExchangeCodeForTokenAsync(platform, code, redirectUri);
            if (socialAccount == null)
            {
                _logger.LogError($"Failed to exchange code for token for platform {platform}");
                return null;
            }

            // Set the user ID
            socialAccount.UserId = userId;

            // Check if user already has this platform connected
            var existingAccount = await _context.SocialAccounts
                .Where(sa => sa.UserId == userId && sa.Platform == platform)
                .FirstOrDefaultAsync();

            if (existingAccount != null)
            {
                // Update existing account
                existingAccount.PlatformUserId = socialAccount.PlatformUserId;
                existingAccount.Username = socialAccount.Username;
                existingAccount.AccessToken = socialAccount.AccessToken;
                existingAccount.RefreshToken = socialAccount.RefreshToken;
                existingAccount.TokenExpiresAt = socialAccount.TokenExpiresAt;
                existingAccount.ProfileImageUrl = socialAccount.ProfileImageUrl;
                existingAccount.FollowersCount = socialAccount.FollowersCount;
                existingAccount.AverageViews = socialAccount.AverageViews;
                existingAccount.EngagementRate = socialAccount.EngagementRate;
                existingAccount.IsActive = true;
                existingAccount.LastSyncAt = DateTime.UtcNow;
                existingAccount.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return existingAccount;
            }
            else
            {
                // Add new account
                await _context.SocialAccounts.AddAsync(socialAccount);
                await _context.SaveChangesAsync();
                return socialAccount;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error connecting social account for platform {platform}");
            return null;
        }
    }

    public async Task<bool> DisconnectSocialAccountAsync(Guid userId, SocialPlatform platform)
    {
        try
        {
            var socialAccount = await _context.SocialAccounts
                .Where(sa => sa.UserId == userId && sa.Platform == platform)
                .FirstOrDefaultAsync();

            if (socialAccount == null)
            {
                return false;
            }

            // Soft delete by setting IsActive to false
            socialAccount.IsActive = false;
            socialAccount.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error disconnecting social account for platform {platform}");
            return false;
        }
    }

    public async Task<bool> SyncSocialAccountAsync(Guid socialAccountId)
    {
        try
        {
            var socialAccount = await _context.SocialAccounts
                .Where(sa => sa.Id == socialAccountId)
                .FirstOrDefaultAsync();

            if (socialAccount == null || !socialAccount.IsActive)
            {
                return false;
            }

            // Validate token
            var isValid = await _oauthService.ValidateTokenAsync(socialAccount);
            if (!isValid)
            {
                _logger.LogWarning($"Token validation failed for social account {socialAccountId}");
                socialAccount.IsActive = false;
                socialAccount.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return false;
            }

            // Get updated user info
            var updatedInfo = await _oauthService.GetUserInfoAsync(socialAccount.Platform, socialAccount.AccessToken);
            if (updatedInfo != null)
            {
                socialAccount.FollowersCount = updatedInfo.FollowersCount;
                socialAccount.AverageViews = updatedInfo.AverageViews;
                socialAccount.EngagementRate = updatedInfo.EngagementRate;
                socialAccount.ProfileImageUrl = updatedInfo.ProfileImageUrl;
                socialAccount.LastSyncAt = DateTime.UtcNow;
                socialAccount.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error syncing social account {socialAccountId}");
            return false;
        }
    }

    public async Task<SocialAccount?> GetSocialAccountAsync(Guid userId, SocialPlatform platform)
    {
        return await _context.SocialAccounts
            .Where(sa => sa.UserId == userId && sa.Platform == platform && sa.IsActive)
            .FirstOrDefaultAsync();
    }
}
