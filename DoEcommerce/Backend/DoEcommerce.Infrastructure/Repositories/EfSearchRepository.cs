using DoEcommerce.Domain.Entities;
using DoEcommerce.Domain.Interfaces;
using DoEcommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DoEcommerce.Infrastructure.Repositories;

public class EfSearchRepository : ISearchRepository
{
    private readonly DoEcommerceDbContext _context;

    public EfSearchRepository(DoEcommerceDbContext context)
    {
        _context = context;
    }

    public async Task<SearchQuery?> GetSearchQueryByIdAsync(int id)
    {
        return await _context.SearchQueries
            .Include(sq => sq.Results)
            .ThenInclude(sr => sr.Product)
            .Include(sq => sq.User)
            .FirstOrDefaultAsync(sq => sq.Id == id);
    }

    public async Task<IReadOnlyList<SearchQuery>> GetPopularSearchesAsync(int limit = 10)
    {
        var queries = await _context.SearchQueries
            .Include(sq => sq.User)
            .Where(sq => sq.HasResults)
            .GroupBy(sq => sq.Query)
            .Select(g => new
            {
                Query = g.Key,
                ResultCount = g.Max(sq => sq.ResultCount),
                SearchedAt = g.Max(sq => sq.SearchedAt),
                UserId = g.First().UserId
            })
            .OrderByDescending(g => g.SearchedAt)
            .Take(limit)
            .ToListAsync();

        return queries.Select(q =>
        {
            var sq = new SearchQuery(q.UserId, q.Query);
            // ResultCount and SearchedAt are set via reflection or we need a way to set them
            // For now, return what we have
            return sq;
        }).ToList();
    }

    public async Task<IReadOnlyList<SearchQuery>> GetRecentSearchesAsync(int userId, int limit = 10)
    {
        return await _context.SearchQueries
            .Include(sq => sq.User)
            .Where(sq => sq.UserId == userId)
            .OrderByDescending(sq => sq.SearchedAt)
            .Take(limit)
            .ToListAsync();
    }

    public async Task<SearchQuery> AddSearchQueryAsync(SearchQuery searchQuery)
    {
        await _context.SearchQueries.AddAsync(searchQuery);
        await _context.SaveChangesAsync();
        return searchQuery;
    }

    public async Task<IReadOnlyList<SearchResult>> GetSearchResultsAsync(int searchQueryId)
    {
        return await _context.SearchResults
            .Include(sr => sr.Product)
            .Include(sr => sr.SearchQuery)
            .Where(sr => sr.SearchQueryId == searchQueryId)
            .OrderBy(sr => sr.Rank)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<SearchFilter>> GetActiveFiltersAsync()
    {
        return await _context.SearchFilters
            .Include(sf => sf.FilterOptions)
            .Where(sf => sf.IsActive)
            .OrderBy(sf => sf.DisplayOrder)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<SearchFilterOption>> GetFilterOptionsAsync(int filterId)
    {
        return await _context.SearchFilterOptions
            .Include(sfo => sfo.SearchFilter)
            .Where(sfo => sfo.SearchFilterId == filterId && sfo.IsActive)
            .OrderBy(sfo => sfo.DisplayOrder)
            .ToListAsync();
    }
}
