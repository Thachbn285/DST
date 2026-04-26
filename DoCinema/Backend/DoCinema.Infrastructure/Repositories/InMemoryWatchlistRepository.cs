using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DoCinema.Application.Interfaces;
using DoCinema.Domain.Entities;

namespace DoCinema.Infrastructure.Repositories
{
    public class InMemoryWatchlistRepository : IWatchlistRepository
    {
        private readonly List<Watchlist> _watchlists = new();
        private int _nextId = 1;

        public Task<Watchlist?> GetByIdAsync(int id)
        {
            var watchlist = _watchlists.FirstOrDefault(w => w.Id == id);
            return Task.FromResult(watchlist);
        }

        public Task<IEnumerable<Watchlist>> GetByUserIdAsync(int userId)
        {
            var watchlists = _watchlists.Where(w => w.UserId == userId);
            return Task.FromResult(watchlists);
        }

        public Task<IEnumerable<Watchlist>> GetPublicWatchlistsAsync()
        {
            var watchlists = _watchlists.Where(w => w.IsPublic);
            return Task.FromResult(watchlists);
        }

        public Task<Watchlist> AddAsync(Watchlist watchlist)
        {
            watchlist.GetType().GetProperty("Id")?.SetValue(watchlist, _nextId++);
            _watchlists.Add(watchlist);
            return Task.FromResult(watchlist);
        }

        public Task UpdateAsync(Watchlist watchlist)
        {
            var existingWatchlist = _watchlists.FirstOrDefault(w => w.Id == watchlist.Id);
            if (existingWatchlist != null)
            {
                var index = _watchlists.IndexOf(existingWatchlist);
                _watchlists[index] = watchlist;
            }
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var watchlist = _watchlists.FirstOrDefault(w => w.Id == id);
            if (watchlist != null)
            {
                _watchlists.Remove(watchlist);
            }
            return Task.CompletedTask;
        }
    }
}
