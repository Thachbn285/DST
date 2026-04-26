namespace DoCinema.Application.Commands
{
    public class CreateWatchlistCommand
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsPublic { get; set; }
        public int UserId { get; set; }
    }

    public class UpdateWatchlistCommand
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool? IsPublic { get; set; }
    }

    public class DeleteWatchlistCommand
    {
        public int Id { get; set; }
    }

    public class AddMovieToWatchlistCommand
    {
        public int WatchlistId { get; set; }
        public int MovieId { get; set; }
        public string Notes { get; set; }
    }

    public class RemoveMovieFromWatchlistCommand
    {
        public int WatchlistId { get; set; }
        public int MovieId { get; set; }
    }

    public class UpdateWatchlistItemNotesCommand
    {
        public int WatchlistId { get; set; }
        public int MovieId { get; set; }
        public string Notes { get; set; }
    }
}
