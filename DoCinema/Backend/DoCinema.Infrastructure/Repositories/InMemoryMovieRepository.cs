using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DoCinema.Application.Interfaces;
using DoCinema.Domain.Entities;

namespace DoCinema.Infrastructure.Repositories
{
    public class InMemoryMovieRepository : IMovieRepository
    {
        private readonly List<Movie> _movies = new();
        private int _nextId = 1;

        public InMemoryMovieRepository()
        {
            SeedData();
        }

        private void SeedData()
        {
            var movies = new[]
            {
                new Movie("Avengers: Endgame", "After the devastating events of Avengers: Infinity War, the universe is in ruins. With the help of remaining allies, the Avengers assemble once more in order to reverse Thanos' actions and restore balance to the universe.", "Action, Adventure, Sci-Fi", 2019, "Anthony Russo, Joe Russo", "Robert Downey Jr., Chris Evans, Mark Ruffalo, Chris Hemsworth, Scarlett Johansson, Jeremy Renner, Don Cheadle, Paul Rudd, Brie Larson, Karen Gillan, Danai Gurira, Benedict Wong, Jon Favreau, Bradley Cooper, Gwyneth Paltrow, Josh Brolin", 181, "https://example.com/avengers-poster.jpg", "https://example.com/avengers-trailer.mp4"),
                new Movie("The Shawshank Redemption", "Two imprisoned men bond over a number of years, finding solace and eventual redemption through acts of common decency.", "Drama", 1994, "Frank Darabont", "Tim Robbins, Morgan Freeman, Bob Gunton, William Sadler, Clancy Brown, Gil Bellows, Mark Rolston, James Whitmore, Jeffrey DeMunn, Larry Brandenburg", 142, "https://example.com/shawshank-poster.jpg", "https://example.com/shawshank-trailer.mp4"),
                new Movie("The Godfather", "The aging patriarch of an organized crime dynasty transfers control of his clandestine empire to his reluctant son.", "Crime, Drama", 1972, "Francis Ford Coppola", "Marlon Brando, Al Pacino, James Caan, Richard S. Castellano, Robert Duvall, Sterling Hayden, John Marley, Richard Conte", 175, "https://example.com/godfather-poster.jpg", "https://example.com/godfather-trailer.mp4"),
                new Movie("The Dark Knight", "When the menace known as the Joker wreaks havoc and chaos on the people of Gotham, Batman must accept one of the greatest psychological and physical tests of his ability to fight injustice.", "Action, Crime, Drama", 2008, "Christopher Nolan", "Christian Bale, Heath Ledger, Aaron Eckhart, Michael Caine, Maggie Gyllenhaal, Gary Oldman, Morgan Freeman, Monique Gabriela Curnen, Ron Dean, Cillian Murphy", 152, "https://example.com/dark-knight-poster.jpg", "https://example.com/dark-knight-trailer.mp4"),
                new Movie("Pulp Fiction", "The lives of two mob hitmen, a boxer, a gangster and his wife, and a pair of diner bandits intertwine in four tales of violence and redemption.", "Crime, Drama", 1994, "Quentin Tarantino", "John Travolta, Uma Thurman, Samuel L. Jackson, Bruce Willis, Ving Rhames, Harvey Keitel, Quentin Tarantino, Julia Sweeney", 154, "https://example.com/pulp-fiction-poster.jpg", "https://example.com/pulp-fiction-trailer.mp4"),
                new Movie("Forrest Gump", "The presidencies of Kennedy and Johnson, the Vietnam War, the Watergate scandal and other historical events unfold from the perspective of an Alabama man with an IQ of 75, whose only desire is to be reunited with his childhood sweetheart.", "Drama, Romance", 1994, "Robert Zemeckis", "Tom Hanks, Robin Wright, Gary Sinise, Sally Field, Michael Conner Humphreys, Hanna Hall, Sam Anderson, Margo Moorer, Ione M. Telech, Christine Seabrook", 142, "https://example.com/forrest-gump-poster.jpg", "https://example.com/forrest-gump-trailer.mp4"),
                new Movie("Inception", "A thief who steals corporate secrets through the use of dream-sharing technology is given the inverse task of planting an idea into the mind of a C.E.O.", "Action, Sci-Fi, Thriller", 2010, "Christopher Nolan", "Leonardo DiCaprio, Ken Watanabe, Joseph Gordon-Levitt, Marion Cotillard, Elliot Page, Tom Hardy, Cillian Murphy, Tom Berenger, Michael Caine", 148, "https://example.com/inception-poster.jpg", "https://example.com/inception-trailer.mp4"),
                new Movie("The Matrix", "A computer hacker learns from mysterious rebels about the true nature of his reality and his role in the war against its controllers.", "Action, Sci-Fi", 1999, "Lana Wachowski, Lilly Wachowski", "Keanu Reeves, Laurence Fishburne, Carrie-Anne Moss, Hugo Weaving, Gloria Foster, Joe Pantoliano, Marcus Chong, Julian Arahanga, Matt Doran", 136, "https://example.com/matrix-poster.jpg", "https://example.com/matrix-trailer.mp4")
            };

            foreach (var movie in movies)
            {
                movie.GetType().GetProperty("Id")?.SetValue(movie, _nextId++);
                _movies.Add(movie);
            }
        }

        public Task<Movie?> GetByIdAsync(int id)
        {
            var movie = _movies.FirstOrDefault(m => m.Id == id);
            return Task.FromResult(movie);
        }

        public Task<IEnumerable<Movie>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Movie>>(_movies);
        }

        public Task<IEnumerable<Movie>> GetByGenreAsync(string genre)
        {
            var movies = _movies.Where(m =>
                m.Genre.Contains(genre, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(movies);
        }

        public Task<IEnumerable<Movie>> GetByYearAsync(int year)
        {
            var movies = _movies.Where(m => m.ReleaseYear == year);
            return Task.FromResult(movies);
        }

        public Task<Movie> AddAsync(Movie movie)
        {
            movie.GetType().GetProperty("Id")?.SetValue(movie, _nextId++);
            _movies.Add(movie);
            return Task.FromResult(movie);
        }

        public Task UpdateAsync(Movie movie)
        {
            var existingMovie = _movies.FirstOrDefault(m => m.Id == movie.Id);
            if (existingMovie != null)
            {
                var index = _movies.IndexOf(existingMovie);
                _movies[index] = movie;
            }
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var movie = _movies.FirstOrDefault(m => m.Id == id);
            if (movie != null)
            {
                _movies.Remove(movie);
            }
            return Task.CompletedTask;
        }
    }
}
