namespace DoCinema.Application.Commands
{
    public class CreateMovieCommand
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

    public class UpdateMovieCommand
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Genre { get; set; }
        public string Director { get; set; }
        public string Cast { get; set; }
        public string PosterUrl { get; set; }
        public string TrailerUrl { get; set; }
    }

    public class DeleteMovieCommand
    {
        public int Id { get; set; }
    }

    public class ChangeMovieStatusCommand
    {
        public int Id { get; set; }
        public string Status { get; set; }
    }
}
