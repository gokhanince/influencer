using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.IO;
using System.Threading.Tasks;

#nullable disable

namespace InfluencerAdvertiserPlatform.Services;

public class FileUploadService : IFileUploadService
{
    private readonly ILogger<FileUploadService> _logger;
    private readonly string _uploadsFolder;
    private readonly string[] _allowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
    private readonly string[] _allowedVideoExtensions = { ".mp4", ".mov", ".avi" };
    private readonly long _maxFileSize = 10 * 1024 * 1024; // 10MB

    public FileUploadService(ILogger<FileUploadService> logger)
    {
        _logger = logger;
        _uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
        
        // Create uploads folder if it doesn't exist
        if (!Directory.Exists(_uploadsFolder))
        {
            Directory.CreateDirectory(_uploadsFolder);
        }
    }

    public Task<(bool Success, string? FilePath, string Message)> UploadProfilePictureAsync(IFormFile file, Guid userId)
    {
        try
        {
            // Create user-specific folder
            var userFolder = Path.Combine(_uploadsFolder!, "profiles", userId.ToString()!);
            Directory.CreateDirectory(userFolder);

            // Generate unique filename
            string fileExtension = Path.GetExtension(file.FileName!).ToLowerInvariant()!;
            var fileName = $"profile_{DateTime.UtcNow:yyyyMMddHHmmss}{fileExtension}";
            var filePath = Path.Combine(userFolder, fileName!);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            // Return relative path for database storage
            var relativePath = Path.Combine("uploads", "profiles", userId.ToString()!, fileName!).Replace("\\", "/").Replace(null, "");
            
            return Task.FromResult<(bool Success, string? FilePath, string Message)>((true, relativePath, "Profile picture uploaded successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading profile picture for user {UserId}", userId!);
            return Task.FromResult<(bool Success, string? FilePath, string Message)>((false, null, "Error uploading profile picture"));
        }
    }

    public Task<(bool Success, string? FilePath, string Message)> UploadCampaignImageAsync(IFormFile file, Guid campaignId)
    {
        try
        {
            // Create campaign-specific folder
            var campaignFolder = Path.Combine(_uploadsFolder!, "campaigns", campaignId.ToString()!);
            Directory.CreateDirectory(campaignFolder);

            // Generate unique filename
            string fileExtension = Path.GetExtension(file.FileName!).ToLowerInvariant()!;
            var fileName = $"campaign_{DateTime.UtcNow:yyyyMMddHHmmss}{fileExtension}";
            var filePath = Path.Combine(campaignFolder, fileName!);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            // Return relative path for database storage
            var relativePath = Path.Combine("uploads", "campaigns", campaignId.ToString()!, fileName!).Replace("\\", "/").Replace(null, "");
            
            return Task.FromResult<(bool Success, string? FilePath, string Message)>((true, relativePath, "Campaign image uploaded successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading campaign image for campaign {CampaignId}", campaignId!);
            return Task.FromResult<(bool Success, string? FilePath, string Message)>((false, null, "Error uploading campaign image"));
        }
    }

    public Task<(bool Success, string? FilePath, string Message)> UploadContentSubmissionAsync(IFormFile file, Guid submissionId)
    {
        try
        {
            // Create submission-specific folder
            var submissionFolder = Path.Combine(_uploadsFolder!, "submissions", submissionId.ToString()!);
            Directory.CreateDirectory(submissionFolder);

            // Generate unique filename
            string fileExtension = Path.GetExtension(file.FileName!).ToLowerInvariant()!;
            var fileName = $"submission_{DateTime.UtcNow:yyyyMMddHHmmss}{fileExtension}";
            var filePath = Path.Combine(submissionFolder, fileName!);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            // Return relative path for database storage
            string relativePath = Path.Combine("uploads", "submissions", submissionId.ToString()!, fileName!).Replace("\\", "/").Replace(null, "");
            
            return Task.FromResult<(bool Success, string? FilePath, string Message)>((true, relativePath, "Content submission uploaded successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading content submission for submission {SubmissionId}", submissionId!);
            return Task.FromResult<(bool Success, string? FilePath, string Message)>((false, null, "Error uploading content submission"));
        }
    }

    public Task<(bool Success, string Message)> DeleteFileAsync(string filePath)
    {
        try
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return Task.FromResult<(bool Success, string Message)>((false, "File path is required"));
            }

            // Convert relative path to absolute path
            var absolutePath = Path.Combine(Directory.GetCurrentDirectory()!, "wwwroot", filePath!);
            
            if (System.IO.File.Exists(absolutePath))
            {
                System.IO.File.Delete(absolutePath);
                return Task.FromResult<(bool Success, string Message)>((true, "File deleted successfully"));
            }
            else
            {
                return Task.FromResult<(bool Success, string Message)>((false, "File not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting file {FilePath}", filePath!);
            return Task.FromResult<(bool Success, string Message)>((false, "Error deleting file"));
        }
    }

    public bool ValidateImageFile(IFormFile file)
    {
        if (file.FileName == null || file.Length == 0)
            return false;

        if (file.Length > _maxFileSize)
            return false;

        string fileExtension = Path.GetExtension(file.FileName!).ToLowerInvariant()!;
        return _allowedImageExtensions.Contains(fileExtension!);
    }

    public bool ValidateVideoFile(IFormFile file)
    {
        if (file.FileName == null || file.Length == 0)
            return false;

        if (file.Length > _maxFileSize)
            return false;

        string fileExtension = Path.GetExtension(file.FileName!).ToLowerInvariant()!;
        return _allowedVideoExtensions.Contains(fileExtension!);
    }
}
