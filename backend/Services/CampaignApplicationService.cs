using Microsoft.EntityFrameworkCore;
using InfluencerAdvertiserPlatform.Data;
using InfluencerAdvertiserPlatform.Models;
using System.Text.Json;

namespace InfluencerAdvertiserPlatform.Services;

public class CampaignApplicationService : ICampaignApplicationService
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditService _auditService;
    private readonly IEmailService _emailService;
    private readonly ILogger<CampaignApplicationService> _logger;

    public CampaignApplicationService(ApplicationDbContext context, IAuditService auditService, IEmailService emailService, ILogger<CampaignApplicationService> logger)
    {
        _context = context;
        _auditService = auditService;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<CampaignApplication?> CreateApplicationAsync(Guid campaignId, Guid influencerId, decimal offeredPrice)
    {
        if (offeredPrice <= 0)
        {
            return null;
        }

        // Check if influencer is qualified
        if (!await IsInfluencerQualifiedAsync(influencerId, campaignId))
        {
            return null;
        }

        // Check if influencer already applied
        var existingApplication = await _context.CampaignApplications
            .FirstOrDefaultAsync(a => a.CampaignId == campaignId && a.InfluencerId == influencerId);

        if (existingApplication != null)
        {
            return null;
        }

        var application = new CampaignApplication
        {
            Id = Guid.NewGuid(),
            CampaignId = campaignId,
            InfluencerId = influencerId,
            OfferedPrice = offeredPrice,
            Status = ApplicationStatus.Pending,
            AppliedAt = DateTime.UtcNow
        };

        _context.CampaignApplications.Add(application);
        await _context.SaveChangesAsync();

        var influencer = await _context.InfluencerProfiles.FindAsync(influencerId);
        await _auditService.LogActionAsync(influencer?.UserId, "CAMPAIGN_APPLICATION_CREATED", "CampaignApplication", application.Id, null,
            $"{{\"offeredPrice\":{offeredPrice},\"status\":\"Pending\"}}");

        return application;
    }

    public async Task<CampaignApplication?> GetApplicationAsync(Guid applicationId)
    {
        return await _context.CampaignApplications
            .Include(a => a.Campaign)
            .Include(a => a.Influencer)
            .FirstOrDefaultAsync(a => a.Id == applicationId);
    }

    public async Task<IEnumerable<CampaignApplication>> GetCampaignApplicationsAsync(Guid campaignId)
    {
        return await _context.CampaignApplications
            .Where(a => a.CampaignId == campaignId)
            .Include(a => a.Influencer)
            .OrderByDescending(a => a.Influencer!.Score)
            .ToListAsync();
    }

    public async Task<IEnumerable<CampaignApplication>> GetInfluencerApplicationsAsync(Guid influencerId)
    {
        return await _context.CampaignApplications
            .Where(a => a.InfluencerId == influencerId)
            .Include(a => a.Campaign)
            .OrderByDescending(a => a.AppliedAt)
            .ToListAsync();
    }

    public async Task<(bool Success, string Message)> ApproveApplicationAsync(Guid applicationId)
    {
        var application = await _context.CampaignApplications.FindAsync(applicationId);
        if (application == null)
        {
            return (false, "Application not found");
        }

        if (application.Status != ApplicationStatus.Pending)
        {
            return (false, "Can only approve pending applications");
        }

        application.Status = ApplicationStatus.Approved;
        application.UpdatedAt = DateTime.UtcNow;

        _context.CampaignApplications.Update(application);
        await _context.SaveChangesAsync();

        var influencer = await _context.InfluencerProfiles.FindAsync(application.InfluencerId);
        var campaign = await _context.Campaigns.FindAsync(application.CampaignId);
        var company = await _context.CompanyProfiles.FindAsync(campaign?.CompanyId);

        await _auditService.LogActionAsync(company?.UserId, "CAMPAIGN_APPLICATION_APPROVED", "CampaignApplication", applicationId,
            "{\"status\":\"Pending\"}", "{\"status\":\"Approved\"}");

        // Send approval email to influencer asynchronously
        if (influencer != null && campaign != null)
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    var influencerUser = await _context.Users.FindAsync(influencer.UserId);
                    if (influencerUser != null)
                    {
                        await _emailService.SendApplicationApprovedEmailAsync(influencerUser.Email, campaign.Title, application.OfferedPrice);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Failed to send approval email for application {applicationId}");
                }
            });
        }

        return (true, "Application approved successfully");
    }

    public async Task<(bool Success, string Message)> RejectApplicationAsync(Guid applicationId)
    {
        var application = await _context.CampaignApplications.FindAsync(applicationId);
        if (application == null)
        {
            return (false, "Application not found");
        }

        if (application.Status != ApplicationStatus.Pending)
        {
            return (false, "Can only reject pending applications");
        }

        application.Status = ApplicationStatus.Rejected;
        application.UpdatedAt = DateTime.UtcNow;

        _context.CampaignApplications.Update(application);
        await _context.SaveChangesAsync();

        var influencer = await _context.InfluencerProfiles.FindAsync(application.InfluencerId);
        var campaign = await _context.Campaigns.FindAsync(application.CampaignId);
        var company = await _context.CompanyProfiles.FindAsync(campaign?.CompanyId);

        await _auditService.LogActionAsync(company?.UserId, "CAMPAIGN_APPLICATION_REJECTED", "CampaignApplication", applicationId,
            "{\"status\":\"Pending\"}", "{\"status\":\"Rejected\"}");

        // Send rejection email to influencer asynchronously
        if (influencer != null && campaign != null)
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    var influencerUser = await _context.Users.FindAsync(influencer.UserId);
                    if (influencerUser != null)
                    {
                        await _emailService.SendApplicationRejectedEmailAsync(influencerUser.Email, campaign.Title);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Failed to send rejection email for application {applicationId}");
                }
            });
        }        return (true, "Application rejected successfully");
    }

    public async Task<IEnumerable<InfluencerProfile>> GetMatchingInfluencersAsync(Guid campaignId)
    {
        var campaign = await _context.Campaigns
            .Include(c => c.Rule)
            .FirstOrDefaultAsync(c => c.Id == campaignId);

        if (campaign?.Rule == null)
        {
            return new List<InfluencerProfile>();
        }

        var mandatoryTags = JsonSerializer.Deserialize<string[]>(campaign.Rule.MandatoryTags) ?? new string[] { };

        var matchingInfluencers = await _context.InfluencerProfiles
            .Where(i => !i.IsBlacklisted &&
                        i.FollowerCount >= campaign.Rule.MinFollowers &&
                        i.City == campaign.Rule.CityFilter &&
                        i.Niche == campaign.Sector)
            .OrderByDescending(i => i.Score)
            .ToListAsync();

        return matchingInfluencers;
    }

    public async Task<bool> IsInfluencerQualifiedAsync(Guid influencerId, Guid campaignId)
    {
        var influencer = await _context.InfluencerProfiles.FindAsync(influencerId);
        if (influencer == null || influencer.IsBlacklisted)
        {
            return false;
        }

        var campaign = await _context.Campaigns
            .Include(c => c.Rule)
            .FirstOrDefaultAsync(c => c.Id == campaignId);

        if (campaign?.Rule == null)
        {
            return false;
        }

        // Check minimum followers
        if (influencer.FollowerCount < campaign.Rule.MinFollowers)
        {
            return false;
        }

        // Check city filter
        if (influencer.City != campaign.Rule.CityFilter)
        {
            return false;
        }

        // Check niche match
        if (influencer.Niche != campaign.Sector)
        {
            return false;
        }

        return true;
    }
}
