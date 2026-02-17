using Microsoft.EntityFrameworkCore;
using InfluencerAdvertiserPlatform.Data;
using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Services;

public class CompanyProfileService : ICompanyProfileService
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditService _auditService;

    public CompanyProfileService(ApplicationDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    public async Task<CompanyProfile?> GetProfileAsync(Guid userId)
    {
        return await _context.CompanyProfiles
            .FirstOrDefaultAsync(p => p.UserId == userId);
    }

    public async Task<(bool Success, string Message)> UpdateProfileAsync(Guid userId, string companyName, string sector, string city)
    {
        var profile = await _context.CompanyProfiles
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (profile == null)
        {
            return (false, "Company profile not found");
        }

        var oldValue = $"{{\"companyName\":\"{profile.CompanyName}\",\"sector\":\"{profile.Sector}\",\"city\":\"{profile.City}\"}}";

        profile.CompanyName = companyName;
        profile.Sector = sector;
        profile.City = city;
        profile.UpdatedAt = DateTime.UtcNow;

        _context.CompanyProfiles.Update(profile);
        await _context.SaveChangesAsync();

        var newValue = $"{{\"companyName\":\"{companyName}\",\"sector\":\"{sector}\",\"city\":\"{city}\"}}";
        await _auditService.LogActionAsync(userId, "COMPANY_PROFILE_UPDATED", "CompanyProfile", profile.Id, oldValue, newValue);

        return (true, "Profile updated successfully");
    }

    public async Task<(bool Success, string Message)> DepositAsync(Guid userId, decimal amount)
    {
        if (amount <= 0)
        {
            return (false, "Deposit amount must be greater than 0");
        }

        var profile = await _context.CompanyProfiles
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (profile == null)
        {
            return (false, "Company profile not found");
        }

        var oldBalance = profile.Balance;
        profile.Balance += amount;
        profile.UpdatedAt = DateTime.UtcNow;

        _context.CompanyProfiles.Update(profile);
        await _context.SaveChangesAsync();

        await _auditService.LogActionAsync(userId, "DEPOSIT", "CompanyProfile", profile.Id, 
            $"{{\"balance\":{oldBalance}}}", 
            $"{{\"balance\":{profile.Balance},\"depositAmount\":{amount}}}");

        return (true, "Deposit successful");
    }

    public async Task<decimal> GetBalanceAsync(Guid userId)
    {
        var profile = await _context.CompanyProfiles
            .FirstOrDefaultAsync(p => p.UserId == userId);

        return profile?.Balance ?? 0;
    }
}
