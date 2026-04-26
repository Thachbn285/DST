using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DoCinema.Application.Commands;
using DoCinema.Application.DTOs;
using DoCinema.Application.Interfaces;
using DoCinema.Domain.Entities;
using DoCinema.Domain.ValueObjects;

namespace DoCinema.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReviewsController(
        IReviewRepository reviewRepository,
        IMovieRepository movieRepository,
        IUserRepository userRepository)
        : ControllerBase
    {
        [HttpGet("movie/{movieId}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IEnumerable<ReviewDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ReviewDto>>> GetMovieReviews(int movieId)
        {
            var reviews = await reviewRepository.GetByMovieIdAsync(movieId);
            var reviewDtos = reviews.Select(MapToReviewDto);
            return Ok(reviewDtos);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ReviewDto>> GetReview(int id)
        {
            var review = await reviewRepository.GetByIdAsync(id);
            if (review == null)
                return NotFound();

            return Ok(MapToReviewDto(review));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ReviewDto>> CreateReview([FromBody] CreateReviewCommand command)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // In a real implementation, get user from JWT token
            var user = (await userRepository.GetAllAsync())?.FirstOrDefault();
            if (user == null)
                return BadRequest("User not found");

            var movie = await movieRepository.GetByIdAsync(command.MovieId);
            if (movie == null)
                return NotFound("Movie not found");

            // Check if user already reviewed this movie
            var existingReview = await reviewRepository.GetByUserAndMovieAsync(user.Id, command.MovieId);
            if (existingReview != null)
                return Conflict("User has already reviewed this movie");

            try
            {
                var rating = new Rating(command.Rating);
                var review = new Review(user, movie, rating, command.Comment);

                var createdReview = await reviewRepository.AddAsync(review);
                return CreatedAtAction(nameof(GetReview), new { id = createdReview.Id }, MapToReviewDto(createdReview));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateReview(int id, [FromBody] UpdateReviewCommand command)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var review = await reviewRepository.GetByIdAsync(id);
            if (review == null)
                return NotFound();

            try
            {
                Rating? newRating = null;
                if (command.Rating.HasValue)
                    newRating = new Rating(command.Rating.Value);

                review.Update(newRating, command.Comment);
                await reviewRepository.UpdateAsync(review);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var review = await reviewRepository.GetByIdAsync(id);
            if (review == null)
                return NotFound();

            await reviewRepository.DeleteAsync(id);
            return NoContent();
        }

        private static ReviewDto MapToReviewDto(Review review)
        {
            return new ReviewDto
            {
                Id = review.Id,
                UserId = review.UserId,
                Username = review.User?.Username ?? "",
                MovieId = review.MovieId,
                MovieTitle = review.Movie?.Title.Value ?? "",
                Rating = review.Rating.Value,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt,
                UpdatedAt = review.UpdatedAt
            };
        }
    }
}
