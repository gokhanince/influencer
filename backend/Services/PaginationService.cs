using Microsoft.EntityFrameworkCore;
using InfluencerAdvertiserPlatform.Models;
using InfluencerAdvertiserPlatform.Models.DTOs;

namespace InfluencerAdvertiserPlatform.Services;

public class PaginationService : IPaginationService
{
    private readonly ILogger<PaginationService> _logger;

    public PaginationService(ILogger<PaginationService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Apply pagination to a queryable collection
    /// </summary>
    public IQueryable<T> ApplyPagination<T>(IQueryable<T> query, int page, int pageSize) where T : class
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        var skip = (page - 1) * pageSize;
        return query.Skip(skip).Take(pageSize);
    }

    /// <summary>
    /// Apply sorting to a queryable collection
    /// </summary>
    public IQueryable<T> ApplySorting<T>(IQueryable<T> query, string? sortBy, bool ascending = true) where T : class
    {
        if (string.IsNullOrEmpty(sortBy))
            return query;

        try
        {
            var parameter = System.Linq.Expressions.Expression.Parameter(typeof(T), "x");
            var property = typeof(T).GetProperty(sortBy, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public);

            if (property == null)
            {
                _logger.LogWarning($"Sort property '{sortBy}' not found on type '{typeof(T).Name}'");
                return query;
            }

            var propertyAccess = System.Linq.Expressions.Expression.MakeMemberAccess(parameter, property);
            var orderByExpression = System.Linq.Expressions.Expression.Lambda(propertyAccess, parameter);

            var methodName = ascending ? "OrderBy" : "OrderByDescending";
            var resultExpression = System.Linq.Expressions.Expression.Call(
                typeof(System.Linq.Queryable),
                methodName,
                new[] { typeof(T), property.PropertyType },
                query.Expression,
                System.Linq.Expressions.Expression.Quote(orderByExpression));

            return query.Provider.CreateQuery<T>(resultExpression);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error applying sort '{sortBy}' to type '{typeof(T).Name}'");
            return query;
        }
    }

    /// <summary>
    /// Create a paginated response
    /// </summary>
    public async Task<PaginatedResponse<T>> CreatePaginatedResponseAsync<T>(IQueryable<T> query, int page, int pageSize) where T : class
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        var totalCount = await query.CountAsync();
        var items = await ApplyPagination(query, page, pageSize).ToListAsync();

        return new PaginatedResponse<T>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    /// <summary>
    /// Get total count of items
    /// </summary>
    public async Task<int> GetTotalCountAsync<T>(IQueryable<T> query) where T : class
    {
        return await query.CountAsync();
    }
}
