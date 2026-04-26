using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DoCinema.Application.Interfaces;
using DoCinema.Domain.Entities;
using DoCinema.Infrastructure.Data;

namespace DoCinema.Infrastructure.Repositories
{
    public class EfWatchlistRepository(DoCinemaDbContext context) : IWatchlistRepository
    {
        public async Task<Watchlist?> GetByIdAsync(int id)
        {
            return await context.Watchlists
                .Include(w => w.Items)
                .ThenInclude(i => i.Movie)
                .Include(w => w.User)
                .FirstOrDefaultAsync(w => w.Id == id);
        }

        public async Task<IEnumerable<Watchlist>> GetByUserIdAsync(int userId)
        {
            return await context.Watchlists
                .Include(w => w.Items)
                .ThenInclude(i => i.Movie)
                .Include(w => w.User)
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Watchlist>> GetPublicWatchlistsAsync()
        {
            return await context.Watchlists
                .Include(w => w.Items)
                .ThenInclude(i => i.Movie)
                .Include(w => w.User)
                .Where(w => w.IsPublic)
                .OrderByDescending(w => w.CreatedAt)
                .ToListAsync();
        }

        public async Task<Watchlist> AddAsync(Watchlist watchlist)
        {
            context.Watchlists.Add(watchlist);
            await context.SaveChangesAsync();
            return watchlist;
        }

        public async Task UpdateAsync(Watchlist watchlist)
        {
            context.Entry(watchlist).State = EntityState.Modified;
            // UpdatedAt is handled by database default
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var watchlist = await context.Watchlists.FindAsync(id);
            if (watchlist != null)
            {
                context.Watchlists.Remove(watchlist);
                await context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await context.Watchlists.AnyAsync(w => w.Id == id);
        }

        public async Task<bool> IsMovieInWatchlistAsync(int watchlistId, int movieId)
        {
            return await context.WatchlistItems
                .AnyAsync(wi => wi.WatchlistId == watchlistId && wi.MovieId == movieId);
        }

        public async Task AddMovieToWatchlistAsync(int watchlistId, int movieId, string notes = "")
        {
            var watchlistItem = new WatchlistItem(
                await context.Watchlists.FindAsync(watchlistId),
                await context.Movies.FindAsync(movieId),
                notes);

            context.WatchlistItems.Add(watchlistItem);
            await context.SaveChangesAsync();
        }

        public async Task RemoveMovieFromWatchlistAsync(int watchlistId, int movieId)
        {
            var watchlistItem = await context.WatchlistItems
                .FirstOrDefaultAsync(wi => wi.WatchlistId == watchlistId && wi.MovieId == movieId);

            if (watchlistItem != null)
            {
                context.WatchlistItems.Remove(watchlistItem);
                await context.SaveChangesAsync();
            }
        }
    }
}
