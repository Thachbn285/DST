using System.Collections.Generic;
using System.Threading.Tasks;
using DoCinema.Domain.Entities;

namespace DoCinema.Application.Interfaces
{
    public interface IMovieRepository
    {
        Task<Movie?> GetByIdAsync(int id);
        Task<IEnumerable<Movie>> GetAllAsync();
        Task<IEnumerable<Movie>> GetByGenreAsync(string genre);
        Task<IEnumerable<Movie>> GetByYearAsync(int year);
        Task<Movie> AddAsync(Movie movie);
        Task UpdateAsync(Movie movie);
        Task DeleteAsync(int id);
    }

    public interface IUserRepository
    {
        Task<User> GetByIdAsync(int id);
        Task<IEnumerable<User>> GetAllAsync();
        Task<User> GetByUsernameAsync(string username);
        Task<User?> GetByEmailAsync(string email);
        Task<User> AddAsync(User user);
        Task UpdateAsync(User user);
        Task DeleteAsync(int id);
    }

    public interface IWatchlistRepository
    {
        Task<Watchlist?> GetByIdAsync(int id);
        Task<IEnumerable<Watchlist>> GetByUserIdAsync(int userId);
        Task<IEnumerable<Watchlist>> GetPublicWatchlistsAsync();
        Task<Watchlist> AddAsync(Watchlist watchlist);
        Task UpdateAsync(Watchlist watchlist);
        Task DeleteAsync(int id);
    }

    public interface IReviewRepository
    {
        Task<Review?> GetByIdAsync(int id);
        Task<IEnumerable<Review>> GetByMovieIdAsync(int movieId);
        Task<IEnumerable<Review>> GetByUserIdAsync(int userId);
        Task<Review> GetByUserAndMovieAsync(int userId, int movieId);
        Task<Review> AddAsync(Review review);
        Task UpdateAsync(Review review);
        Task DeleteAsync(int id);
    }
}
