using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using InfluencerAdvertiserPlatform.Data;
using InfluencerAdvertiserPlatform.Models;
using Microsoft.Extensions.Logging;

#nullable disable

namespace InfluencerAdvertiserPlatform.Controllers;

[ApiController]
[Route("api/public/campaigns")]
public class CampaignController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CampaignController> _logger;

    public CampaignController(ApplicationDbContext context, ILogger<CampaignController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get all public campaigns (for influencers)
    /// </summary>
    [HttpGet("campaigns/public")]
    public async Task<IActionResult> GetPublicCampaigns()
    {
        try
        {
            var campaigns = await _context.Campaigns
                .Where(c => c.Status == CampaignStatus.Active)
                .Include(c => c.Company)
                .ThenInclude(cp => cp.User)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new {
                    id = c.Id,
                    title = c.Title,
                    description = c.Description,
                    targetCity = c.TargetCity,
                    sector = c.Sector,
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
            _logger.LogError(ex, "Error getting public campaigns");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get campaign by ID (public view)
    /// </summary>
    [HttpGet("campaigns/public/{id}")]
    public async Task<IActionResult> GetPublicCampaignById(string id)
    {
        try
        {
            if (!Guid.TryParse(id, out var campaignId))
            {
                return BadRequest(new { success = false, message = "Invalid campaign ID" });
            }

            var campaign = await _context.Campaigns
                .Where(c => c.Id == campaignId && c.Status == CampaignStatus.Active)
                .Include(c => c.Company)
                .ThenInclude(cp => cp.User)
                .FirstOrDefaultAsync();

            if (campaign == null)
            {
                return NotFound(new { success = false, message = "Campaign not found" });
            }

            return Ok(new { 
                success = true, 
                campaign = new {
                    id = campaign.Id,
                    title = campaign.Title,
                    description = campaign.Description,
                    targetCity = campaign.TargetCity,
                    sector = campaign.Sector,
                    totalBudget = campaign.TotalBudget,
                    contentType = campaign.ContentType.ToString(),
                    startDate = campaign.StartDate,
                    endDate = campaign.EndDate,
                    minFollowers = campaign.MinFollowers,
                    status = campaign.Status.ToString(),
                    createdAt = campaign.CreatedAt,
                    companyName = campaign.Company != null ? campaign.Company.CompanyName : "Unknown",
                    companyEmail = campaign.Company != null && campaign.Company.User != null ? campaign.Company.User.Email : ""
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting public campaign");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Apply for campaign (influencer)
    /// </summary>
    [HttpPost("campaigns/{id}/apply")]
    public async Task<IActionResult> ApplyForCampaign(string id)
    {
        try
        {
            if (!Guid.TryParse(id, out var campaignId))
            {
                return BadRequest(new { success = false, message = "Invalid campaign ID" });
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid))
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            var campaign = await _context.Campaigns.FindAsync(campaignId);
            if (campaign == null)
            {
                return NotFound(new { success = false, message = "Campaign not found" });
            }

            var influencerProfile = await _context.InfluencerProfiles.FirstOrDefaultAsync(ip => ip.UserId == userGuid);
            if (influencerProfile == null)
            {
                return BadRequest(new { success = false, message = "Influencer profile not found" });
            }

            var existingApplication = await _context.CampaignApplications
                .FirstOrDefaultAsync(ca => ca.CampaignId == campaignId && ca.InfluencerId == influencerProfile.Id);

            if (existingApplication != null)
            {
                return BadRequest(new { success = false, message = "Already applied for this campaign" });
            }

            var application = new CampaignApplication
            {
                Id = Guid.NewGuid(),
                CampaignId = campaignId,
                InfluencerId = influencerProfile.Id,
                OfferedPrice = campaign.TotalBudget * 0.1m, // 10% of budget
                Status = ApplicationStatus.Pending,
                AppliedAt = DateTime.UtcNow
            };

            _context.CampaignApplications.Add(application);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Application submitted successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error applying for campaign");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }
}
