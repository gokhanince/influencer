namespace InfluencerAdvertiserPlatform.Models.DTOs;

/// <summary>
/// Pagination parameters for list requests
/// </summary>
public class PaginationParams
{
    private int _page = 1;
    private int _pageSize = 10;

    public int Page
    {
        get => _page;
        set => _page = value > 0 ? value : 1;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > 0 && value <= 100 ? value : 10;
    }

    public string? SortBy { get; set; }
    public bool Ascending { get; set; } = true;
}

/// <summary>
/// Generic paginated response
/// </summary>
public class PaginatedResponse<T>
{
    public List<T> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (TotalCount + PageSize - 1) / PageSize;
    public bool HasNextPage => Page < TotalPages;
    public bool HasPreviousPage => Page > 1;
}

/// <summary>
/// Campaign filter parameters
/// </summary>
public class CampaignFilterParams : PaginationParams
{
    public string? Sector { get; set; }
    public string? City { get; set; }
    public decimal? MinBudget { get; set; }
    public decimal? MaxBudget { get; set; }
    public int? ContentType { get; set; }
    public string? Status { get; set; }
    public string? SearchTerm { get; set; }
}

/// <summary>
/// Application filter parameters
/// </summary>
public class ApplicationFilterParams : PaginationParams
{
    public string? Status { get; set; }
    public Guid? CampaignId { get; set; }
    public Guid? InfluencerId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

/// <summary>
/// User filter parameters
/// </summary>
public class UserFilterParams : PaginationParams
{
    public string? Role { get; set; }
    public string? Status { get; set; }
    public string? SearchTerm { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
