using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Services;

public interface IEscrowService
{
    Task<EscrowAccount?> CreateEscrowAccountAsync(Guid campaignId, decimal lockedAmount);
    Task<EscrowAccount?> GetEscrowAccountAsync(Guid campaignId);
    Task<(bool Success, string Message)> ReleasePaymentAsync(Guid campaignId, decimal amount);
    Task<(bool Success, string Message)> ReturnRemainingFundsAsync(Guid campaignId, Guid companyId);
    Task<decimal> GetLockedAmountAsync(Guid campaignId);
    Task<decimal> GetReleasedAmountAsync(Guid campaignId);
}
