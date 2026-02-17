using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using InfluencerAdvertiserPlatform.Models.DTOs;
using InfluencerAdvertiserPlatform.Validators;

namespace InfluencerAdvertiserPlatform.Services;

public class ValidationService : IValidationService
{
    private readonly ILogger<ValidationService> _logger;

    public ValidationService(ILogger<ValidationService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Validate a DTO using data annotations
    /// </summary>
    public List<ValidationResult> ValidateDto<T>(T dto) where T : class
    {
        var context = new ValidationContext(dto);
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(dto, context, results, validateAllProperties: true);
        return results;
    }

    /// <summary>
    /// Validate campaign creation DTO
    /// </summary>
    public List<string> ValidateCreateCampaign(CreateCampaignDto dto)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(dto.Title))
            errors.Add("Campaign title is required");
        else if (dto.Title.Length < 5 || dto.Title.Length > 200)
            errors.Add("Campaign title must be between 5 and 200 characters");

        if (string.IsNullOrWhiteSpace(dto.TargetCity))
            errors.Add("Target city is required");
        else if (dto.TargetCity.Length < 2 || dto.TargetCity.Length > 100)
            errors.Add("Target city must be between 2 and 100 characters");

        if (string.IsNullOrWhiteSpace(dto.Sector))
            errors.Add("Sector is required");
        else if (dto.Sector.Length < 2 || dto.Sector.Length > 100)
            errors.Add("Sector must be between 2 and 100 characters");

        if (dto.TotalBudget <= 0 || dto.TotalBudget > 1000000)
            errors.Add("Total budget must be between 100 and 1,000,000");

        if (dto.ContentType < 0 || dto.ContentType > 5)
            errors.Add("Invalid content type");

        if (dto.StartDate == default)
            errors.Add("Start date is required");

        if (dto.EndDate == default)
            errors.Add("End date is required");

        if (dto.StartDate >= dto.EndDate)
            errors.Add("Start date must be before end date");

        if (dto.MinFollowers < 0 || dto.MinFollowers > 1000000)
            errors.Add("Minimum followers must be between 0 and 1,000,000");

        if (!string.IsNullOrEmpty(dto.CityFilter) && dto.CityFilter.Length > 100)
            errors.Add("City filter must not exceed 100 characters");

        if (!string.IsNullOrEmpty(dto.CaptionTemplate) && dto.CaptionTemplate.Length > 1000)
            errors.Add("Caption template must not exceed 1000 characters");

