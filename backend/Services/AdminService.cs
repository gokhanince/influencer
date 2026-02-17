using Microsoft.EntityFrameworkCore;
using InfluencerAdvertiserPlatform.Data;
using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Services;

public class AdminService : IAdminService
{
    private readonly ApplicationDbContext _context;
    private readonly IPaymentService _paymentService;
    private readonly IAuditService _auditService;

    public AdminService(ApplicationDbContext context, IPaymentService paymentService, IAuditService auditService)
    {
        _context = context;
        _paymentService = paymentService;
        _auditService = auditService;
    }

    public async Task<IEnumerable<Campaign>> GetAllCampaignsAsync()
    {
        return await _context.Campaigns
            .Include(c => c.Company)
            .Include(c => c.Rule)
            .Include(c => c.EscrowAccount)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await _context.Users
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();
    }

    public async Task<(bool Success, string Message)> BanUserAsync(Guid userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            return (false, "User not found");
        }

        if (user.Status == UserStatus.Banned)
        {
            return (false, "User is already banned");
        }

        user.Status = UserStatus.Banned;
        user.UpdatedAt = DateTime.UtcNow;

        _context.Users.Update(user);
        await _context.SaveChangesAsync();

        await _auditService.LogActionAsync(null, "USER_BANNED", "User", userId,
            $"{{\"status\":\"{UserStatus.Active}\"}}", $"{{\"status\":\"{UserStatus.Banned}\"}}");

        return (true, "User banned successfully");
    }

    public async Task<(bool Success, string Message)> UnbanUserAsync(Guid userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            return (false, "User not found");
        }

        if (user.Status != UserStatus.Banned)
        {
            return (false, "User is not banned");
        }

        user.Status = UserStatus.Active;
        user.UpdatedAt = DateTime.UtcNow;

        _context.Users.Update(user);
        await _context.SaveChangesAsync();

        await _auditService.LogActionAsync(null, "USER_UNBANNED", "User", userId,
            $"{{\"status\":\"{UserStatus.Banned}\"}}", $"{{\"status\":\"{UserStatus.Active}\"}}");

        return (true, "User unbanned successfully");
    }

    public async Task<(bool Success, string Message)> ReleasePaymentAsync(Guid paymentId)
    {
        var payment = await _context.Payments.FindAsync(paymentId);
        if (payment == null)
        {
            return (false, "Payment not found");
        }

        if (payment.Status != PaymentStatus.Pending && payment.Status != PaymentStatus.Failed)
        {
            return (false, "Can only release pending or failed payments");
        }

        var (success, message) = await _paymentService.UpdatePaymentStatusAsync(paymentId, PaymentStatus.Completed);

        if (!success)
        {
            return (false, message);
        }

        await _auditService.LogActionAsync(null, "PAYMENT_MANUALLY_RELEASED", "Payment", paymentId,
            $"{{\"status\":\"{payment.Status}\"}}", "{\"status\":\"Completed\"}");

        return (true, "Payment released successfully");
    }

    public async Task<IEnumerable<AuditLog>> GetAuditLogsAsync(int skip = 0, int take = 100)
    {
        return await _context.AuditLogs
            .OrderByDescending(a => a.Timestamp)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    public async Task<IEnumerable<AuditLog>> GetUserAuditLogsAsync(Guid userId)
    {
        return await _context.AuditLogs
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.Timestamp)
            .ToListAsync();
    }
}
