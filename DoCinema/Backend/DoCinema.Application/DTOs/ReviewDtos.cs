namespace DoCinema.Application.DTOs
{
    public class ReviewDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public int MovieId { get; set; }
        public string MovieTitle { get; set; }
        public decimal Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class CreateReviewDto
    {
        public int MovieId { get; set; }
        public decimal Rating { get; set; }
        public string Comment { get; set; }
    }

    public class UpdateReviewDto
    {
        public decimal? Rating { get; set; }
        public string Comment { get; set; }
    }
}
