using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DoCinema.Application.Interfaces;
using DoCinema.Domain.Entities;
using DoCinema.Infrastructure.Data;

namespace DoCinema.Infrastructure.Repositories
{
    public class EfReviewRepository(DoCinemaDbContext context) : IReviewRepository
    {
        public async Task<Review?> GetByIdAsync(int id)
        {
            return await context.Reviews
                .Include(r => r.User)
                .Include(r => r.Movie)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<Review>> GetByMovieIdAsync(int movieId)
        {
            return await context.Reviews
                .Include(r => r.User)
                .Include(r => r.Movie)
                .Where(r => r.MovieId == movieId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Review>> GetByUserIdAsync(int userId)
        {
            return await context.Reviews
                .Include(r => r.User)
                .Include(r => r.Movie)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<Review?> GetByUserAndMovieAsync(int userId, int movieId)
        {
            return await context.Reviews
                .Include(r => r.User)
                .Include(r => r.Movie)
                .FirstOrDefaultAsync(r => r.UserId == userId && r.MovieId == movieId);
        }

        public async Task<Review> AddAsync(Review review)
        {
            context.Reviews.Add(review);
            await context.SaveChangesAsync();
            return review;
        }

        public async Task UpdateAsync(Review review)
        {
            context.Entry(review).State = EntityState.Modified;
            // UpdatedAt is handled by database default
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var review = await context.Reviews.FindAsync(id);
            if (review != null)
            {
                context.Reviews.Remove(review);
                await context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await context.Reviews.AnyAsync(r => r.Id == id);
        }

        public async Task<double> GetAverageRatingForMovieAsync(int movieId)
        {
            var reviews = await context.Reviews
                .Where(r => r.MovieId == movieId)
                .ToListAsync();

            return reviews.Any() ? reviews.Average(r => (double)r.Rating.Value) : 0.0;
        }

        public async Task<int> GetReviewCountForMovieAsync(int movieId)
        {
            return await context.Reviews.CountAsync(r => r.MovieId == movieId);
        }
    }
}
