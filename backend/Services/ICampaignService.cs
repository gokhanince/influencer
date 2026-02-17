using InfluencerAdvertiserPlatform.Models;
using InfluencerAdvertiserPlatform.Models.DTOs;

namespace InfluencerAdvertiserPlatform.Services;

public interface ICampaignService
{
    Task<Campaign?> CreateCampaignAsync(Guid companyId, string title, string? targetCity, string? sector, decimal totalBudget, ContentType contentType, DateTime startDate, DateTime endDate, int minFollowers, string? cityFilter, string[]? mandatoryTags, string? captionTemplate);
    Task<Campaign?> GetCampaignAsync(Guid campaignId);
    Task<IEnumerable<Campaign>> GetCompanyCampaignsAsync(Guid companyId);
    Task<IEnumerable<Campaign>> GetActiveCampaignsAsync();
    Task<IEnumerable<Campaign>> SearchCampaignsAsync(string? sector, string? city, int? minBudget, int? maxBudget);
    Task<(bool Success, string Message)> UpdateCampaignAsync(Guid campaignId, string title, string? targetCity, string? sector, DateTime startDate, DateTime endDate);
    Task<(bool Success, string Message)> ActivateCampaignAsync(Guid campaignId);
    Task<(bool Success, string Message)> CloseCampaignAsync(Guid campaignId);
    Task<(bool Success, string Message)> DeleteCampaignAsync(Guid campaignId);
    
    /// <summary>
    /// Get filtered and paginated campaigns
    /// </summary>
    Task<PaginatedResponse<Campaign>> GetFilteredCampaignsAsync(
        string? sector, string? city, decimal? minBudget, decimal? maxBudget,
        string? sortBy, bool ascending, int page, int pageSize);
    
    /// <summary>
    /// Get company campaigns with pagination
    /// </summary>
    Task<PaginatedResponse<Campaign>> GetCompanyCampaignsPagedAsync(
        Guid companyId, string? status, string? sortBy, bool ascending, int page, int pageSize);
}

