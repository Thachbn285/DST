using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DoCinema.Application.Interfaces;
using DoCinema.Domain.Entities;
using DoCinema.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DoCinema.Infrastructure.Repositories
{
    public class EfMovieRepository(DoCinemaDbContext context) : IMovieRepository
    {
        public async Task<Movie?> GetByIdAsync(int id)
        {
            return await context.Movies
                .Include(m => m.Reviews)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<Movie>> GetAllAsync()
        {
            return await context.Movies
                .Include(m => m.Reviews)
                .OrderByDescending(m => m.Rating.Value)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetByGenreAsync(string genre)
        {
            return await context.Movies
                .Include(m => m.Reviews)
                .Where(m => m.Genre.Contains(genre, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(m => m.Rating.Value)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetByYearAsync(int year)
        {
            return await context.Movies
                .Include(m => m.Reviews)
                .Where(m => m.ReleaseYear == year)
                .OrderByDescending(m => m.Rating.Value)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> SearchAsync(string searchTerm)
        {
            return await context.Movies
                .Include(m => m.Reviews)
                .Where(m =>
                    m.Title.Value.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    m.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    m.Director.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    m.Cast.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    m.Genre.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(m => m.Rating.Value)
                .ToListAsync();
        }

        public async Task<Movie> AddAsync(Movie movie)
        {
            context.Movies.Add(movie);
            await context.SaveChangesAsync();
            return movie;
        }

        public async Task UpdateAsync(Movie movie)
        {
            context.Entry(movie).State = EntityState.Modified;
            // UpdatedAt is handled by database default
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var movie = await context.Movies.FindAsync(id);
            if (movie != null)
            {
                context.Movies.Remove(movie);
                await context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await context.Movies.AnyAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<Movie>> GetTopRatedAsync(int count = 10)
        {
            return await context.Movies
                .Include(m => m.Reviews)
                .OrderByDescending(m => m.Rating.Value)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetRecentAsync(int count = 10)
        {
            return await context.Movies
                .Include(m => m.Reviews)
                .OrderByDescending(m => m.ReleaseYear)
                .Take(count)
                .ToListAsync();
        }
    }
}
