using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DoCinema.Application.Interfaces;
using DoCinema.Domain.Entities;

namespace DoCinema.Infrastructure.Repositories
{
    public class InMemoryReviewRepository : IReviewRepository
    {
        private readonly List<Review> _reviews = new();
        private int _nextId = 1;

        public Task<Review?> GetByIdAsync(int id)
        {
            var review = _reviews.FirstOrDefault(r => r.Id == id);
            return Task.FromResult(review);
        }

        public Task<IEnumerable<Review>> GetByMovieIdAsync(int movieId)
        {
            var reviews = _reviews.Where(r => r.MovieId == movieId);
            return Task.FromResult(reviews);
        }

        public Task<IEnumerable<Review>> GetByUserIdAsync(int userId)
        {
            var reviews = _reviews.Where(r => r.UserId == userId);
            return Task.FromResult(reviews);
        }

        public Task<Review> GetByUserAndMovieAsync(int userId, int movieId)
        {
            var review = _reviews.FirstOrDefault(r => r.UserId == userId && r.MovieId == movieId);
            return Task.FromResult(review);
        }

        public Task<Review> AddAsync(Review review)
        {
            review.GetType().GetProperty("Id")?.SetValue(review, _nextId++);
            _reviews.Add(review);
            return Task.FromResult(review);
        }

        public Task UpdateAsync(Review review)
        {
            var existingReview = _reviews.FirstOrDefault(r => r.Id == review.Id);
            if (existingReview != null)
            {
                var index = _reviews.IndexOf(existingReview);
                _reviews[index] = review;
            }
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var review = _reviews.FirstOrDefault(r => r.Id == id);
            if (review != null)
            {
                _reviews.Remove(review);
            }
            return Task.CompletedTask;
        }
    }
}
