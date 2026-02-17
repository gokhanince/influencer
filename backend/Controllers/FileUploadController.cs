using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using InfluencerAdvertiserPlatform.Services;

#nullable disable

namespace InfluencerAdvertiserPlatform.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FileUploadController : ControllerBase
{
    private readonly IFileUploadService _fileUploadService;
    private readonly ILogger<FileUploadController> _logger;

    public FileUploadController(IFileUploadService fileUploadService, ILogger<FileUploadController> logger)
    {
        _fileUploadService = fileUploadService;
        _logger = logger;
    }

    /// <summary>
    /// Upload profile picture
    /// </summary>
    [HttpPost("profile-picture")]
    public async Task<IActionResult> UploadProfilePicture(IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { success = false, message = "No file uploaded" });
            }

            // Get user ID from token
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized(new { success = false, message = "User not authenticated" });
            }

            // Validate file
            if (!_fileUploadService.ValidateImageFile(file))
            {
                return BadRequest(new { success = false, message = "Invalid file format. Only JPG, PNG, and GIF files are allowed." });
            }

            var result = await _fileUploadService.UploadProfilePictureAsync(file, userId);

            if (result.Success)
            {
                return Ok(new { 
                    success = true, 
                    message = "Profile picture uploaded successfully",
                    filePath = result.FilePath 
                });
            }
            else
            {
                return BadRequest(new { success = false, message = result.Message });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading profile picture");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Upload campaign image
    /// </summary>
    [HttpPost("campaign-image")]
    public async Task<IActionResult> UploadCampaignImage(IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { success = false, message = "No file uploaded" });
            }

            // Get campaign ID from form data
            var campaignIdStr = Request.Form["campaignId"];
            if (string.IsNullOrEmpty(campaignIdStr) || !Guid.TryParse(campaignIdStr, out var campaignId))
            {
                return BadRequest(new { success = false, message = "Invalid campaign ID" });
            }

            // Validate file
            if (!_fileUploadService.ValidateImageFile(file))
            {
                return BadRequest(new { success = false, message = "Invalid file format. Only JPG, PNG, and GIF files are allowed." });
            }

            var result = await _fileUploadService.UploadCampaignImageAsync(file, campaignId);

            if (result.Success)
            {
                return Ok(new { 
                    success = true, 
                    message = "Campaign image uploaded successfully",
                    filePath = result.FilePath 
                });
            }
            else
            {
                return BadRequest(new { success = false, message = result.Message });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading campaign image");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Upload content submission file
    /// </summary>
    [HttpPost("content-submission")]
    public async Task<IActionResult> UploadContentSubmission(IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { success = false, message = "No file uploaded" });
            }

            // Get submission ID from form data
            var submissionIdStr = Request.Form["submissionId"];
            if (string.IsNullOrEmpty(submissionIdStr) || !Guid.TryParse(submissionIdStr, out var submissionId))
            {
                return BadRequest(new { success = false, message = "Invalid submission ID" });
            }

            // Validate file (image or video)
            if (!_fileUploadService.ValidateImageFile(file) && !_fileUploadService.ValidateVideoFile(file))
            {
                return BadRequest(new { success = false, message = "Invalid file format. Only JPG, PNG, GIF, MP4, and MOV files are allowed." });
            }

            var result = await _fileUploadService.UploadContentSubmissionAsync(file, submissionId);

            if (result.Success)
            {
                return Ok(new { 
                    success = true, 
                    message = "Content submission uploaded successfully",
                    filePath = result.FilePath 
                });
            }
            else
            {
                return BadRequest(new { success = false, message = result.Message });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading content submission");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }

    /// <summary>
    /// Delete file
    /// </summary>
    [HttpDelete("delete")]
    public async Task<IActionResult> DeleteFile([FromBody] DeleteFileRequest request)
    {
        try
        {
            if (string.IsNullOrEmpty(request.FilePath))
            {
                return BadRequest(new { success = false, message = "File path is required" });
            }

            var result = await _fileUploadService.DeleteFileAsync(request.FilePath);

            if (result.Success)
            {
                return Ok(new { success = true, message = "File deleted successfully" });
            }
            else
            {
                return BadRequest(new { success = false, message = result.Message });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting file");
            return StatusCode(500, new { success = false, message = "Internal server error" });
        }
    }
}

public class DeleteFileRequest
{
    public string FilePath { get; set; } = string.Empty;
}
