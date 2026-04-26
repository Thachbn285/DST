using DoEcommerce.Domain.Entities;

namespace DoEcommerce.Domain.Interfaces;

public interface ISearchRepository
{
    Task<SearchQuery?> GetSearchQueryByIdAsync(int id);
    Task<IReadOnlyList<SearchQuery>> GetPopularSearchesAsync(int limit = 10);
    Task<IReadOnlyList<SearchQuery>> GetRecentSearchesAsync(int userId, int limit = 10);
    Task<SearchQuery> AddSearchQueryAsync(SearchQuery searchQuery);
    Task<IReadOnlyList<SearchResult>> GetSearchResultsAsync(int searchQueryId);
    Task<IReadOnlyList<SearchFilter>> GetActiveFiltersAsync();
    Task<IReadOnlyList<SearchFilterOption>> GetFilterOptionsAsync(int filterId);
}
