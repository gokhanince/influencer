using System.Net;
using System.Net.Mail;
using System.Text;

namespace InfluencerAdvertiserPlatform.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    private readonly string _smtpServer;
    private readonly int _smtpPort;
    private readonly string _senderEmail;
    private readonly string _senderPassword;
    private readonly string _senderName;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;

        _smtpServer = _configuration["EmailSettings:SmtpServer"] ?? "smtp.gmail.com";
        _smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"] ?? "587");
        _senderEmail = _configuration["EmailSettings:SenderEmail"] ?? "noreply@influencer-advertiser.com";
        _senderPassword = _configuration["EmailSettings:SenderPassword"] ?? "";
        _senderName = _configuration["EmailSettings:SenderName"] ?? "Influencer Advertiser Platform";
    }

    public async Task<(bool Success, string Message)> SendWelcomeEmailAsync(string email, string username)
    {
        try
        {
            var subject = "Welcome to Influencer Advertiser Platform!";
            var body = GetWelcomeEmailTemplate(username);

            await SendEmailAsync(email, subject, body);

            _logger.LogInformation($"Welcome email sent to {email}");
            return (true, "Welcome email sent successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error sending welcome email to {email}");
            return (false, "Failed to send welcome email");
        }
    }

    public async Task<(bool Success, string Message)> SendPasswordResetEmailAsync(string email, string resetToken)
    {
        try
        {
            var subject = "Password Reset Request";
            var resetLink = $"https://localhost:4200/reset-password?token={resetToken}";
            var body = GetPasswordResetEmailTemplate(resetLink);

            await SendEmailAsync(email, subject, body);

            _logger.LogInformation($"Password reset email sent to {email}");
            return (true, "Password reset email sent successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error sending password reset email to {email}");
            return (false, "Failed to send password reset email");
        }
    }

    public async Task<(bool Success, string Message)> SendCampaignApplicationNotificationAsync(string email, string campaignTitle, string influencerName)
    {
        try
        {
            var subject = $"New Application for {campaignTitle}";
            var body = GetCampaignApplicationTemplate(campaignTitle, influencerName);

            await SendEmailAsync(email, subject, body);

            _logger.LogInformation($"Campaign application notification sent to {email}");
            return (true, "Notification sent successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error sending campaign application notification to {email}");
            return (false, "Failed to send notification");
        }
    }

    public async Task<(bool Success, string Message)> SendApplicationApprovedEmailAsync(string email, string campaignTitle, decimal offeredPrice)
    {
        try
        {
            var subject = $"Application Approved for {campaignTitle}";
            var body = GetApplicationApprovedTemplate(campaignTitle, offeredPrice);

            await SendEmailAsync(email, subject, body);

            _logger.LogInformation($"Application approved email sent to {email}");
            return (true, "Approval notification sent successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error sending application approved email to {email}");
            return (false, "Failed to send approval notification");
        }
    }

    public async Task<(bool Success, string Message)> SendApplicationRejectedEmailAsync(string email, string campaignTitle)
    {
        try
        {
            var subject = $"Application Status for {campaignTitle}";
            var body = GetApplicationRejectedTemplate(campaignTitle);

            await SendEmailAsync(email, subject, body);

            _logger.LogInformation($"Application rejected email sent to {email}");
            return (true, "Status notification sent successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error sending application rejected email to {email}");
            return (false, "Failed to send status notification");
        }
    }

    public async Task<(bool Success, string Message)> SendPaymentConfirmationEmailAsync(string email, decimal amount, string transactionId)
    {
        try
        {
            var subject = "Payment Confirmation";
            var body = GetPaymentConfirmationTemplate(amount, transactionId);

            await SendEmailAsync(email, subject, body);

            _logger.LogInformation($"Payment confirmation email sent to {email}");
            return (true, "Payment confirmation sent successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error sending payment confirmation email to {email}");
            return (false, "Failed to send payment confirmation");
        }
    }

    public async Task<(bool Success, string Message)> SendContentApprovedEmailAsync(string email, string campaignTitle)
    {
        try
        {
            var subject = $"Content Approved for {campaignTitle}";
            var body = GetContentApprovedTemplate(campaignTitle);

            await SendEmailAsync(email, subject, body);

            _logger.LogInformation($"Content approved email sent to {email}");
            return (true, "Content approval notification sent successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error sending content approved email to {email}");
            return (false, "Failed to send content approval notification");
        }
    }

    public async Task<(bool Success, string Message)> SendContentRejectedEmailAsync(string email, string campaignTitle, string reason)
    {
        try
        {
            var subject = $"Content Review for {campaignTitle}";
            var body = GetContentRejectedTemplate(campaignTitle, reason);

            await SendEmailAsync(email, subject, body);

            _logger.LogInformation($"Content rejected email sent to {email}");
            return (true, "Content review notification sent successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error sending content rejected email to {email}");
            return (false, "Failed to send content review notification");
        }
    }

    public async Task<(bool Success, string Message)> SendCampaignCreatedNotificationAsync(string email, string campaignTitle)
    {
        try
        {
            var subject = $"Campaign Created: {campaignTitle}";
            var body = GetCampaignCreatedTemplate(campaignTitle);

            await SendEmailAsync(email, subject, body);

            _logger.LogInformation($"Campaign created notification sent to {email}");
            return (true, "Campaign notification sent successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error sending campaign created notification to {email}");
            return (false, "Failed to send campaign notification");
        }
    }

    private async Task SendEmailAsync(string recipientEmail, string subject, string body)
    {
        using (var client = new SmtpClient(_smtpServer, _smtpPort))
        {
            client.EnableSsl = true;
            client.Credentials = new NetworkCredential(_senderEmail, _senderPassword);

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_senderEmail, _senderName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(recipientEmail);

            await client.SendMailAsync(mailMessage);
        }
    }

    #region Email Templates

    private string GetWelcomeEmailTemplate(string username)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 20px; border-radius: 5px; text-align: center; }}
        .content {{ padding: 20px; background: #f9f9f9; border-radius: 5px; margin-top: 20px; }}
        .footer {{ text-align: center; margin-top: 20px; font-size: 12px; color: #666; }}
        .button {{ display: inline-block; padding: 10px 20px; background: #667eea; color: white; text-decoration: none; border-radius: 5px; margin-top: 10px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>Welcome to Influencer Advertiser Platform!</h1>
        </div>
        <div class='content'>
            <p>Hi {username},</p>
            <p>Thank you for joining our platform! We're excited to have you on board.</p>
            <p>Whether you're an influencer looking for amazing campaigns or a company seeking talented creators, you're in the right place.</p>
            <p>Get started by completing your profile and exploring opportunities.</p>
            <a href='https://localhost:4200/dashboard' class='button'>Go to Dashboard</a>
        </div>
        <div class='footer'>
            <p>&copy; 2026 Influencer Advertiser Platform. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
    }

    private string GetPasswordResetEmailTemplate(string resetLink)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: #ff6b6b; color: white; padding: 20px; border-radius: 5px; text-align: center; }}
        .content {{ padding: 20px; background: #f9f9f9; border-radius: 5px; margin-top: 20px; }}
        .button {{ display: inline-block; padding: 10px 20px; background: #ff6b6b; color: white; text-decoration: none; border-radius: 5px; margin-top: 10px; }}
        .footer {{ text-align: center; margin-top: 20px; font-size: 12px; color: #666; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>Password Reset Request</h1>
        </div>
        <div class='content'>
            <p>We received a request to reset your password.</p>
            <p>Click the button below to reset your password. This link will expire in 24 hours.</p>
            <a href='{resetLink}' class='button'>Reset Password</a>
            <p>If you didn't request this, please ignore this email.</p>
        </div>
        <div class='footer'>
            <p>&copy; 2026 Influencer Advertiser Platform. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
    }

    private string GetCampaignApplicationTemplate(string campaignTitle, string influencerName)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: #4ecdc4; color: white; padding: 20px; border-radius: 5px; text-align: center; }}
        .content {{ padding: 20px; background: #f9f9f9; border-radius: 5px; margin-top: 20px; }}
        .button {{ display: inline-block; padding: 10px 20px; background: #4ecdc4; color: white; text-decoration: none; border-radius: 5px; margin-top: 10px; }}
        .footer {{ text-align: center; margin-top: 20px; font-size: 12px; color: #666; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>New Application Received!</h1>
        </div>
        <div class='content'>
            <p>Great news! You have a new application for your campaign.</p>
            <p><strong>Campaign:</strong> {campaignTitle}</p>
            <p><strong>Influencer:</strong> {influencerName}</p>
            <p>Review the application and decide whether to approve or reject it.</p>
            <a href='https://localhost:4200/company/dashboard' class='button'>View Applications</a>
        </div>
        <div class='footer'>
            <p>&copy; 2026 Influencer Advertiser Platform. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
    }

    private string GetApplicationApprovedTemplate(string campaignTitle, decimal offeredPrice)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: #51cf66; color: white; padding: 20px; border-radius: 5px; text-align: center; }}
        .content {{ padding: 20px; background: #f9f9f9; border-radius: 5px; margin-top: 20px; }}
        .button {{ display: inline-block; padding: 10px 20px; background: #51cf66; color: white; text-decoration: none; border-radius: 5px; margin-top: 10px; }}
        .footer {{ text-align: center; margin-top: 20px; font-size: 12px; color: #666; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>Congratulations! Your Application Was Approved!</h1>
        </div>
        <div class='content'>
            <p>Excellent news! Your application for the campaign has been approved.</p>
            <p><strong>Campaign:</strong> {campaignTitle}</p>
            <p><strong>Offered Price:</strong> ₺{offeredPrice:N2}</p>
            <p>You can now start working on the campaign. Check your dashboard for more details.</p>
            <a href='https://localhost:4200/influencer/dashboard' class='button'>View Campaign Details</a>
        </div>
        <div class='footer'>
            <p>&copy; 2026 Influencer Advertiser Platform. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
    }

    private string GetApplicationRejectedTemplate(string campaignTitle)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: #ffa94d; color: white; padding: 20px; border-radius: 5px; text-align: center; }}
        .content {{ padding: 20px; background: #f9f9f9; border-radius: 5px; margin-top: 20px; }}
        .button {{ display: inline-block; padding: 10px 20px; background: #ffa94d; color: white; text-decoration: none; border-radius: 5px; margin-top: 10px; }}
        .footer {{ text-align: center; margin-top: 20px; font-size: 12px; color: #666; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>Application Status Update</h1>
        </div>
        <div class='content'>
            <p>Thank you for your interest in our campaign.</p>
            <p><strong>Campaign:</strong> {campaignTitle}</p>
            <p>Unfortunately, your application was not selected this time. Don't worry! There are many other great opportunities coming up.</p>
            <p>Keep exploring and applying to campaigns that match your profile.</p>
            <a href='https://localhost:4200/influencer/dashboard' class='button'>Browse More Campaigns</a>
        </div>
        <div class='footer'>
            <p>&copy; 2026 Influencer Advertiser Platform. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
    }

    private string GetPaymentConfirmationTemplate(decimal amount, string transactionId)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: #5c7cfa; color: white; padding: 20px; border-radius: 5px; text-align: center; }}
        .content {{ padding: 20px; background: #f9f9f9; border-radius: 5px; margin-top: 20px; }}
        .details {{ background: white; padding: 15px; border-left: 4px solid #5c7cfa; margin: 15px 0; }}
        .button {{ display: inline-block; padding: 10px 20px; background: #5c7cfa; color: white; text-decoration: none; border-radius: 5px; margin-top: 10px; }}
        .footer {{ text-align: center; margin-top: 20px; font-size: 12px; color: #666; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>Payment Confirmation</h1>
        </div>
        <div class='content'>
            <p>Your payment has been successfully processed.</p>
            <div class='details'>
                <p><strong>Amount:</strong> ₺{amount:N2}</p>
                <p><strong>Transaction ID:</strong> {transactionId}</p>
                <p><strong>Date:</strong> {DateTime.Now:yyyy-MM-dd HH:mm:ss}</p>
            </div>
            <p>You can view your transaction history in your account dashboard.</p>
            <a href='https://localhost:4200/dashboard' class='button'>View Dashboard</a>
        </div>
        <div class='footer'>
            <p>&copy; 2026 Influencer Advertiser Platform. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
    }

    private string GetContentApprovedTemplate(string campaignTitle)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: #51cf66; color: white; padding: 20px; border-radius: 5px; text-align: center; }}
        .content {{ padding: 20px; background: #f9f9f9; border-radius: 5px; margin-top: 20px; }}
        .button {{ display: inline-block; padding: 10px 20px; background: #51cf66; color: white; text-decoration: none; border-radius: 5px; margin-top: 10px; }}
        .footer {{ text-align: center; margin-top: 20px; font-size: 12px; color: #666; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>Content Approved!</h1>
        </div>
        <div class='content'>
            <p>Great news! Your content for the campaign has been approved.</p>
            <p><strong>Campaign:</strong> {campaignTitle}</p>
            <p>Your content will be published soon. Thank you for your excellent work!</p>
            <a href='https://localhost:4200/influencer/dashboard' class='button'>View Campaign</a>
        </div>
        <div class='footer'>
            <p>&copy; 2026 Influencer Advertiser Platform. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
    }

    private string GetContentRejectedTemplate(string campaignTitle, string reason)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: #ffa94d; color: white; padding: 20px; border-radius: 5px; text-align: center; }}
        .content {{ padding: 20px; background: #f9f9f9; border-radius: 5px; margin-top: 20px; }}
        .button {{ display: inline-block; padding: 10px 20px; background: #ffa94d; color: white; text-decoration: none; border-radius: 5px; margin-top: 10px; }}
        .footer {{ text-align: center; margin-top: 20px; font-size: 12px; color: #666; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>Content Review</h1>
        </div>
        <div class='content'>
            <p>Your content submission for the campaign needs some adjustments.</p>
            <p><strong>Campaign:</strong> {campaignTitle}</p>
            <p><strong>Reason:</strong> {reason}</p>
            <p>Please review the feedback and resubmit your content.</p>
            <a href='https://localhost:4200/influencer/dashboard' class='button'>Resubmit Content</a>
        </div>
        <div class='footer'>
            <p>&copy; 2026 Influencer Advertiser Platform. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
    }

    private string GetCampaignCreatedTemplate(string campaignTitle)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: #667eea; color: white; padding: 20px; border-radius: 5px; text-align: center; }}
        .content {{ padding: 20px; background: #f9f9f9; border-radius: 5px; margin-top: 20px; }}
        .button {{ display: inline-block; padding: 10px 20px; background: #667eea; color: white; text-decoration: none; border-radius: 5px; margin-top: 10px; }}
        .footer {{ text-align: center; margin-top: 20px; font-size: 12px; color: #666; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>Campaign Created Successfully!</h1>
        </div>
        <div class='content'>
            <p>Your new campaign has been created and is now live.</p>
            <p><strong>Campaign:</strong> {campaignTitle}</p>
            <p>Influencers can now start applying to your campaign. Monitor applications and select the best creators for your brand.</p>
            <a href='https://localhost:4200/company/dashboard' class='button'>View Campaign</a>
        </div>
        <div class='footer'>
            <p>&copy; 2026 Influencer Advertiser Platform. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
    }

    #endregion
}
