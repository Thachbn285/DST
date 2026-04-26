namespace DoCinema.Application.DTOs
{
    public class WatchlistDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Status { get; set; }
        public bool IsPublic { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int MovieCount { get; set; }
        public List<WatchlistItemDto> Items { get; set; } = new();
    }

    public class WatchlistItemDto
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public string MovieTitle { get; set; }
        public string PosterUrl { get; set; }
        public decimal MovieRating { get; set; }
        public string Notes { get; set; }
        public DateTime AddedAt { get; set; }
    }

    public class CreateWatchlistDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsPublic { get; set; }
    }

    public class UpdateWatchlistDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool? IsPublic { get; set; }
    }

    public class AddMovieToWatchlistDto
    {
        public int MovieId { get; set; }
        public string Notes { get; set; }
    }
}
