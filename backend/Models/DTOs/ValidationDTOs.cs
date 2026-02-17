using System.ComponentModel.DataAnnotations;
using InfluencerAdvertiserPlatform.Validators;

namespace InfluencerAdvertiserPlatform.Models.DTOs;

/// <summary>
/// DTO for campaign creation with validation
/// </summary>
public class CreateCampaignDto
{
    [Required(ErrorMessage = "Campaign title is required")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Campaign title must be between 5 and 200 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Target city is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Target city must be between 2 and 100 characters")]
    public string TargetCity { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sector is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Sector must be between 2 and 100 characters")]
    public string Sector { get; set; } = string.Empty;

    [Required(ErrorMessage = "Total budget is required")]
    [Range(100, 1000000, ErrorMessage = "Total budget must be between 100 and 1,000,000")]
    public decimal TotalBudget { get; set; }

    [Required(ErrorMessage = "Content type is required")]
    public int ContentType { get; set; }

    [Required(ErrorMessage = "Start date is required")]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "End date is required")]
    public DateTime EndDate { get; set; }

    [Range(0, 1000000, ErrorMessage = "Minimum followers must be between 0 and 1,000,000")]
    public int MinFollowers { get; set; }

    [StringLength(100, ErrorMessage = "City filter must not exceed 100 characters")]
    public string? CityFilter { get; set; }

    [StringLength(1000, ErrorMessage = "Caption template must not exceed 1000 characters")]
    public string? CaptionTemplate { get; set; }
}

/// <summary>
/// DTO for campaign application with validation
/// </summary>
public class CreateApplicationDto
{
    [Required(ErrorMessage = "Campaign ID is required")]
    public Guid CampaignId { get; set; }

    [Required(ErrorMessage = "Offered price is required")]
    [Range(0.01, 1000000, ErrorMessage = "Offered price must be between 0.01 and 1,000,000")]
    public decimal OfferedPrice { get; set; }
}

/// <summary>
/// DTO for company profile update with validation
/// </summary>
public class UpdateCompanyProfileDto
{
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Company name must be between 2 and 200 characters")]
    public string? CompanyName { get; set; }

    [StringLength(1000, ErrorMessage = "Description must not exceed 1000 characters")]
    public string? Description { get; set; }

    [StringLength(100, ErrorMessage = "Website must not exceed 100 characters")]
    [Url(ErrorMessage = "Website must be a valid URL")]
    public string? Website { get; set; }

    [StringLength(20, ErrorMessage = "Phone number must not exceed 20 characters")]
    [Phone(ErrorMessage = "Phone number is not valid")]
    public string? PhoneNumber { get; set; }

    [StringLength(100, ErrorMessage = "City must not exceed 100 characters")]
    public string? City { get; set; }

    [StringLength(100, ErrorMessage = "Country must not exceed 100 characters")]
    public string? Country { get; set; }
}

/// <summary>
/// DTO for influencer profile update with validation
/// </summary>
public class UpdateInfluencerProfileDto
{
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 100 characters")]
    public string? FullName { get; set; }

    [StringLength(1000, ErrorMessage = "Bio must not exceed 1000 characters")]
    public string? Bio { get; set; }

    [StringLength(100, ErrorMessage = "Instagram handle must not exceed 100 characters")]
    public string? InstagramHandle { get; set; }

    [Range(0, 100000000, ErrorMessage = "Instagram followers must be between 0 and 100,000,000")]
    public int? InstagramFollowers { get; set; }

    [StringLength(100, ErrorMessage = "TikTok handle must not exceed 100 characters")]
    public string? TikTokHandle { get; set; }

    [Range(0, 100000000, ErrorMessage = "TikTok followers must be between 0 and 100,000,000")]
    public int? TikTokFollowers { get; set; }

    [StringLength(100, ErrorMessage = "YouTube channel must not exceed 100 characters")]
    public string? YouTubeChannel { get; set; }

    [Range(0, 100000000, ErrorMessage = "YouTube subscribers must be between 0 and 100,000,000")]
    public int? YouTubeSubscribers { get; set; }

    [Range(0, 1000000, ErrorMessage = "Hourly rate must be between 0 and 1,000,000")]
    public decimal? HourlyRate { get; set; }

    [Range(0, 1000000, ErrorMessage = "Daily rate must be between 0 and 1,000,000")]
    public decimal? DailyRate { get; set; }

    [StringLength(100, ErrorMessage = "City must not exceed 100 characters")]
    public string? City { get; set; }

    [StringLength(100, ErrorMessage = "Country must not exceed 100 characters")]
    public string? Country { get; set; }
}

/// <summary>
/// DTO for content submission with validation
/// </summary>
public class CreateContentSubmissionDto
{
    [Required(ErrorMessage = "Campaign ID is required")]
    public Guid CampaignId { get; set; }

    [Required(ErrorMessage = "Content type is required")]
    public int ContentType { get; set; }

    [StringLength(1000, ErrorMessage = "Caption must not exceed 1000 characters")]
    public string? Caption { get; set; }

    [StringLength(500, ErrorMessage = "Hashtags must not exceed 500 characters")]
    public string? Hashtags { get; set; }
}

/// <summary>
/// DTO for payment with validation
/// </summary>
public class CreatePaymentDto
{
    [Required(ErrorMessage = "Amount is required")]
    [Range(0.01, 1000000, ErrorMessage = "Amount must be between 0.01 and 1,000,000")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "Payment method is required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Payment method must be between 2 and 50 characters")]
    public string PaymentMethod { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description must not exceed 500 characters")]
    public string? Description { get; set; }
}

/// <summary>
/// DTO for password change with validation
/// </summary>
public class ChangePasswordDto
{
    [Required(ErrorMessage = "Current password is required")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "New password is required")]
    [StrongPassword(ErrorMessage = "New password must be at least 8 characters and contain uppercase, lowercase, digit, and special character")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password confirmation is required")]
    [Compare("NewPassword", ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

/// <summary>
/// DTO for password reset with validation
/// </summary>
public class ResetPasswordDto
{
    [Required(ErrorMessage = "Email is required")]
    [ValidEmail(ErrorMessage = "Email is not valid")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Reset token is required")]
    public string ResetToken { get; set; } = string.Empty;

    [Required(ErrorMessage = "New password is required")]
    [StrongPassword(ErrorMessage = "New password must be at least 8 characters and contain uppercase, lowercase, digit, and special character")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password confirmation is required")]
    [Compare("NewPassword", ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

/// <summary>
/// DTO for user registration with validation
/// </summary>
public class RegisterUserDto
{
    [Required(ErrorMessage = "Email is required")]
    [ValidEmail(ErrorMessage = "Email is not valid")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [StrongPassword(ErrorMessage = "Password must be at least 8 characters and contain uppercase, lowercase, digit, and special character")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password confirmation is required")]
    [Compare("Password", ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Role is required")]
    [RegularExpression("^(Company|Influencer|Admin)$", ErrorMessage = "Role must be Company, Influencer, or Admin")]
    public string Role { get; set; } = string.Empty;
}

/// <summary>
/// DTO for user login with validation
/// </summary>
public class LoginUserDto
{
    [Required(ErrorMessage = "Email is required")]
    [ValidEmail(ErrorMessage = "Email is not valid")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// Validation error response
/// </summary>
public class ValidationErrorResponse
{
    public bool Success { get; set; } = false;
    public string Message { get; set; } = "Validation failed";
    public Dictionary<string, List<string>> Errors { get; set; } = new();
}

/// <summary>
/// Field validation error
/// </summary>
public class FieldError
{
    public string Field { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
