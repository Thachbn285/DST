namespace DoCinema.Application.DTOs
{
    public class MovieDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Genre { get; set; }
        public int ReleaseYear { get; set; }
        public string Director { get; set; }
        public string Cast { get; set; }
        public int DurationMinutes { get; set; }
        public string PosterUrl { get; set; }
        public string TrailerUrl { get; set; }
        public decimal Rating { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int ReviewCount { get; set; }
    }

    public class CreateMovieDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Genre { get; set; }
        public int ReleaseYear { get; set; }
        public string Director { get; set; }
        public string Cast { get; set; }
        public int DurationMinutes { get; set; }
        public string PosterUrl { get; set; }
        public string TrailerUrl { get; set; }
    }

    public class UpdateMovieDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Genre { get; set; }
        public string Director { get; set; }
        public string Cast { get; set; }
        public string PosterUrl { get; set; }
        public string TrailerUrl { get; set; }
    }
}
