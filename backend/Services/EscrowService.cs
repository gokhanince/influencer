using Microsoft.EntityFrameworkCore;
using InfluencerAdvertiserPlatform.Data;
using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Services;

public class EscrowService : IEscrowService
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditService _auditService;

    public EscrowService(ApplicationDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    public async Task<EscrowAccount?> CreateEscrowAccountAsync(Guid campaignId, decimal lockedAmount)
    {
        if (lockedAmount <= 0)
        {
            return null;
        }

        var escrowAccount = new EscrowAccount
        {
            Id = Guid.NewGuid(),
            CampaignId = campaignId,
            LockedAmount = lockedAmount,
            ReleasedAmount = 0,
            Status = EscrowStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        _context.EscrowAccounts.Add(escrowAccount);
        await _context.SaveChangesAsync();

        return escrowAccount;
    }

    public async Task<EscrowAccount?> GetEscrowAccountAsync(Guid campaignId)
    {
        return await _context.EscrowAccounts
            .FirstOrDefaultAsync(e => e.CampaignId == campaignId);
    }

    public async Task<(bool Success, string Message)> ReleasePaymentAsync(Guid campaignId, decimal amount)
    {
        if (amount <= 0)
        {
            return (false, "Amount must be greater than 0");
        }

        var escrowAccount = await _context.EscrowAccounts
            .FirstOrDefaultAsync(e => e.CampaignId == campaignId);

        if (escrowAccount == null)
        {
            return (false, "Escrow account not found");
        }

        if (escrowAccount.LockedAmount < amount)
        {
            return (false, "Insufficient funds in escrow");
        }

        escrowAccount.LockedAmount -= amount;
        escrowAccount.ReleasedAmount += amount;
        escrowAccount.UpdatedAt = DateTime.UtcNow;

        _context.EscrowAccounts.Update(escrowAccount);
        await _context.SaveChangesAsync();

        var campaign = await _context.Campaigns.FindAsync(campaignId);
        var company = await _context.CompanyProfiles.FindAsync(campaign?.CompanyId);
        await _auditService.LogActionAsync(company?.UserId, "PAYMENT_RELEASED", "EscrowAccount", escrowAccount.Id, 
            $"{{\"lockedAmount\":{escrowAccount.LockedAmount + amount},\"releasedAmount\":{escrowAccount.ReleasedAmount - amount}}}", 
            $"{{\"lockedAmount\":{escrowAccount.LockedAmount},\"releasedAmount\":{escrowAccount.ReleasedAmount}}}");

        return (true, "Payment released successfully");
    }

    public async Task<(bool Success, string Message)> ReturnRemainingFundsAsync(Guid campaignId, Guid companyId)
    {
        var escrowAccount = await _context.EscrowAccounts
            .FirstOrDefaultAsync(e => e.CampaignId == campaignId);

        if (escrowAccount == null)
        {
            return (false, "Escrow account not found");
        }

        if (escrowAccount.LockedAmount <= 0)
        {
            return (true, "No remaining funds to return");
        }

        var remainingAmount = escrowAccount.LockedAmount;

        // Return funds to company balance
        var companyProfile = await _context.CompanyProfiles.FindAsync(companyId);
        if (companyProfile == null)
        {
            return (false, "Company profile not found");
        }

        companyProfile.Balance += remainingAmount;
        _context.CompanyProfiles.Update(companyProfile);

        escrowAccount.LockedAmount = 0;
        escrowAccount.Status = EscrowStatus.Closed;
        escrowAccount.UpdatedAt = DateTime.UtcNow;

        _context.EscrowAccounts.Update(escrowAccount);
        await _context.SaveChangesAsync();

        await _auditService.LogActionAsync(companyProfile.UserId, "FUNDS_RETURNED", "EscrowAccount", escrowAccount.Id, 
            $"{{\"lockedAmount\":{remainingAmount}}}", 
            $"{{\"lockedAmount\":0,\"returnedToBalance\":{remainingAmount}}}");

        return (true, "Remaining funds returned successfully");
    }

    public async Task<decimal> GetLockedAmountAsync(Guid campaignId)
    {
        var escrowAccount = await _context.EscrowAccounts
            .FirstOrDefaultAsync(e => e.CampaignId == campaignId);

        return escrowAccount?.LockedAmount ?? 0;
    }

    public async Task<decimal> GetReleasedAmountAsync(Guid campaignId)
    {
        var escrowAccount = await _context.EscrowAccounts
            .FirstOrDefaultAsync(e => e.CampaignId == campaignId);

        return escrowAccount?.ReleasedAmount ?? 0;
    }
}
