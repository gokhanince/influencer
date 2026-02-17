using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Services;

public interface IContentSubmissionService
{
    Task<ContentSubmission?> SubmitContentAsync(Guid applicationId, string postUrl, string screenshotUrl);
    Task<ContentSubmission?> GetSubmissionAsync(Guid submissionId);
    Task<IEnumerable<ContentSubmission>> GetApplicationSubmissionsAsync(Guid applicationId);
    Task<IEnumerable<ContentSubmission>> GetCampaignSubmissionsAsync(Guid campaignId);
    Task<(bool Success, string Message)> ApproveSubmissionAsync(Guid submissionId);
    Task<(bool Success, string Message)> RejectSubmissionAsync(Guid submissionId, string rejectionReason);
}
