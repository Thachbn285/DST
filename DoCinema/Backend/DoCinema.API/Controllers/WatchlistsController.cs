using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DoCinema.Application.Commands;
using DoCinema.Application.DTOs;
using DoCinema.Application.Interfaces;
using DoCinema.Domain.Entities;

namespace DoCinema.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WatchlistsController : ControllerBase
    {
        private readonly IWatchlistRepository _watchlistRepository;
        private readonly IMovieRepository _movieRepository;
        private readonly IUserRepository _userRepository;

        public WatchlistsController(
            IWatchlistRepository watchlistRepository,
            IMovieRepository movieRepository,
            IUserRepository userRepository)
        {
            _watchlistRepository = watchlistRepository;
            _movieRepository = movieRepository;
            _userRepository = userRepository;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<WatchlistDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<WatchlistDto>>> GetUserWatchlists()
        {
            // In a real implementation, get user ID from JWT token
            // For now, return all watchlists
            var watchlists = await _watchlistRepository.GetPublicWatchlistsAsync();
            var watchlistDtos = watchlists.Select(MapToWatchlistDto);
            return Ok(watchlistDtos);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(WatchlistDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WatchlistDto>> GetWatchlist(int id)
        {
            var watchlist = await _watchlistRepository.GetByIdAsync(id);
            if (watchlist == null)
                return NotFound();

            return Ok(MapToWatchlistDto(watchlist));
        }

        [HttpPost]
        [ProducesResponseType(typeof(WatchlistDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<WatchlistDto>> CreateWatchlist([FromBody] CreateWatchlistCommand command)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // In a real implementation, get user from JWT token
            var user = (await _userRepository.GetAllAsync())?.FirstOrDefault();
            if (user == null)
                return BadRequest("User not found");

            try
            {
                var watchlist = new Watchlist(command.Name, command.Description, user, command.IsPublic);
                var createdWatchlist = await _watchlistRepository.AddAsync(watchlist);
                return CreatedAtAction(nameof(GetWatchlist), new { id = createdWatchlist.Id }, MapToWatchlistDto(createdWatchlist));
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
        public async Task<IActionResult> UpdateWatchlist(int id, [FromBody] UpdateWatchlistCommand command)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var watchlist = await _watchlistRepository.GetByIdAsync(id);
            if (watchlist == null)
                return NotFound();

            try
            {
                watchlist.UpdateDetails(command.Name, command.Description, command.IsPublic);
                await _watchlistRepository.UpdateAsync(watchlist);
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
        public async Task<IActionResult> DeleteWatchlist(int id)
        {
            var watchlist = await _watchlistRepository.GetByIdAsync(id);
            if (watchlist == null)
                return NotFound();

            await _watchlistRepository.DeleteAsync(id);
            return NoContent();
        }

        [HttpPost("{id}/movies")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddMovieToWatchlist(int id, [FromBody] AddMovieToWatchlistCommand command)
        {
            var watchlist = await _watchlistRepository.GetByIdAsync(id);
            if (watchlist == null)
                return NotFound("Watchlist not found");

            var movie = await _movieRepository.GetByIdAsync(command.MovieId);
            if (movie == null)
                return NotFound("Movie not found");

            try
            {
                watchlist.AddMovie(movie, command.Notes);
                await _watchlistRepository.UpdateAsync(watchlist);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}/movies/{movieId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoveMovieFromWatchlist(int id, int movieId)
        {
            var watchlist = await _watchlistRepository.GetByIdAsync(id);
            if (watchlist == null)
                return NotFound("Watchlist not found");

            var movie = await _movieRepository.GetByIdAsync(movieId);
            if (movie == null)
                return NotFound("Movie not found");

            watchlist.RemoveMovie(movie);
            await _watchlistRepository.UpdateAsync(watchlist);
            return NoContent();
        }

        private static WatchlistDto MapToWatchlistDto(Watchlist watchlist)
        {
            return new WatchlistDto
            {
                Id = watchlist.Id,
                Name = watchlist.Name,
                Description = watchlist.Description,
                UserId = watchlist.UserId,
                Username = watchlist.User?.Username ?? "",
                Status = watchlist.Status.ToString(),
                IsPublic = watchlist.IsPublic,
                CreatedAt = watchlist.CreatedAt,
                UpdatedAt = watchlist.UpdatedAt,
                MovieCount = watchlist.Items.Count(),
                Items = watchlist.Items.Select(MapToWatchlistItemDto).ToList()
            };
        }

        private static WatchlistItemDto MapToWatchlistItemDto(WatchlistItem item)
        {
            return new WatchlistItemDto
            {
                Id = item.Id,
                MovieId = item.MovieId,
                MovieTitle = item.Movie?.Title.Value ?? "",
                PosterUrl = item.Movie?.PosterUrl ?? "",
                MovieRating = item.Movie?.Rating.Value ?? 0,
                Notes = item.Notes,
                AddedAt = item.AddedAt
            };
        }
    }
}