        return errors;
    }

    /// <summary>
    /// Validate campaign application DTO
    /// </summary>
    public List<string> ValidateCreateApplication(CreateApplicationDto dto)
    {
        var errors = new List<string>();

        if (dto.CampaignId == Guid.Empty)
            errors.Add("Campaign ID is required");

        if (dto.OfferedPrice <= 0 || dto.OfferedPrice > 1000000)
            errors.Add("Offered price must be between 0.01 and 1,000,000");

        return errors;
    }

    /// <summary>
    /// Validate company profile update DTO
    /// </summary>
    public List<string> ValidateUpdateCompanyProfile(UpdateCompanyProfileDto dto)
    {
        var errors = new List<string>();

        if (!string.IsNullOrEmpty(dto.CompanyName))
        {
            if (dto.CompanyName.Length < 2 || dto.CompanyName.Length > 200)
                errors.Add("Company name must be between 2 and 200 characters");
        }

        if (!string.IsNullOrEmpty(dto.Description) && dto.Description.Length > 1000)
            errors.Add("Description must not exceed 1000 characters");

        if (!string.IsNullOrEmpty(dto.Website))
        {
            if (!IsValidUrl(dto.Website))
                errors.Add("Website must be a valid URL");
        }

        if (!string.IsNullOrEmpty(dto.PhoneNumber))
        {
            if (!IsValidPhoneNumber(dto.PhoneNumber))
                errors.Add("Phone number is not valid");
        }

        if (!string.IsNullOrEmpty(dto.City) && dto.City.Length > 100)
            errors.Add("City must not exceed 100 characters");

        if (!string.IsNullOrEmpty(dto.Country) && dto.Country.Length > 100)
            errors.Add("Country must not exceed 100 characters");

        return errors;
    }

    /// <summary>
    /// Validate influencer profile update DTO
    /// </summary>
    public List<string> ValidateUpdateInfluencerProfile(UpdateInfluencerProfileDto dto)
    {
        var errors = new List<string>();

        if (!string.IsNullOrEmpty(dto.FullName))
        {
            if (dto.FullName.Length < 2 || dto.FullName.Length > 100)
                errors.Add("Full name must be between 2 and 100 characters");
        }

        if (!string.IsNullOrEmpty(dto.Bio) && dto.Bio.Length > 1000)
            errors.Add("Bio must not exceed 1000 characters");

        if (!string.IsNullOrEmpty(dto.InstagramHandle) && dto.InstagramHandle.Length > 100)
            errors.Add("Instagram handle must not exceed 100 characters");

        if (dto.InstagramFollowers.HasValue && (dto.InstagramFollowers < 0 || dto.InstagramFollowers > 100000000))
            errors.Add("Instagram followers must be between 0 and 100,000,000");

        if (!string.IsNullOrEmpty(dto.TikTokHandle) && dto.TikTokHandle.Length > 100)
            errors.Add("TikTok handle must not exceed 100 characters");

        if (dto.TikTokFollowers.HasValue && (dto.TikTokFollowers < 0 || dto.TikTokFollowers > 100000000))
            errors.Add("TikTok followers must be between 0 and 100,000,000");

        if (!string.IsNullOrEmpty(dto.YouTubeChannel) && dto.YouTubeChannel.Length > 100)
            errors.Add("YouTube channel must not exceed 100 characters");

        if (dto.YouTubeSubscribers.HasValue && (dto.YouTubeSubscribers < 0 || dto.YouTubeSubscribers > 100000000))
            errors.Add("YouTube subscribers must be between 0 and 100,000,000");

        if (dto.HourlyRate.HasValue && (dto.HourlyRate < 0 || dto.HourlyRate > 1000000))
            errors.Add("Hourly rate must be between 0 and 1,000,000");

        if (dto.DailyRate.HasValue && (dto.DailyRate < 0 || dto.DailyRate > 1000000))
            errors.Add("Daily rate must be between 0 and 1,000,000");

        if (!string.IsNullOrEmpty(dto.City) && dto.City.Length > 100)
            errors.Add("City must not exceed 100 characters");

        if (!string.IsNullOrEmpty(dto.Country) && dto.Country.Length > 100)
            errors.Add("Country must not exceed 100 characters");

        return errors;
    }

    /// <summary>
    /// Validate content submission DTO
    /// </summary>
    public List<string> ValidateCreateContentSubmission(CreateContentSubmissionDto dto)
    {
        var errors = new List<string>();

        if (dto.CampaignId == Guid.Empty)
            errors.Add("Campaign ID is required");

        if (dto.ContentType < 0 || dto.ContentType > 5)
            errors.Add("Invalid content type");

        if (!string.IsNullOrEmpty(dto.Caption) && dto.Caption.Length > 1000)
            errors.Add("Caption must not exceed 1000 characters");

        if (!string.IsNullOrEmpty(dto.Hashtags) && dto.Hashtags.Length > 500)
            errors.Add("Hashtags must not exceed 500 characters");

        return errors;
    }

    /// <summary>
    /// Validate payment DTO
    /// </summary>
    public List<string> ValidateCreatePayment(CreatePaymentDto dto)
    {
        var errors = new List<string>();

        if (dto.Amount <= 0 || dto.Amount > 1000000)
            errors.Add("Amount must be between 0.01 and 1,000,000");

        if (string.IsNullOrWhiteSpace(dto.PaymentMethod))
            errors.Add("Payment method is required");
        else if (dto.PaymentMethod.Length < 2 || dto.PaymentMethod.Length > 50)
            errors.Add("Payment method must be between 2 and 50 characters");

        if (!string.IsNullOrEmpty(dto.Description) && dto.Description.Length > 500)
            errors.Add("Description must not exceed 500 characters");

        return errors;
    }

    /// <summary>
    /// Validate password change DTO
    /// </summary>
    public List<string> ValidateChangePassword(ChangePasswordDto dto)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(dto.CurrentPassword))
            errors.Add("Current password is required");

        if (string.IsNullOrWhiteSpace(dto.NewPassword))
            errors.Add("New password is required");
        else if (!IsStrongPassword(dto.NewPassword))
            errors.Add("New password must be at least 8 characters and contain uppercase, lowercase, digit, and special character");

        if (string.IsNullOrWhiteSpace(dto.ConfirmPassword))
            errors.Add("Password confirmation is required");
        else if (dto.NewPassword != dto.ConfirmPassword)
            errors.Add("Passwords do not match");

        if (!string.IsNullOrEmpty(dto.CurrentPassword) && dto.CurrentPassword == dto.NewPassword)
            errors.Add("New password must be different from current password");

        return errors;
    }

    /// <summary>
    /// Validate password reset DTO
    /// </summary>
    public List<string> ValidateResetPassword(ResetPasswordDto dto)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(dto.Email))
            errors.Add("Email is required");
        else if (!IsValidEmail(dto.Email))
            errors.Add("Email is not valid");

        if (string.IsNullOrWhiteSpace(dto.ResetToken))
            errors.Add("Reset token is required");

        if (string.IsNullOrWhiteSpace(dto.NewPassword))
            errors.Add("New password is required");
        else if (!IsStrongPassword(dto.NewPassword))
            errors.Add("New password must be at least 8 characters and contain uppercase, lowercase, digit, and special character");

        if (string.IsNullOrWhiteSpace(dto.ConfirmPassword))
            errors.Add("Password confirmation is required");
        else if (dto.NewPassword != dto.ConfirmPassword)
            errors.Add("Passwords do not match");

        return errors;
    }

    /// <summary>
    /// Validate user registration DTO
    /// </summary>
    public List<string> ValidateRegisterUser(RegisterUserDto dto)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(dto.Email))
            errors.Add("Email is required");
        else if (!IsValidEmail(dto.Email))
            errors.Add("Email is not valid");

        if (string.IsNullOrWhiteSpace(dto.Password))
            errors.Add("Password is required");
        else if (!IsStrongPassword(dto.Password))
            errors.Add("Password must be at least 8 characters and contain uppercase, lowercase, digit, and special character");

        if (string.IsNullOrWhiteSpace(dto.ConfirmPassword))
            errors.Add("Password confirmation is required");
        else if (dto.Password != dto.ConfirmPassword)
            errors.Add("Passwords do not match");

        if (string.IsNullOrWhiteSpace(dto.Role))
            errors.Add("Role is required");
        else if (dto.Role != "Company" && dto.Role != "Influencer" && dto.Role != "Admin")
            errors.Add("Role must be Company, Influencer, or Admin");

        return errors;
    }

    /// <summary>
    /// Validate user login DTO
    /// </summary>
    public List<string> ValidateLoginUser(LoginUserDto dto)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(dto.Email))
            errors.Add("Email is required");
        else if (!IsValidEmail(dto.Email))
            errors.Add("Email is not valid");

        if (string.IsNullOrWhiteSpace(dto.Password))
            errors.Add("Password is required");

        return errors;
    }

    /// <summary>
    /// Validate email format
    /// </summary>
    public bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Validate password strength
    /// </summary>
    public bool IsStrongPassword(string password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 8)
            return false;

        bool hasUpper = password.Any(char.IsUpper);
        bool hasLower = password.Any(char.IsLower);
        bool hasDigit = password.Any(char.IsDigit);
        bool hasSpecial = password.Any(c => !char.IsLetterOrDigit(c));

        return hasUpper && hasLower && hasDigit && hasSpecial;
    }

    /// <summary>
    /// Validate URL format
    /// </summary>
    public bool IsValidUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return false;

        try
        {
            var uri = new Uri(url);
            return uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Validate phone number format
    /// </summary>
    public bool IsValidPhoneNumber(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            return false;

        // Simple phone number validation: 7-20 digits, spaces, hyphens, parentheses, plus sign
        var phoneRegex = new Regex(@"^[\d\s\-\(\)\+]{7,20}$");
        return phoneRegex.IsMatch(phoneNumber);
    }
}
