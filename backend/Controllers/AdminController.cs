using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using InfluencerAdvertiserPlatform.Data;
using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AdminController> _logger;

    public AdminController(ApplicationDbContext context, ILogger<AdminController> logger)
    {
        _context = context;
        _logger = logger;
    }

    private Guid GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        return userIdClaim != null ? Guid.Parse(userIdClaim.Value) : Guid.Empty;
    }

    /// <summary>
    /// Search users by email, username, or ID
    /// </summary>
    [HttpGet("users")]
    public async Task<IActionResult> SearchUsers([FromQuery] string? query)
    {
        try
        {
            var users = _context.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(query))
            {
                var lowerQuery = query.ToLower();
                users = users.Where(u =>
                    u.Email.ToLower().Contains(lowerQuery) ||
                    u.Id.ToString().Contains(lowerQuery) ||
                    (u.InfluencerProfile != null && u.InfluencerProfile.Username.ToLower().Contains(lowerQuery)) ||
                    (u.CompanyProfile != null && u.CompanyProfile.CompanyName.ToLower().Contains(lowerQuery))
                );
            }

            var result = await users
                .Select(u => new
                {
                    id = u.Id,
                    email = u.Email,
                    role = u.Role.ToString(),
                    status = u.Status.ToString(),
                    createdAt = u.CreatedAt,
                    influencerUsername = u.InfluencerProfile != null ? u.InfluencerProfile.Username : null,
                    companyName = u.CompanyProfile != null ? u.CompanyProfile.CompanyName : null
                })
                .ToListAsync();

            return Ok(new { success = true, data = result });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching users");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get analytics data (for admin dashboard)
    /// </summary>
    [HttpGet("analytics")]
    public async Task<IActionResult> GetAnalytics()
    {
        try
        {
            var totalUsers = await _context.Users.CountAsync();
            var totalCampaigns = await _context.Campaigns.CountAsync();
            var totalApplications = await _context.CampaignApplications.CountAsync();
            var totalInfluencers = await _context.Users.CountAsync(u => u.Role == UserRole.Influencer);
            var totalCompanies = await _context.Users.CountAsync(u => u.Role == UserRole.Company);
            var bannedUsers = await _context.InfluencerProfiles.CountAsync(ip => ip.IsBlacklisted);
            var activeCampaigns = await _context.Campaigns.CountAsync(c => c.Status == CampaignStatus.Active);
            var completedCampaigns = await _context.Campaigns.CountAsync(c => c.Status == CampaignStatus.Completed);
            var totalBudget = await _context.Campaigns.SumAsync(c => c.TotalBudget);
            var totalPaid = await _context.Payments.Where(p => p.Status == PaymentStatus.Completed).SumAsync(p => p.Amount);

            return Ok(new { 
                success = true,
                overview = new {
                    totalUsers,
                    totalCampaigns,
                    totalApplications,
                    totalInfluencers,
                    totalCompanies,
                    bannedUsers,
                    activeCampaigns,
                    completedCampaigns,
                    totalBudget,
                    totalPaid
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting analytics");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get analytics summary
    /// </summary>
    [HttpGet("analytics/summary")]
    public async Task<IActionResult> GetAnalyticsSummary()
    {
        try
        {
            var now = DateTime.UtcNow;
            var fiveMinutesAgo = now.AddMinutes(-5);
            var todayStart = now.Date;

            var activeUsersLast5Min = await _context.AuditLogs
                .Where(al => al.Timestamp >= fiveMinutesAgo)
                .Select(al => al.UserId)
                .Distinct()
                .CountAsync();

            var activeUsersToday = await _context.AuditLogs
                .Where(al => al.Timestamp >= todayStart)
                .Select(al => al.UserId)
                .Distinct()
                .CountAsync();

            var totalUsers = await _context.Users.CountAsync();
            var totalCampaigns = await _context.Campaigns.CountAsync();
            var totalComplaints = await _context.Complaints.CountAsync();

            return Ok(new
            {
                success = true,
                data = new
                {
                    activeUsersLast5Min = activeUsersLast5Min,
                    activeUsersToday = activeUsersToday,
                    totalUsers = totalUsers,
                    totalCampaigns = totalCampaigns,
                    totalComplaints = totalComplaints
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting analytics summary");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get all complaints
    /// </summary>
    [HttpGet("complaints")]
    public async Task<IActionResult> GetComplaints()
    {
        try
        {
            var complaints = await _context.Complaints
                .Include(c => c.Campaign)
                .Include(c => c.User)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new
                {
                    id = c.Id,
                    campaignId = c.CampaignId,
                    campaignTitle = c.Campaign != null ? c.Campaign.Title : "Unknown",
                    userId = c.UserId,
                    userEmail = c.User != null ? c.User.Email : "Unknown",
                    reason = c.Reason,
                    status = c.Status,
                    createdAt = c.CreatedAt,
                    resolvedAt = c.ResolvedAt
                })
                .ToListAsync();

            return Ok(new { success = true, data = complaints });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting complaints");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Resolve a complaint
    /// </summary>
    [HttpPatch("complaints/{id}/resolve")]
    public async Task<IActionResult> ResolveComplaint(Guid id)
    {
        try
        {
            var complaint = await _context.Complaints.FindAsync(id);
            if (complaint == null)
            {
                return NotFound(new { success = false, message = "Complaint not found" });
            }

            complaint.Status = "Resolved";
            complaint.ResolvedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Complaint resolved successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resolving complaint");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get all campaigns (for admin approval)
    /// </summary>
    [HttpGet("campaigns")]
    public async Task<IActionResult> GetAllCampaigns()
    {
        try
        {
            var campaigns = await _context.Campaigns
                .Include(c => c.Company)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new
                {
                    id = c.Id,
                    title = c.Title,
                    description = c.Description,
                    sector = c.Sector,
                    targetCity = c.TargetCity,
                    totalBudget = c.TotalBudget,
                    contentType = c.ContentType.ToString(),
                    status = c.Status.ToString(),
                    companyName = c.Company != null ? c.Company.CompanyName : "Unknown",
                    createdAt = c.CreatedAt,
                    startDate = c.StartDate,
                    endDate = c.EndDate
                })
                .ToListAsync();

            return Ok(new { success = true, campaigns = campaigns });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting campaigns");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Approve a campaign
    /// </summary>
    [HttpPatch("campaigns/{id}/approve")]
    public async Task<IActionResult> ApproveCampaign(Guid id)
    {
        try
        {
            var campaign = await _context.Campaigns.FindAsync(id);
            if (campaign == null)
            {
                return NotFound(new { success = false, message = "Campaign not found" });
            }

            campaign.Status = CampaignStatus.Active;
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Campaign approved successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error approving campaign");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Reject a campaign
    /// </summary>
    [HttpPatch("campaigns/{id}/reject")]
    public async Task<IActionResult> RejectCampaign(Guid id)
    {
        try
        {
            var campaign = await _context.Campaigns.FindAsync(id);
            if (campaign == null)
            {
                return NotFound(new { success = false, message = "Campaign not found" });
            }

            campaign.Status = CampaignStatus.Closed;
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Campaign rejected successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting campaign");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Pause a campaign
    /// </summary>
    [HttpPatch("campaigns/{id}/pause")]
    public async Task<IActionResult> PauseCampaign(string id)
    {
        try
        {
            if (!Guid.TryParse(id, out var campaignId))
            {
                return BadRequest(new { success = false, message = "Invalid campaign ID" });
            }

            var campaign = await _context.Campaigns.FindAsync(campaignId);
            if (campaign == null)
            {
                return NotFound(new { success = false, message = "Campaign not found" });
            }

            campaign.Status = CampaignStatus.Pending;
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Campaign paused successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error pausing campaign");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Activate a campaign
    /// </summary>
    [HttpPatch("campaigns/{id}/activate")]
    public async Task<IActionResult> ActivateCampaign(string id)
    {
        try
        {
            if (!Guid.TryParse(id, out var campaignId))
            {
                return BadRequest(new { success = false, message = "Invalid campaign ID" });
            }

            var campaign = await _context.Campaigns.FindAsync(campaignId);
            if (campaign == null)
            {
                return NotFound(new { success = false, message = "Campaign not found" });
            }

            campaign.Status = CampaignStatus.Active;
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Campaign activated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error activating campaign");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Cancel a campaign
    /// </summary>
    [HttpPatch("campaigns/{id}/cancel")]
    public async Task<IActionResult> CancelCampaign(string id)
    {
        try
        {
            if (!Guid.TryParse(id, out var campaignId))
            {
                return BadRequest(new { success = false, message = "Invalid campaign ID" });
            }

            var campaign = await _context.Campaigns.FindAsync(campaignId);
            if (campaign == null)
            {
                return NotFound(new { success = false, message = "Campaign not found" });
            }

            campaign.Status = CampaignStatus.Completed;
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Campaign cancelled successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling campaign");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }
}
