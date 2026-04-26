using DoCinema.Domain.Entities;
using DoCinema.Domain.ValueObjects;
using DoCinema.Infrastructure.Data;

namespace DoCinema.Infrastructure.Services
{
    public class DataSeeder
    {
        private readonly DoCinemaDbContext _context;

        public DataSeeder(DoCinemaDbContext context)
        {
            _context = context;
        }

        public async Task SeedMoviesAsync()
        {
            if (_context.Movies.Any())
            {
                return; // Data already seeded
            }

            var movies = new[]
            {
                new Movie(
                    "Avengers: Endgame",
                    "After the devastating events of Avengers: Infinity War, the universe is in ruins. With the help of remaining allies, the Avengers assemble once more in order to reverse Thanos' actions and restore balance to the universe.",
                    "Action, Adventure, Sci-Fi",
                    2019,
                    "Anthony Russo, Joe Russo",
                    "Robert Downey Jr., Chris Evans, Mark Ruffalo, Chris Hemsworth, Scarlett Johansson, Jeremy Renner",
                    181,
                    "https://example.com/avengers-poster.jpg",
                    "https://example.com/avengers-trailer.mp4"
                ),
                new Movie(
                    "The Shawshank Redemption",
                    "Two imprisoned men bond over a number of years, finding solace and eventual redemption through acts of common decency.",
                    "Drama",
                    1994,
                    "Frank Darabont",
                    "Tim Robbins, Morgan Freeman, Bob Gunton",
                    142,
                    "https://example.com/shawshank-poster.jpg",
                    "https://example.com/shawshank-trailer.mp4"
                ),
                new Movie(
                    "The Godfather",
                    "The aging patriarch of an organized crime dynasty transfers control of his clandestine empire to his reluctant son.",
                    "Crime, Drama",
                    1972,
                    "Francis Ford Coppola",
                    "Marlon Brando, Al Pacino, James Caan",
                    175,
                    "https://example.com/godfather-poster.jpg",
                    "https://example.com/godfather-trailer.mp4"
                ),
                new Movie(
                    "The Dark Knight",
                    "When the menace known as the Joker wreaks havoc and chaos on the people of Gotham, Batman must accept one of the greatest psychological and physical tests of his ability to fight injustice.",
                    "Action, Crime, Drama",
                    2008,
                    "Christopher Nolan",
                    "Christian Bale, Heath Ledger, Aaron Eckhart",
                    152,
                    "https://example.com/darkknight-poster.jpg",
                    "https://example.com/darkknight-trailer.mp4"
                ),
                new Movie(
                    "Pulp Fiction",
                    "The lives of two mob hitmen, a boxer, a gangster and his wife, and a pair of diner bandits intertwine in four tales of violence and redemption.",
                    "Crime, Drama",
                    1994,
                    "Quentin Tarantino",
                    "John Travolta, Uma Thurman, Samuel L. Jackson",
                    154,
                    "https://example.com/pulpfiction-poster.jpg",
                    "https://example.com/pulpfiction-trailer.mp4"
                ),
                new Movie(
                    "Forrest Gump",
                    "The presidencies of Kennedy and Johnson, the Vietnam War, the Watergate scandal and other historical events unfold from the perspective of an Alabama man with an IQ of 75, whose only desire is to be reunited with his childhood sweetheart.",
                    "Drama, Romance",
                    1994,
                    "Robert Zemeckis",
                    "Tom Hanks, Robin Wright, Gary Sinise",
                    142,
                    "https://example.com/forrestgump-poster.jpg",
                    "https://example.com/forrestgump-trailer.mp4"
                ),
                new Movie(
                    "Inception",
                    "A thief who steals corporate secrets through the use of dream-sharing technology is given the inverse task of planting an idea into the mind of a C.E.O.",
                    "Action, Sci-Fi, Thriller",
                    2010,
                    "Christopher Nolan",
                    "Leonardo DiCaprio, Joseph Gordon-Levitt, Elliot Page",
                    148,
                    "https://example.com/inception-poster.jpg",
                    "https://example.com/inception-trailer.mp4"
                ),
                new Movie(
                    "The Matrix",
                    "A computer hacker learns from mysterious rebels about the true nature of his reality and his role in the war against its controllers.",
                    "Action, Sci-Fi",
                    1999,
                    "Lana Wachowski, Lilly Wachowski",
                    "Keanu Reeves, Laurence Fishburne, Carrie-Anne Moss",
                    136,
                    "https://example.com/matrix-poster.jpg",
                    "https://example.com/matrix-trailer.mp4"
                )
            };

            // Set some initial ratings for the movies
            var ratings = new[] { 4.8m, 4.9m, 4.7m, 4.6m, 4.5m, 4.4m, 4.3m, 4.2m };
            var totalRatings = new[] { 1250, 890, 756, 1023, 678, 834, 945, 712 };

            for (int i = 0; i < movies.Length; i++)
            {
                var movie = movies[i];
                // Use reflection to set the rating and total ratings
                var ratingField = movie.GetType().GetField("<Rating>k__BackingField", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (ratingField != null)
                {
                    ratingField.SetValue(movie, new Rating(ratings[i]));
                }

                var totalRatingsField = movie.GetType().GetField("<TotalRatings>k__BackingField", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (totalRatingsField != null)
                {
                    totalRatingsField.SetValue(movie, totalRatings[i]);
                }

                _context.Movies.Add(movie);
            }

            await _context.SaveChangesAsync();
        }
    }
}
