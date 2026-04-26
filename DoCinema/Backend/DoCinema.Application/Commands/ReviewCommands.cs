namespace DoCinema.Application.Commands
{
    public class CreateReviewCommand
    {
        public int UserId { get; set; }
        public int MovieId { get; set; }
        public decimal Rating { get; set; }
        public string Comment { get; set; }
    }

    public class UpdateReviewCommand
    {
        public int Id { get; set; }
        public decimal? Rating { get; set; }
        public string Comment { get; set; }
    }

    public class DeleteReviewCommand
    {
        public int Id { get; set; }
    }
}
