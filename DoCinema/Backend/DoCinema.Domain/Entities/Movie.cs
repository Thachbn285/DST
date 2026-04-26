using System;
using System.Collections.Generic;
using DoCinema.Domain.ValueObjects;

namespace DoCinema.Domain.Entities
{
    public enum MovieStatus
    {
        Available,
        ComingSoon,
        Discontinued
    }

    public class Movie
    {
        public int Id { get; private set; }
        public MovieTitle Title { get; private set; }
        public string Description { get; private set; }
        public string Genre { get; private set; }
        public int ReleaseYear { get; private set; }
        public string Director { get; private set; }
        public string Cast { get; private set; }
        public int DurationMinutes { get; private set; }
        public string PosterUrl { get; private set; }
        public string TrailerUrl { get; private set; }
        public Rating Rating { get; private set; }
        public MovieStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        private readonly List<Review> _reviews = new();
        public IReadOnlyCollection<Review> Reviews => _reviews.AsReadOnly();

        private Movie() { } // For EF Core

        public Movie(string title, string description, string genre, int releaseYear,
                    string director, string cast, int durationMinutes, string posterUrl,
                    string trailerUrl)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty", nameof(title));

            if (releaseYear < 1900 || releaseYear > DateTime.Now.Year + 5)
                throw new ArgumentException("Invalid release year", nameof(releaseYear));

            if (durationMinutes <= 0)
                throw new ArgumentException("Duration must be positive", nameof(durationMinutes));

            Title = new MovieTitle(title);
            Description = description?.Trim() ?? "";
            Genre = genre?.Trim() ?? "";
            ReleaseYear = releaseYear;
            Director = director?.Trim() ?? "";
            Cast = cast?.Trim() ?? "";
            DurationMinutes = durationMinutes;
            PosterUrl = posterUrl?.Trim() ?? "";
            TrailerUrl = trailerUrl?.Trim() ?? "";
            Rating = new Rating(0);
            Status = MovieStatus.Available;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateDetails(string title, string description, string genre,
                                string director, string cast, string posterUrl, string trailerUrl)
        {
            if (!string.IsNullOrWhiteSpace(title))
                Title = new MovieTitle(title);

            Description = description?.Trim() ?? Description;
            Genre = genre?.Trim() ?? Genre;
            Director = director?.Trim() ?? Director;
            Cast = cast?.Trim() ?? Cast;
            PosterUrl = posterUrl?.Trim() ?? PosterUrl;
            TrailerUrl = trailerUrl?.Trim() ?? TrailerUrl;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateRating()
        {
            if (_reviews.Count == 0)
            {
                Rating = new Rating(0);
                return;
            }

            var averageRating = _reviews.Average(r => r.Rating.Value);
            Rating = new Rating(averageRating);
        }

        public void ChangeStatus(MovieStatus newStatus)
        {
            Status = newStatus;
            UpdatedAt = DateTime.UtcNow;
        }

        public void AddReview(Review review)
        {
            if (review == null)
                throw new ArgumentNullException(nameof(review));

            _reviews.Add(review);
            UpdateRating();
        }

        public void RemoveReview(Review review)
        {
            if (review == null)
                throw new ArgumentNullException(nameof(review));

            _reviews.Remove(review);
            UpdateRating();
        }
    }
}
