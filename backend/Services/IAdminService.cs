using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Services;

public interface IAdminService
{
    Task<IEnumerable<Campaign>> GetAllCampaignsAsync();
    Task<IEnumerable<User>> GetAllUsersAsync();
    Task<(bool Success, string Message)> BanUserAsync(Guid userId);
    Task<(bool Success, string Message)> UnbanUserAsync(Guid userId);
    Task<(bool Success, string Message)> ReleasePaymentAsync(Guid paymentId);
    Task<IEnumerable<AuditLog>> GetAuditLogsAsync(int skip = 0, int take = 100);
    Task<IEnumerable<AuditLog>> GetUserAuditLogsAsync(Guid userId);
}
