namespace InfluencerAdvertiserPlatform.Services;

public interface IEmailService
{
    Task<(bool Success, string Message)> SendWelcomeEmailAsync(string email, string username);
    Task<(bool Success, string Message)> SendPasswordResetEmailAsync(string email, string resetToken);
    Task<(bool Success, string Message)> SendCampaignApplicationNotificationAsync(string email, string campaignTitle, string influencerName);
    Task<(bool Success, string Message)> SendApplicationApprovedEmailAsync(string email, string campaignTitle, decimal offeredPrice);
    Task<(bool Success, string Message)> SendApplicationRejectedEmailAsync(string email, string campaignTitle);
    Task<(bool Success, string Message)> SendPaymentConfirmationEmailAsync(string email, decimal amount, string transactionId);
    Task<(bool Success, string Message)> SendContentApprovedEmailAsync(string email, string campaignTitle);
    Task<(bool Success, string Message)> SendContentRejectedEmailAsync(string email, string campaignTitle, string reason);
    Task<(bool Success, string Message)> SendCampaignCreatedNotificationAsync(string email, string campaignTitle);
}
