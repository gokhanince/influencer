using Microsoft.AspNetCore.Http;

namespace InfluencerAdvertiserPlatform.Services;

public interface IFileUploadService
{
    Task<(bool Success, string? FilePath, string Message)> UploadProfilePictureAsync(IFormFile file, Guid userId);
    Task<(bool Success, string? FilePath, string Message)> UploadCampaignImageAsync(IFormFile file, Guid campaignId);
    Task<(bool Success, string? FilePath, string Message)> UploadContentSubmissionAsync(IFormFile file, Guid submissionId);
    Task<(bool Success, string Message)> DeleteFileAsync(string filePath);
    bool ValidateImageFile(IFormFile file);
    bool ValidateVideoFile(IFormFile file);
}
