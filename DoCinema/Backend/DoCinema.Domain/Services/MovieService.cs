using System.Collections.Generic;
using System.Linq;
using DoCinema.Domain.Entities;

namespace DoCinema.Domain.Services
{
    public interface IMovieService
    {
        IEnumerable<Movie> GetRecommendedMovies(User user, IEnumerable<Movie> allMovies);
    }

    public class MovieService : IMovieService
    {
        public IEnumerable<Movie> GetRecommendedMovies(User user, IEnumerable<Movie> allMovies)
        {
            if (user == null || allMovies == null)
                return Enumerable.Empty<Movie>();

            // Get genres that user has rated highly (4+ stars)
            var highlyRatedGenres = user.Reviews
                .Where(r => r.Rating.Value >= 4)
                .Select(r => r.Movie.Genre)
                .Where(g => !string.IsNullOrEmpty(g))
                .SelectMany(g => g.Split(',', System.StringSplitOptions.RemoveEmptyEntries))
                .Select(g => g.Trim())
                .Distinct()
                .ToList();

            if (!highlyRatedGenres.Any())
                return allMovies.OrderByDescending(m => m.Rating.Value).Take(10);

            // Recommend movies from highly rated genres, ordered by rating
            return allMovies
                .Where(m => !string.IsNullOrEmpty(m.Genre) &&
                           m.Genre.Split(',', System.StringSplitOptions.RemoveEmptyEntries)
                           .Any(g => highlyRatedGenres.Contains(g.Trim())))
                .OrderByDescending(m => m.Rating.Value)
                .ThenByDescending(m => m.ReleaseYear)
                .Take(10);
        }
    }
}
