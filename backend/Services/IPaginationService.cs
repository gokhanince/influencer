using InfluencerAdvertiserPlatform.Models.DTOs;

namespace InfluencerAdvertiserPlatform.Services;

/// <summary>
/// Service for pagination and sorting operations
/// </summary>
public interface IPaginationService
{
    /// <summary>
    /// Apply pagination to a queryable collection
    /// </summary>
    IQueryable<T> ApplyPagination<T>(IQueryable<T> query, int page, int pageSize) where T : class;

    /// <summary>
    /// Apply sorting to a queryable collection
    /// </summary>
    IQueryable<T> ApplySorting<T>(IQueryable<T> query, string? sortBy, bool ascending = true) where T : class;

    /// <summary>
    /// Create a paginated response
    /// </summary>
    Task<PaginatedResponse<T>> CreatePaginatedResponseAsync<T>(IQueryable<T> query, int page, int pageSize) where T : class;

    /// <summary>
    /// Get total count of items
    /// </summary>
    Task<int> GetTotalCountAsync<T>(IQueryable<T> query) where T : class;
}
