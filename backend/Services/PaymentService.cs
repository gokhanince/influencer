using Microsoft.EntityFrameworkCore;
using InfluencerAdvertiserPlatform.Data;
using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Services;

public class PaymentService : IPaymentService
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditService _auditService;

    public PaymentService(ApplicationDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    public async Task<Payment?> CreatePaymentAsync(Guid influencerId, Guid contentSubmissionId, decimal amount)
    {
        if (amount <= 0)
        {
            return null;
        }

        var payment = new Payment
        {
            Id = Guid.NewGuid(),
            InfluencerId = influencerId,
            ContentSubmissionId = contentSubmissionId,
            Amount = amount,
            Status = PaymentStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();

        var influencer = await _context.InfluencerProfiles.FindAsync(influencerId);
        await _auditService.LogActionAsync(influencer?.UserId, "PAYMENT_CREATED", "Payment", payment.Id, null, 
            $"{{\"amount\":{amount},\"status\":\"Pending\"}}");

        return payment;
    }

    public async Task<Payment?> GetPaymentAsync(Guid paymentId)
    {
        return await _context.Payments
            .FirstOrDefaultAsync(p => p.Id == paymentId);
    }

    public async Task<IEnumerable<Payment>> GetInfluencerPaymentsAsync(Guid influencerId)
    {
        return await _context.Payments
            .Where(p => p.InfluencerId == influencerId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<(bool Success, string Message)> UpdatePaymentStatusAsync(Guid paymentId, PaymentStatus status)
    {
        var payment = await _context.Payments.FindAsync(paymentId);
        if (payment == null)
        {
            return (false, "Payment not found");
        }

        var oldStatus = payment.Status;
        payment.Status = status;
        payment.UpdatedAt = DateTime.UtcNow;

        if (status == PaymentStatus.Completed)
        {
            payment.PaidAt = DateTime.UtcNow;
        }

        _context.Payments.Update(payment);
        await _context.SaveChangesAsync();

        var influencer = await _context.InfluencerProfiles.FindAsync(payment.InfluencerId);
        await _auditService.LogActionAsync(influencer?.UserId, "PAYMENT_STATUS_UPDATED", "Payment", paymentId, 
            $"{{\"status\":\"{oldStatus}\"}}", 
            $"{{\"status\":\"{status}\"}}");

        return (true, "Payment status updated successfully");
    }

    public async Task<(bool Success, string Message)> StoreIBANAsync(Guid influencerId, string iban)
    {
        if (string.IsNullOrWhiteSpace(iban))
        {
            return (false, "IBAN cannot be empty");
        }

        // In a real implementation, you would encrypt the IBAN
        // For now, we'll just store it as-is
        var influencer = await _context.InfluencerProfiles.FindAsync(influencerId);
        if (influencer == null)
        {
            return (false, "Influencer profile not found");
        }

        // Update payments with IBAN
        var payments = await _context.Payments
            .Where(p => p.InfluencerId == influencerId && p.IBAN == null)
            .ToListAsync();

        foreach (var payment in payments)
        {
            payment.IBAN = EncryptIBAN(iban);
            _context.Payments.Update(payment);
        }

        await _context.SaveChangesAsync();

        await _auditService.LogActionAsync(influencer.UserId, "IBAN_STORED", "InfluencerProfile", influencerId, null, 
            "{\"iban\":\"***encrypted***\"}");

        return (true, "IBAN stored successfully");
    }

    public async Task<string?> GetIBANAsync(Guid influencerId)
    {
        var payment = await _context.Payments
            .Where(p => p.InfluencerId == influencerId && p.IBAN != null)
            .FirstOrDefaultAsync();

        if (payment?.IBAN == null)
        {
            return null;
        }

        return DecryptIBAN(payment.IBAN);
    }

    private string EncryptIBAN(string iban)
    {
        // Simple encryption for now - in production, use proper encryption
        return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(iban));
    }

    private string DecryptIBAN(string encryptedIban)
    {
        // Simple decryption for now - in production, use proper decryption
        try
        {
            return System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(encryptedIban));
        }
        catch
        {
            return encryptedIban;
        }
    }
}
