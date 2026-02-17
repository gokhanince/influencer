using System.ComponentModel.DataAnnotations;
using InfluencerAdvertiserPlatform.Models.DTOs;

namespace InfluencerAdvertiserPlatform.Services;

/// <summary>
/// Service for validating DTOs and business logic
/// </summary>
public interface IValidationService
{
    /// <summary>
    /// Validate a DTO using data annotations
    /// </summary>
    /// <typeparam name="T">Type of DTO to validate</typeparam>
    /// <param name="dto">DTO instance to validate</param>
    /// <returns>List of validation errors, empty if valid</returns>
    List<ValidationResult> ValidateDto<T>(T dto) where T : class;

    /// <summary>
    /// Validate campaign creation DTO
    /// </summary>
    List<string> ValidateCreateCampaign(CreateCampaignDto dto);

    /// <summary>
    /// Validate campaign application DTO
    /// </summary>
    List<string> ValidateCreateApplication(CreateApplicationDto dto);

    /// <summary>
    /// Validate company profile update DTO
    /// </summary>
    List<string> ValidateUpdateCompanyProfile(UpdateCompanyProfileDto dto);

    /// <summary>
    /// Validate influencer profile update DTO
    /// </summary>
    List<string> ValidateUpdateInfluencerProfile(UpdateInfluencerProfileDto dto);

    /// <summary>
    /// Validate content submission DTO
    /// </summary>
    List<string> ValidateCreateContentSubmission(CreateContentSubmissionDto dto);

    /// <summary>
    /// Validate payment DTO
    /// </summary>
    List<string> ValidateCreatePayment(CreatePaymentDto dto);

    /// <summary>
    /// Validate password change DTO
    /// </summary>
    List<string> ValidateChangePassword(ChangePasswordDto dto);

    /// <summary>
    /// Validate password reset DTO
    /// </summary>
    List<string> ValidateResetPassword(ResetPasswordDto dto);

    /// <summary>
    /// Validate user registration DTO
    /// </summary>
    List<string> ValidateRegisterUser(RegisterUserDto dto);

    /// <summary>
    /// Validate user login DTO
    /// </summary>
    List<string> ValidateLoginUser(LoginUserDto dto);

    /// <summary>
    /// Validate email format
    /// </summary>
    bool IsValidEmail(string email);

    /// <summary>
    /// Validate password strength
    /// </summary>
    bool IsStrongPassword(string password);

    /// <summary>
    /// Validate URL format
    /// </summary>
    bool IsValidUrl(string url);

    /// <summary>
    /// Validate phone number format
    /// </summary>
    bool IsValidPhoneNumber(string phoneNumber);
}
