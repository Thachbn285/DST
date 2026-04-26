using System;

namespace DoCinema.Domain.Entities
{
    public class WatchlistItem
    {
        public int Id { get; private set; }
        public int WatchlistId { get; private set; }
        public Watchlist Watchlist { get; private set; }
        public int MovieId { get; private set; }
        public Movie Movie { get; private set; }
        public string Notes { get; private set; }
        public DateTime AddedAt { get; private set; }

        private WatchlistItem() { } // For EF Core

        public WatchlistItem(Watchlist watchlist, Movie movie, string notes = "")
        {
            if (watchlist == null)
                throw new ArgumentNullException(nameof(watchlist));

            if (movie == null)
                throw new ArgumentNullException(nameof(movie));

            WatchlistId = watchlist.Id;
            Watchlist = watchlist;
            MovieId = movie.Id;
            Movie = movie;
            Notes = notes?.Trim() ?? "";
            AddedAt = DateTime.UtcNow;
        }

        public void UpdateNotes(string notes)
        {
            Notes = notes?.Trim() ?? "";
        }
    }
}
