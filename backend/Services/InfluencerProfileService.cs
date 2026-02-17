using Microsoft.EntityFrameworkCore;
using InfluencerAdvertiserPlatform.Data;
using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Services;

public class InfluencerProfileService : IInfluencerProfileService
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditService _auditService;

    public InfluencerProfileService(ApplicationDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    public async Task<InfluencerProfile?> GetProfileAsync(Guid userId)
    {
        return await _context.InfluencerProfiles
            .FirstOrDefaultAsync(p => p.UserId == userId);
    }

    public async Task<(bool Success, string Message)> UpdateProfileAsync(Guid userId, string username, int followers, int avgViews, decimal engagement, string city, string niche)
    {
        var profile = await _context.InfluencerProfiles
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (profile == null)
        {
            return (false, "Influencer profile not found");
        }

        var oldValue = $"{{\"username\":\"{profile.Username}\",\"followers\":{profile.FollowerCount},\"avgViews\":{profile.AvgViews},\"engagement\":{profile.EngagementRate},\"city\":\"{profile.City}\",\"niche\":\"{profile.Niche}\",\"score\":{profile.Score}}}";

        profile.Username = username;
        profile.FollowerCount = followers;
        profile.AvgViews = avgViews;
        profile.EngagementRate = engagement;
        profile.City = city;
        profile.Niche = niche;
        profile.Score = await CalculateScoreAsync(followers, avgViews, engagement);
        profile.UpdatedAt = DateTime.UtcNow;

        _context.InfluencerProfiles.Update(profile);
        await _context.SaveChangesAsync();

        var newValue = $"{{\"username\":\"{username}\",\"followers\":{followers},\"avgViews\":{avgViews},\"engagement\":{engagement},\"city\":\"{city}\",\"niche\":\"{niche}\",\"score\":{profile.Score}}}";
        await _auditService.LogActionAsync(userId, "INFLUENCER_PROFILE_UPDATED", "InfluencerProfile", profile.Id, oldValue, newValue);

        return (true, "Profile updated successfully");
    }

    public async Task<decimal> CalculateScoreAsync(int followers, int avgViews, decimal engagement)
    {
        // Score calculation based on:
        // 1. Follower/View ratio (higher is better)
        // 2. Engagement rate (higher is better)
        // 3. Fake follower detection (lower engagement relative to followers suggests fake followers)

        if (followers == 0)
        {
            return await Task.FromResult(0m);
        }

        // Follower/View ratio component (0-30 points)
        var followerViewRatio = avgViews > 0 ? (decimal)followers / avgViews : 0;
        var ratioScore = Math.Min(followerViewRatio * 10, 30);

        // Engagement rate component (0-50 points)
        // Higher engagement rates get higher scores
        var engagementScore = Math.Min(engagement * 5, 50);

        // Fake follower detection component (0-20 points penalty)
        // If engagement is very low relative to followers, deduct points
        var fakeFollowerPenalty = 0m;
        if (followers > 0 && engagement < 1)
        {
            fakeFollowerPenalty = Math.Max(0, 20 - (engagement * 20));
        }

        var totalScore = ratioScore + engagementScore - fakeFollowerPenalty;
        return await Task.FromResult(Math.Max(0, Math.Min(100, totalScore)));
    }

    public async Task<(bool Success, string Message)> BlacklistInfluencerAsync(Guid influencerId)
    {
        var profile = await _context.InfluencerProfiles
            .FirstOrDefaultAsync(p => p.Id == influencerId);

        if (profile == null)
        {
            return (false, "Influencer profile not found");
        }

        profile.IsBlacklisted = true;
        profile.UpdatedAt = DateTime.UtcNow;

        _context.InfluencerProfiles.Update(profile);
        await _context.SaveChangesAsync();

        await _auditService.LogActionAsync(profile.UserId, "INFLUENCER_BLACKLISTED", "InfluencerProfile", influencerId, 
            "{\"isBlacklisted\":false}", 
            "{\"isBlacklisted\":true}");

        return (true, "Influencer blacklisted successfully");
    }
}
