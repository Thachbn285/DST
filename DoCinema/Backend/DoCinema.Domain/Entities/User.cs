using System;
using System.Collections.Generic;

namespace DoCinema.Domain.Entities
{
    public enum UserRole
    {
        User,
        Admin
    }

    public class User
    {
        public int Id { get; private set; }
        public string Username { get; private set; }
        public string Email { get; private set; }
        public UserRole Role { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        private readonly List<Watchlist> _watchlists = new();
        public IReadOnlyCollection<Watchlist> Watchlists => _watchlists.AsReadOnly();

        private readonly List<Review> _reviews = new();
        public IReadOnlyCollection<Review> Reviews => _reviews.AsReadOnly();

        private User() { } // For EF Core

        public User(string username, string email, UserRole role = UserRole.User)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty", nameof(username));

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be empty", nameof(email));

            Username = username.Trim();
            Email = email.Trim().ToLowerInvariant();
            Role = role;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateProfile(string username, string email)
        {
            if (!string.IsNullOrWhiteSpace(username))
                Username = username.Trim();

            if (!string.IsNullOrWhiteSpace(email))
                Email = email.Trim().ToLowerInvariant();

            UpdatedAt = DateTime.UtcNow;
        }

        public void ChangeRole(UserRole newRole)
        {
            if (Role == UserRole.Admin && newRole != UserRole.Admin)
                throw new InvalidOperationException("Cannot change admin role");

            Role = newRole;
            UpdatedAt = DateTime.UtcNow;
        }

        public void AddWatchlist(Watchlist watchlist)
        {
            if (watchlist == null)
                throw new ArgumentNullException(nameof(watchlist));

            _watchlists.Add(watchlist);
        }

        public void RemoveWatchlist(Watchlist watchlist)
        {
            if (watchlist == null)
                throw new ArgumentNullException(nameof(watchlist));

            _watchlists.Remove(watchlist);
        }

        public void AddReview(Review review)
        {
            if (review == null)
                throw new ArgumentNullException(nameof(review));

            _reviews.Add(review);
        }

        public void RemoveReview(Review review)
        {
            if (review == null)
                throw new ArgumentNullException(nameof(review));

            _reviews.Remove(review);
        }
    }
}
