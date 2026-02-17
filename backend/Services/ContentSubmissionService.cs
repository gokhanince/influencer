using Microsoft.EntityFrameworkCore;
using InfluencerAdvertiserPlatform.Data;
using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Services;

public class ContentSubmissionService : IContentSubmissionService
{
    private readonly ApplicationDbContext _context;
    private readonly IContentValidationService _validationService;
    private readonly IEscrowService _escrowService;
    private readonly IPaymentService _paymentService;
    private readonly IAuditService _auditService;

    public ContentSubmissionService(
        ApplicationDbContext context,
        IContentValidationService validationService,
        IEscrowService escrowService,
        IPaymentService paymentService,
        IAuditService auditService)
    {
        _context = context;
        _validationService = validationService;
        _escrowService = escrowService;
        _paymentService = paymentService;
        _auditService = auditService;
    }

    public async Task<ContentSubmission?> SubmitContentAsync(Guid applicationId, string postUrl, string screenshotUrl)
    {
        if (string.IsNullOrWhiteSpace(postUrl) || string.IsNullOrWhiteSpace(screenshotUrl))
        {
            return null;
        }

        var application = await _context.CampaignApplications
            .Include(a => a.Campaign)
            .FirstOrDefaultAsync(a => a.Id == applicationId);

        if (application == null)
        {
            return null;
        }

        // Validate content
        var (isValid, validationResult) = await _validationService.ValidateContentAsync(applicationId, postUrl, screenshotUrl);

        var submission = new ContentSubmission
        {
            Id = Guid.NewGuid(),
            ApplicationId = applicationId,
            PostUrl = postUrl,
            ScreenshotUrl = screenshotUrl,
            SubmittedAt = DateTime.UtcNow,
            ApprovalStatus = ApprovalStatus.Pending,
            ValidationResult = validationResult
        };

        _context.ContentSubmissions.Add(submission);
        await _context.SaveChangesAsync();

        var influencer = await _context.InfluencerProfiles.FindAsync(application.InfluencerId);
        await _auditService.LogActionAsync(influencer?.UserId, "CONTENT_SUBMITTED", "ContentSubmission", submission.Id, null,
            $"{{\"postUrl\":\"{postUrl}\",\"status\":\"Pending\",\"isValid\":{isValid.ToString().ToLower()}}}");

        return submission;
    }

    public async Task<ContentSubmission?> GetSubmissionAsync(Guid submissionId)
    {
        return await _context.ContentSubmissions
            .Include(c => c.Application)
            .FirstOrDefaultAsync(c => c.Id == submissionId);
    }

    public async Task<IEnumerable<ContentSubmission>> GetApplicationSubmissionsAsync(Guid applicationId)
    {
        return await _context.ContentSubmissions
            .Where(c => c.ApplicationId == applicationId)
            .OrderByDescending(c => c.SubmittedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ContentSubmission>> GetCampaignSubmissionsAsync(Guid campaignId)
    {
        return await _context.ContentSubmissions
            .Where(c => c.Application!.CampaignId == campaignId)
            .Include(c => c.Application)
            .OrderByDescending(c => c.SubmittedAt)
            .ToListAsync();
    }

    public async Task<(bool Success, string Message)> ApproveSubmissionAsync(Guid submissionId)
    {
        var submission = await _context.ContentSubmissions
            .Include(c => c.Application)
            .FirstOrDefaultAsync(c => c.Id == submissionId);

        if (submission == null)
        {
            return (false, "Submission not found");
        }

        if (submission.ApprovalStatus != ApprovalStatus.Pending)
        {
            return (false, "Can only approve pending submissions");
        }

        submission.ApprovalStatus = ApprovalStatus.Approved;
        submission.ApprovedAt = DateTime.UtcNow;

        _context.ContentSubmissions.Update(submission);

        // Release payment from escrow
        var application = submission.Application;
        if (application != null)
        {
            var campaign = await _context.Campaigns.FindAsync(application.CampaignId);
            if (campaign != null)
            {
                // Release payment from escrow
                var (releaseSuccess, releaseMessage) = await _escrowService.ReleasePaymentAsync(campaign.Id, application.OfferedPrice);

                if (!releaseSuccess)
                {
                    return (false, $"Failed to release payment: {releaseMessage}");
                }

                // Create payment record
                var payment = await _paymentService.CreatePaymentAsync(application.InfluencerId, submissionId, application.OfferedPrice);

                if (payment == null)
                {
                    return (false, "Failed to create payment record");
                }
            }
        }

        await _context.SaveChangesAsync();

        var influencer = await _context.InfluencerProfiles.FindAsync(application?.InfluencerId);
        var company = await _context.CompanyProfiles.FindAsync((await _context.Campaigns.FindAsync(application?.CampaignId))?.CompanyId);

        await _auditService.LogActionAsync(company?.UserId, "CONTENT_APPROVED", "ContentSubmission", submissionId,
            "{\"approvalStatus\":\"Pending\"}", "{\"approvalStatus\":\"Approved\"}");

        return (true, "Submission approved successfully");
    }

    public async Task<(bool Success, string Message)> RejectSubmissionAsync(Guid submissionId, string rejectionReason)
    {
        var submission = await _context.ContentSubmissions
            .Include(c => c.Application)
            .FirstOrDefaultAsync(c => c.Id == submissionId);

        if (submission == null)
        {
            return (false, "Submission not found");
        }

        if (submission.ApprovalStatus != ApprovalStatus.Pending)
        {
            return (false, "Can only reject pending submissions");
        }

        submission.ApprovalStatus = ApprovalStatus.Rejected;
        submission.RejectionReason = rejectionReason;

        _context.ContentSubmissions.Update(submission);
        await _context.SaveChangesAsync();

        var influencer = await _context.InfluencerProfiles.FindAsync(submission.Application?.InfluencerId);
        var company = await _context.CompanyProfiles.FindAsync((await _context.Campaigns.FindAsync(submission.Application?.CampaignId))?.CompanyId);

        await _auditService.LogActionAsync(company?.UserId, "CONTENT_REJECTED", "ContentSubmission", submissionId,
            "{\"approvalStatus\":\"Pending\"}", $"{{\"approvalStatus\":\"Rejected\",\"reason\":\"{rejectionReason}\"}}");

        return (true, "Submission rejected successfully");
    }
}
