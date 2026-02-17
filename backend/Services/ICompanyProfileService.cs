using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Services;

public interface ICompanyProfileService
{
    Task<CompanyProfile?> GetProfileAsync(Guid userId);
    Task<(bool Success, string Message)> UpdateProfileAsync(Guid userId, string companyName, string sector, string city);
    Task<(bool Success, string Message)> DepositAsync(Guid userId, decimal amount);
    Task<decimal> GetBalanceAsync(Guid userId);
}
