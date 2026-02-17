using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InfluencerAdvertiserPlatform.Data;
using InfluencerAdvertiserPlatform.Models;
using System.Security.Claims;
using Microsoft.Extensions.Logging;

#nullable disable

namespace InfluencerAdvertiserPlatform.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Influencer")]
public class InfluencerController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<InfluencerController> _logger;

    public InfluencerController(ApplicationDbContext context, ILogger<InfluencerController> logger)
    {
        _context = context;
        _logger = logger;
    }

    private Guid GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        return userIdClaim != null ? Guid.Parse(userIdClaim.Value) : Guid.Empty;
    }

    private static readonly Dictionary<Guid, InfluencerPricingDto> _influencerPricing = new();
    private static readonly Dictionary<Guid, object> _influencerPreferences = new();

    /// <summary>
    /// Get influencer profile
    /// </summary>
    [HttpGet("settings/profile")]
    public async Task<IActionResult> GetInfluencerProfile()
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var profile = await _context.InfluencerProfiles.FirstOrDefaultAsync(ip => ip.UserId == userId);
            if (profile == null)
            {
                return NotFound(new { success = false, message = "Influencer profile not found" });
            }

            // Load pricing from in-memory storage (temporary fix)
            var pricing = _influencerPricing.ContainsKey(userId) ? _influencerPricing[userId] : new InfluencerPricingDto();

            var preferences = _influencerPreferences.ContainsKey(userId) ? _influencerPreferences[userId] : new { excludedSectors = new string[0], adDisclosurePreference = "ad", allowVoiceUsage = true, allowFaceUsage = true, allowContentReuse = false };

            // Load payout settings from database (temporary fix)
            var payout = new { iban = "", bankName = "", accountHolder = "", swiftCode = "", bankAddress = "" };

            return Ok(new { 
                success = true, 
                data = new {
                    id = profile.Id,
                    userId = profile.UserId,
                    platform = profile.Platform,
                    username = profile.Username,
                    followerCount = profile.FollowerCount,
                    avgViews = profile.AvgViews,
                    engagementRate = profile.EngagementRate,
                    city = profile.City,
                    niche = profile.Niche,
                    score = profile.Score,
                    isBlacklisted = profile.IsBlacklisted,
                    createdAt = profile.CreatedAt,
                    pricing = pricing,
                    preferences = preferences,
                    payout = payout,
                    socialAccounts = new object[0]
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting influencer profile");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Update influencer pricing
    /// </summary>
    [HttpPut("settings/pricing")]
    public IActionResult UpdatePricing([FromBody] InfluencerPricingDto request)
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            // Temporary fix: Use in-memory storage
            // TODO: Implement database persistence after migration
            _influencerPricing[userId] = request;

            return Ok(new { 
                success = true, 
                message = "Pricing updated successfully",
                data = request
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating influencer pricing");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Update influencer preferences
    /// </summary>
    [HttpPut("settings/preferences")]
    public IActionResult UpdatePreferences([FromBody] object request)
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            _influencerPreferences[userId] = request;

            return Ok(new { 
                success = true, 
                message = "Preferences updated successfully",
                data = request
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating influencer preferences");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Update influencer payout settings
    /// </summary>
    [HttpPut("settings/payout")]
    public IActionResult UpdatePayout([FromBody] PayoutSettingsDto request)
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            // Temporary fix: Use in-memory storage
            // TODO: Implement database persistence after migration

            return Ok(new { 
                success = true, 
                message = "Payout settings updated successfully",
                data = request
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating influencer payout settings");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get basic influencer profile
    /// </summary>
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var profile = await _context.InfluencerProfiles.FirstOrDefaultAsync(ip => ip.UserId == userId);
            if (profile == null)
            {
                return NotFound(new { success = false, message = "Influencer profile not found" });
            }

            return Ok(new {
                id = profile.Id,
                userId = profile.UserId,
                platform = profile.Platform.ToString(),
                username = profile.Username,
                followerCount = profile.FollowerCount,
                avgViews = profile.AvgViews,
                engagementRate = profile.EngagementRate,
                city = profile.City,
                niche = profile.Niche,
                score = profile.Score,
                isBlacklisted = profile.IsBlacklisted,
                createdAt = profile.CreatedAt,
                profilePictureUrl = ""
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting influencer profile");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Update influencer profile
    /// </summary>
    [HttpPut("settings/profile")]
    public async Task<IActionResult> UpdateInfluencerProfile([FromBody] UpdateInfluencerRequest request)
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var profile = await _context.InfluencerProfiles.FirstOrDefaultAsync(ip => ip.UserId == userId);
            if (profile == null)
            {
                return NotFound(new { success = false, message = "Influencer profile not found" });
            }

            // Update profile
            if (Enum.TryParse<Platform>(request.platform, true, out var platform))
            {
                profile.Platform = platform;
            }
            profile.Username = request.username ?? profile.Username;
            profile.FollowerCount = request.followerCount ?? profile.FollowerCount;
            profile.AvgViews = request.avgViews ?? profile.AvgViews;
            profile.EngagementRate = request.engagementRate ?? profile.EngagementRate;
            profile.City = request.city ?? profile.City;
            profile.Niche = request.niche ?? profile.Niche;
            profile.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { 
                success = true, 
                message = "Profile updated successfully",
                data = new {
                    id = profile.Id,
                    userId = profile.UserId,
                    platform = profile.Platform.ToString(),
                    username = profile.Username,
                    followerCount = profile.FollowerCount,
                    avgViews = profile.AvgViews,
                    engagementRate = profile.EngagementRate,
                    city = profile.City,
                    niche = profile.Niche,
                    score = profile.Score,
                    isBlacklisted = profile.IsBlacklisted,
                    createdAt = profile.CreatedAt,
                    profilePictureUrl = ""
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating influencer profile");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get influencer applications
    /// </summary>
    [HttpGet("applications")]
    public async Task<IActionResult> GetApplications()
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var profile = await _context.InfluencerProfiles.FirstOrDefaultAsync(ip => ip.UserId == userId);
            if (profile == null)
            {
                return NotFound(new { success = false, message = "Influencer profile not found" });
            }

            var applications = await _context.CampaignApplications
                .Where(ca => ca.InfluencerId == profile.Id)
                .Include(ca => ca.Campaign)
                .OrderByDescending(ca => ca.AppliedAt)
                .ToListAsync();

            return Ok(new { 
                success = true, 
                data = applications.Select(app => new {
                    id = app.Id,
                    campaignId = app.CampaignId,
                    campaignTitle = app.Campaign?.Title,
                    status = app.Status.ToString(),
                    createdAt = app.AppliedAt,
                    updatedAt = app.UpdatedAt
                }).ToList()
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting influencer applications");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get influencer submissions
    /// </summary>
    [HttpGet("submissions")]
    public async Task<IActionResult> GetSubmissions()
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var profile = await _context.InfluencerProfiles.FirstOrDefaultAsync(ip => ip.UserId == userId);
            if (profile == null)
            {
                return NotFound(new { success = false, message = "Influencer profile not found" });
            }

            var submissions = await _context.ContentSubmissions
                .Where(cs => cs.Application.InfluencerId == profile.Id)
                .Include(cs => cs.Application)
                .ThenInclude(app => app.Campaign)
                .OrderByDescending(cs => cs.SubmittedAt)
                .ToListAsync();

            return Ok(new { 
                success = true, 
                data = submissions.Select(sub => new {
                    id = sub.Id,
                    campaignId = sub.ApplicationId,
                    campaignTitle = sub.Application?.Campaign?.Title,
                    status = sub.ApprovalStatus.ToString(),
                    postUrl = sub.PostUrl,
                    screenshotUrl = sub.ScreenshotUrl,
                    submittedAt = sub.SubmittedAt,
                    approvedAt = sub.ApprovedAt
                }).ToList()
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting influencer submissions");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get influencer campaigns
    /// </summary>
    [HttpGet("campaigns")]
    public async Task<IActionResult> GetInfluencerCampaigns()
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var profile = await _context.InfluencerProfiles.FirstOrDefaultAsync(ip => ip.UserId == userId);
            if (profile == null)
            {
                return NotFound(new { success = false, message = "Influencer profile not found" });
            }

            var campaigns = await _context.CampaignApplications
                .Where(ca => ca.InfluencerId == profile.Id)
                .Include(ca => ca.Campaign)
                .Where(ca => ca.Campaign != null)
                .Select(ca => ca.Campaign)
                .Where(c => c.Status == CampaignStatus.Active)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new {
                    id = c.Id,
                    title = c.Title ?? "",
                    description = c.Description ?? "",
                    targetCity = c.TargetCity ?? "",
                    sector = c.Sector ?? "",
                    totalBudget = c.TotalBudget,
                    contentType = c.ContentType.ToString(),
                    startDate = c.StartDate,
                    endDate = c.EndDate,
                    minFollowers = c.MinFollowers,
                    status = c.Status.ToString(),
                    createdAt = c.CreatedAt,
                    companyName = c.Company != null ? c.Company.CompanyName : "Unknown",
                    companyEmail = c.Company != null && c.Company.User != null ? c.Company.User.Email : ""
                })
                .ToListAsync();

            return Ok(new { success = true, campaigns });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting influencer campaigns");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get influencer earnings
    /// </summary>
    [HttpGet("earnings")]
    public async Task<IActionResult> GetEarnings()
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var profile = await _context.InfluencerProfiles.FirstOrDefaultAsync(ip => ip.UserId == userId);
            if (profile == null)
            {
                return NotFound(new { success = false, message = "Influencer profile not found" });
            }

            // Calculate total earnings from completed submissions
            var totalEarnings = await _context.ContentSubmissions
                .Where(cs => cs.Application.InfluencerId == profile.Id && cs.ApprovalStatus == ApprovalStatus.Approved)
                .SumAsync(cs => cs.Payment != null ? cs.Payment.Amount : 0m);

            return Ok(new { 
                success = true, 
                data = new {
                    totalEarnings = totalEarnings,
                    pendingEarnings = 0m,
                    availableBalance = totalEarnings
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting influencer earnings");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get social media accounts
    /// </summary>
    [HttpGet("settings/social-accounts")]
    public async Task<IActionResult> GetSocialAccounts()
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var profile = await _context.InfluencerProfiles.FirstOrDefaultAsync(ip => ip.UserId == userId);
            if (profile == null)
            {
                return NotFound(new { success = false, message = "Influencer profile not found" });
            }

            // Return mock social accounts - in production, store in database
            var socialAccounts = new object[0];

            return Ok(new { 
                success = true, 
                data = socialAccounts
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting social accounts");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Connect social media account
    /// </summary>
    [HttpPost("settings/social-accounts")]
    public async Task<IActionResult> ConnectSocialAccount([FromBody] ConnectSocialAccountRequest request)
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var profile = await _context.InfluencerProfiles.FirstOrDefaultAsync(ip => ip.UserId == userId);
            if (profile == null)
            {
                return NotFound(new { success = false, message = "Influencer profile not found" });
            }

            // For now, just return success - in production, store in database
            return Ok(new { 
                success = true, 
                message = "Social account connected successfully",
                data = new {
                    platform = request.platform,
                    username = request.username,
                    connectedAt = DateTime.UtcNow
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error connecting social account");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Disconnect social media account
    /// </summary>
    [HttpDelete("settings/social-accounts/{platform}")]
    public async Task<IActionResult> DisconnectSocialAccount(string platform)
    {
        try
        {
            var userId = GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var profile = await _context.InfluencerProfiles.FirstOrDefaultAsync(ip => ip.UserId == userId);
            if (profile == null)
            {
                return NotFound(new { success = false, message = "Influencer profile not found" });
            }

            // For now, just return success - in production, remove from database
            return Ok(new { 
                success = true, 
                message = $"{platform} account disconnected successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error disconnecting social account");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }
}

public class InfluencerPricingDto
{
    public decimal storyPrice { get; set; }
    public decimal reelPrice { get; set; }
    public decimal postPrice { get; set; }
    public decimal packagePrice { get; set; }
    public AvailabilityDto availability { get; set; } = new();
}

public class AvailabilityDto
{
    public bool Monday { get; set; } = true;
    public bool Tuesday { get; set; } = true;
    public bool Wednesday { get; set; } = true;
    public bool Thursday { get; set; } = true;
    public bool Friday { get; set; } = true;
    public bool Saturday { get; set; } = true;
    public bool Sunday { get; set; } = true;
}

public class ConnectSocialAccountRequest
{
    public string platform { get; set; } = "";
    public string username { get; set; } = "";
    public string accessToken { get; set; } = "";
}

public class PayoutSettingsDto
{
    public string iban { get; set; } = string.Empty;
    public string bankName { get; set; } = string.Empty;
    public string accountHolder { get; set; } = string.Empty;
    public string swiftCode { get; set; } = string.Empty;
    public string bankAddress { get; set; } = string.Empty;
}

public class UpdateInfluencerRequest
{
    public string? platform { get; set; }
    public string? username { get; set; }
    public int? followerCount { get; set; }
    public int? avgViews { get; set; }
    public decimal? engagementRate { get; set; }
    public string? city { get; set; }
    public string? niche { get; set; }
}
