using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Services;

public interface IAuditService
{
    Task LogActionAsync(Guid? userId, string action, string entityType, Guid? entityId, string? oldValue = null, string? newValue = null, string? ipAddress = null);
    Task<IEnumerable<AuditLog>> GetAuditLogsAsync(int skip = 0, int take = 100);
    Task<IEnumerable<AuditLog>> GetAuditLogsByEntityAsync(string entityType, Guid entityId);
    Task<IEnumerable<AuditLog>> GetAuditLogsByUserAsync(Guid userId);
}
