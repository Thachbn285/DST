using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DoCinema.Application.Commands;
using DoCinema.Application.DTOs;
using DoCinema.Application.Interfaces;
using DoCinema.Domain.Entities;
using DoCinema.Domain.Services;

namespace DoCinema.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController(IMovieRepository movieRepository, IMovieService movieService)
        : ControllerBase
    {
        private readonly IMovieService _movieService = movieService;

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<MovieDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies(
            [FromQuery] string? genre = null,
            [FromQuery] int? year = null)
        {
            IEnumerable<Movie> movies;

            if (!string.IsNullOrEmpty(genre))
            {
                movies = await movieRepository.GetByGenreAsync(genre);
            }
            else if (year.HasValue)
            {
                movies = await movieRepository.GetByYearAsync(year.Value);
            }
            else
            {
                movies = await movieRepository.GetAllAsync();
            }

            var movieDtos = movies.Select(MapToMovieDto);
            return Ok(movieDtos);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(MovieDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MovieDto>> GetMovie(int id)
        {
            var movie = await movieRepository.GetByIdAsync(id);
            if (movie == null)
                return NotFound();

            return Ok(MapToMovieDto(movie));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(MovieDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<MovieDto>> CreateMovie([FromBody] CreateMovieCommand command)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var movie = new Movie(
                    command.Title,
                    command.Description,
                    command.Genre,
                    command.ReleaseYear,
                    command.Director,
                    command.Cast,
                    command.DurationMinutes,
                    command.PosterUrl,
                    command.TrailerUrl);

                var createdMovie = await movieRepository.AddAsync(movie);
                return CreatedAtAction(nameof(GetMovie), new { id = createdMovie.Id }, MapToMovieDto(createdMovie));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateMovie(int id, [FromBody] UpdateMovieCommand command)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var movie = await movieRepository.GetByIdAsync(id);
            if (movie == null)
                return NotFound();

            try
            {
                movie.UpdateDetails(
                    command.Title,
                    command.Description,
                    command.Genre,
                    command.Director,
                    command.Cast,
                    command.PosterUrl,
                    command.TrailerUrl);

                await movieRepository.UpdateAsync(movie);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            var movie = await movieRepository.GetByIdAsync(id);
            if (movie == null)
                return NotFound();

            await movieRepository.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("recommendations")]
        [Authorize]
        [ProducesResponseType(typeof(IEnumerable<MovieDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<MovieDto>>> GetRecommendations()
        {
            // For now, return top rated movies. In a real implementation,
            // this would be based on user preferences and ratings
            var allMovies = await movieRepository.GetAllAsync();
            var recommendedMovies = _movieService.GetRecommendedMovies(null, allMovies);

            var movieDtos = recommendedMovies.Select(MapToMovieDto);
            return Ok(movieDtos);
        }

        private static MovieDto MapToMovieDto(Movie movie)
        {
            return new MovieDto
            {
                Id = movie.Id,
                Title = movie.Title.Value,
                Description = movie.Description,
                Genre = movie.Genre,
                ReleaseYear = movie.ReleaseYear,
                Director = movie.Director,
                Cast = movie.Cast,
                DurationMinutes = movie.DurationMinutes,
                PosterUrl = movie.PosterUrl,
                TrailerUrl = movie.TrailerUrl,
                Rating = movie.Rating.Value,
                Status = movie.Status.ToString(),
                CreatedAt = movie.CreatedAt,
                UpdatedAt = movie.UpdatedAt,
                ReviewCount = movie.Reviews.Count()
            };
        }
    }
}
