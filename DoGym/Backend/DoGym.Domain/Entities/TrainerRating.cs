namespace DoGym.Domain.Entities;

public class TrainerRating : BaseEntity
{
    public int TrainerId { get; private set; }
    public int MemberId { get; private set; }
    public int Rating { get; private set; } // 1-5 scale
    public string Review { get; private set; } = string.Empty;
    public DateTime RatingDate { get; private set; }
    public RatingType RatingType { get; private set; }
    public int? ClassId { get; private set; }
    public int? PersonalTrainingSessionId { get; private set; }
    public bool IsVerified { get; private set; }
    public string Response { get; private set; } = string.Empty; // Trainer's response
    public DateTime? ResponseDate { get; private set; }

    // Navigation properties
    public virtual Trainer Trainer { get; private set; } = null!;
    public virtual Member Member { get; private set; } = null!;

    private TrainerRating() { } // EF Core constructor

    public TrainerRating(int trainerId, int memberId, int rating, string review = "",
        RatingType ratingType = RatingType.General, int? classId = null, int? personalTrainingSessionId = null)
    {
        TrainerId = trainerId;
        MemberId = memberId;
        Rating = rating;
        Review = review;
        RatingDate = DateTime.UtcNow;
        RatingType = ratingType;
        ClassId = classId;
        PersonalTrainingSessionId = personalTrainingSessionId;
        IsVerified = false;
    }

    public void UpdateRating(int rating, string review)
    {
        if (rating < 1 || rating > 5)
            throw new ArgumentException("Rating must be between 1 and 5");

        Rating = rating;
        Review = review;
        RatingDate = DateTime.UtcNow;
        UpdateTimestamp();
    }

    public void VerifyRating()
    {
        IsVerified = true;
        UpdateTimestamp();
    }

    public void AddResponse(string response)
    {
        Response = response;
        ResponseDate = DateTime.UtcNow;
        UpdateTimestamp();
    }

    public bool IsValidRating()
    {
        return Rating >= 1 && Rating <= 5;
    }

    public string GetRatingDisplay()
    {
        return $"{Rating}/5";
    }

    public string GetRatingStars()
    {
        return new string('★', Rating) + new string('☆', 5 - Rating);
    }

    public string GetRatingTypeDisplay()
    {
        return RatingType.ToString();
    }

    public bool HasResponse()
    {
        return !string.IsNullOrEmpty(Response);
    }

    public bool IsRecent()
    {
        return RatingDate >= DateTime.UtcNow.AddDays(-30);
    }
}

public enum RatingType
{
    General,
    Class,
    PersonalTraining,
    Consultation,
    Other
}
