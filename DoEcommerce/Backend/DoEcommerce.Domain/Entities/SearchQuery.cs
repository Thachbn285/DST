using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class SearchQuery : BaseEntity
{
    public int UserId { get; private set; }
    public string Query { get; private set; } = string.Empty;
    public string? SessionId { get; private set; }
    public DateTime SearchedAt { get; private set; }
    public int ResultCount { get; private set; }
    public string? Filters { get; private set; }
    public string? SortBy { get; private set; }
    public string? SortOrder { get; private set; }
    public int Page { get; private set; }
    public int PageSize { get; private set; }
    public string? UserAgent { get; private set; }
    public string? IpAddress { get; private set; }
    public string? Referrer { get; private set; }
    public bool HasResults { get; private set; }
    public TimeSpan ResponseTime { get; private set; }

    // Navigation properties
    public User? User { get; private set; } = null!;
    public ICollection<SearchResult> Results { get; private set; } = new List<SearchResult>();

    private SearchQuery() { } // EF Core constructor

    public SearchQuery(int userId, string query, string? sessionId = null, string? filters = null, 
        string? sortBy = null, string? sortOrder = null, int page = 1, int pageSize = 20)
    {
        if (string.IsNullOrWhiteSpace(query))
            throw new ArgumentException("Search query is required");

        UserId = userId;
        Query = query.Trim();
        SessionId = sessionId;
        SearchedAt = DateTime.UtcNow;
        Filters = filters;
        SortBy = sortBy;
        SortOrder = sortOrder;
        Page = page;
        PageSize = pageSize;
        ResultCount = 0;
        HasResults = false;
        ResponseTime = TimeSpan.Zero;
    }

    public void SetResults(int resultCount, List<SearchResult> results, TimeSpan responseTime)
    {
        ResultCount = resultCount;
        HasResults = resultCount > 0;
        ResponseTime = responseTime;
        
        Results.Clear();
        foreach (var result in results)
        {
            Results.Add(result);
        }
        
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateFilters(string filters)
    {
        Filters = filters;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateSorting(string sortBy, string sortOrder)
    {
        SortBy = sortBy;
        SortOrder = sortOrder;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdatePagination(int page, int pageSize)
    {
        Page = page;
        PageSize = pageSize;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetTrackingInfo(string userAgent, string ipAddress, string referrer)
    {
        UserAgent = userAgent;
        IpAddress = ipAddress;
        Referrer = referrer;
        UpdatedAt = DateTime.UtcNow;
    }

    public string GetSearchType()
    {
        if (string.IsNullOrEmpty(Query))
            return "Browse";

        if (Query.StartsWith("\"") && Query.EndsWith("\""))
            return "Exact Match";

        if (Query.Contains(" AND ") || Query.Contains(" OR "))
            return "Boolean";

        if (Query.Contains("*") || Query.Contains("?"))
            return "Wildcard";

        return "Simple";
    }

    public bool IsAdvancedSearch => !string.IsNullOrEmpty(Filters) || 
                                   !string.IsNullOrEmpty(SortBy) || 
                                   Page > 1 || 
                                   PageSize != 20;

    public bool IsZeroResult => ResultCount == 0;
    public bool IsHighVolume => ResultCount > 1000;
    public bool IsSlowSearch => ResponseTime.TotalSeconds > 2;
}
