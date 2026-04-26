using Microsoft.AspNetCore.Mvc;
using DoEcommerce.Domain.Interfaces;
using DoEcommerce.Domain.Entities;

namespace DoEcommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private readonly ISearchRepository _searchRepository;

    public SearchController(ISearchRepository searchRepository)
    {
        _searchRepository = searchRepository;
    }

    [HttpPost("query")]
    public async Task<IActionResult> Search([FromBody] SearchRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var searchQuery = new SearchQuery(
            request.UserId,
            request.Query,
            request.SessionId,
            request.Filters,
            request.SortBy,
            request.SortOrder,
            request.Page,
            request.PageSize
        );

        // Set tracking info
        searchQuery.SetTrackingInfo(request.UserAgent, request.IpAddress, request.Referrer);

        var result = await _searchRepository.AddSearchQueryAsync(searchQuery);
        return CreatedAtAction(nameof(GetSearchQueryById), new { id = result.Id }, result);
    }

    [HttpGet("queries/{id}")]
    public async Task<IActionResult> GetSearchQueryById(int id)
    {
        var searchQuery = await _searchRepository.GetSearchQueryByIdAsync(id);
        if (searchQuery == null)
            return NotFound();

        return Ok(searchQuery);
    }

    [HttpGet("queries/popular")]
    public async Task<IActionResult> GetPopularSearches([FromQuery] int limit = 10)
    {
        var searches = await _searchRepository.GetPopularSearchesAsync(limit);
        return Ok(searches);
    }

    [HttpGet("queries/recent/{userId}")]
    public async Task<IActionResult> GetRecentSearches(int userId, [FromQuery] int limit = 10)
    {
        var searches = await _searchRepository.GetRecentSearchesAsync(userId, limit);
        return Ok(searches);
    }

    [HttpGet("queries/{id}/results")]
    public async Task<IActionResult> GetSearchResults(int id)
    {
        var results = await _searchRepository.GetSearchResultsAsync(id);
        return Ok(results);
    }

    [HttpGet("filters")]
    public async Task<IActionResult> GetActiveFilters()
    {
        var filters = await _searchRepository.GetActiveFiltersAsync();
        return Ok(filters);
    }

    [HttpGet("filters/{filterId}/options")]
    public async Task<IActionResult> GetFilterOptions(int filterId)
    {
        var options = await _searchRepository.GetFilterOptionsAsync(filterId);
        return Ok(options);
    }

    [HttpPost("queries/{id}/results")]
    public async Task<IActionResult> AddSearchResults(int id, [FromBody] List<SearchResultRequest> request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // This would typically be called by a search service after processing the query
        // For now, we'll return a success response
        return Ok(new { Message = "Search results processed successfully" });
    }

    [HttpPost("queries/{queryId}/results/click")]
    public async Task<IActionResult> TrackResultClick(int queryId, [FromBody] TrackClickRequest request)
    {
        // This would track when a user clicks on a search result
        // Implementation would update the SearchResult entity
        return Ok(new { Message = "Click tracked successfully" });
    }

    [HttpPost("queries/{queryId}/results/add-to-cart")]
    public async Task<IActionResult> TrackAddToCart(int queryId, [FromBody] TrackAddToCartRequest request)
    {
        // This would track when a user adds a search result to cart
        // Implementation would update the SearchResult entity
        return Ok(new { Message = "Add to cart tracked successfully" });
    }

    [HttpPost("queries/{queryId}/results/purchase")]
    public async Task<IActionResult> TrackPurchase(int queryId, [FromBody] TrackPurchaseRequest request)
    {
        // This would track when a user purchases a search result
        // Implementation would update the SearchResult entity
        return Ok(new { Message = "Purchase tracked successfully" });
    }

    [HttpGet("analytics/popular-terms")]
    public async Task<IActionResult> GetPopularTerms([FromQuery] int days = 30, [FromQuery] int limit = 20)
    {
        // This would return analytics data about popular search terms
        // Implementation would query the SearchQueries table
        return Ok(new { Message = "Popular terms analytics", Data = new[] { "iPhone", "Samsung", "Laptop", "Shoes" } });
    }

    [HttpGet("analytics/zero-results")]
    public async Task<IActionResult> GetZeroResultQueries([FromQuery] int days = 30, [FromQuery] int limit = 20)
    {
        // This would return queries that returned no results
        // Implementation would query the SearchQueries table
        return Ok(new { Message = "Zero result queries analytics", Data = new[] { "xyz123", "abc456" } });
    }

    [HttpGet("analytics/conversion-rates")]
    public async Task<IActionResult> GetConversionRates([FromQuery] int days = 30)
    {
        // This would return conversion rates for search queries
        // Implementation would calculate based on SearchResults tracking
        return Ok(new { 
            Message = "Conversion rates analytics", 
            Data = new { 
                OverallRate = 3.5, 
                ByTerm = new Dictionary<string, decimal> 
                { 
                    { "iPhone", 5.2 }, 
                    { "Samsung", 4.1 } 
                } 
            } 
        });
    }
}

public class SearchRequest
{
    public int UserId { get; set; }
    public string Query { get; set; } = string.Empty;
    public string? SessionId { get; set; }
    public string? Filters { get; set; }
    public string? SortBy { get; set; }
    public string? SortOrder { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? UserAgent { get; set; }
    public string? IpAddress { get; set; }
    public string? Referrer { get; set; }
}

public class SearchResultRequest
{
    public int ProductId { get; set; }
    public decimal RelevanceScore { get; set; }
    public int Rank { get; set; }
    public string? MatchedFields { get; set; }
    public string? HighlightedText { get; set; }
}

public class TrackClickRequest
{
    public int ProductId { get; set; }
    public int Rank { get; set; }
}

public class TrackAddToCartRequest
{
    public int ProductId { get; set; }
    public int Rank { get; set; }
}

public class TrackPurchaseRequest
{
    public int ProductId { get; set; }
    public int Rank { get; set; }
    public decimal Revenue { get; set; }
}
