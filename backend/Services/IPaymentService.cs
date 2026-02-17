using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Services;

public interface IPaymentService
{
    Task<Payment?> CreatePaymentAsync(Guid influencerId, Guid contentSubmissionId, decimal amount);
    Task<Payment?> GetPaymentAsync(Guid paymentId);
    Task<IEnumerable<Payment>> GetInfluencerPaymentsAsync(Guid influencerId);
    Task<(bool Success, string Message)> UpdatePaymentStatusAsync(Guid paymentId, PaymentStatus status);
    Task<(bool Success, string Message)> StoreIBANAsync(Guid influencerId, string iban);
    Task<string?> GetIBANAsync(Guid influencerId);
}
