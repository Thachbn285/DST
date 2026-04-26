using System;
using DoCinema.Domain.ValueObjects;

namespace DoCinema.Domain.Entities
{
    public class Review
    {
        public int Id { get; private set; }
        public int UserId { get; private set; }
        public User User { get; private set; }
        public int MovieId { get; private set; }
        public Movie Movie { get; private set; }
        public Rating Rating { get; private set; }
        public string Comment { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        private Review() { } // For EF Core

        public Review(User user, Movie movie, Rating rating, string comment = "")
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            if (movie == null)
                throw new ArgumentNullException(nameof(movie));

            UserId = user.Id;
            User = user;
            MovieId = movie.Id;
            Movie = movie;
            Rating = rating ?? throw new ArgumentNullException(nameof(rating));
            Comment = comment?.Trim() ?? "";
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Update(Rating rating, string comment)
        {
            if (rating != null)
                Rating = rating;

            Comment = comment?.Trim() ?? Comment;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
