using System;
using System.Collections.Generic;

namespace DoCinema.Domain.Entities
{
    public enum WatchlistStatus
    {
        Active,
        Archived
    }

    public class Watchlist
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public int UserId { get; private set; }
        public User User { get; private set; }
        public WatchlistStatus Status { get; private set; }
        public bool IsPublic { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        private readonly List<WatchlistItem> _items = new();
        public IReadOnlyCollection<WatchlistItem> Items => _items.AsReadOnly();

        private Watchlist() { } // For EF Core

        public Watchlist(string name, string description, User user, bool isPublic = false)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Watchlist name cannot be empty", nameof(name));

            if (user == null)
                throw new ArgumentNullException(nameof(user));

            Name = name.Trim();
            Description = description?.Trim() ?? "";
            UserId = user.Id;
            User = user;
            Status = WatchlistStatus.Active;
            IsPublic = isPublic;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateDetails(string name, string description, bool? isPublic)
        {
            if (!string.IsNullOrWhiteSpace(name))
                Name = name.Trim();

            if (!string.IsNullOrWhiteSpace(description))
                Description = description.Trim();

            if (isPublic.HasValue)
                IsPublic = isPublic.Value;

            UpdatedAt = DateTime.UtcNow;
        }

        public void Archive()
        {
            Status = WatchlistStatus.Archived;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Activate()
        {
            Status = WatchlistStatus.Active;
            UpdatedAt = DateTime.UtcNow;
        }

        public void AddMovie(Movie movie, string notes = "")
        {
            if (movie == null)
                throw new ArgumentNullException(nameof(movie));

            // Check if movie already exists in watchlist
            if (_items.Any(i => i.MovieId == movie.Id))
                throw new InvalidOperationException("Movie already exists in watchlist");

            var item = new WatchlistItem(this, movie, notes);
            _items.Add(item);
            UpdatedAt = DateTime.UtcNow;
        }

        public void RemoveMovie(Movie movie)
        {
            if (movie == null)
                throw new ArgumentNullException(nameof(movie));

            var item = _items.FirstOrDefault(i => i.MovieId == movie.Id);
            if (item != null)
            {
                _items.Remove(item);
                UpdatedAt = DateTime.UtcNow;
            }
        }

        public void UpdateMovieNotes(Movie movie, string notes)
        {
            if (movie == null)
                throw new ArgumentNullException(nameof(movie));

            var item = _items.FirstOrDefault(i => i.MovieId == movie.Id);
            if (item != null)
            {
                item.UpdateNotes(notes);
                UpdatedAt = DateTime.UtcNow;
            }
        }
    }
}
