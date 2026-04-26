namespace DoGym.Application.DTOs;

public class TrainerDTO
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string ProfilePicture { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public decimal HourlyRate { get; set; }
    public bool IsAvailable { get; set; }
    public string Certifications { get; set; } = string.Empty;
    public int YearsOfExperience { get; set; }
    public string Education { get; set; } = string.Empty;
    public string Languages { get; set; } = string.Empty;
    public decimal AverageRating { get; set; }
    public int TotalRatings { get; set; }
    public string FullName { get; set; } = string.Empty;
    public int TotalClasses { get; set; }
    public int TotalSessions { get; set; }
    public decimal TotalRevenue { get; set; }
}

public class CreateTrainerCommand
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public decimal HourlyRate { get; set; }
    public string Certifications { get; set; } = string.Empty;
    public int YearsOfExperience { get; set; }
    public string Education { get; set; } = string.Empty;
    public string Languages { get; set; } = string.Empty;
}

public class UpdateTrainerCommand
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public decimal HourlyRate { get; set; }
    public string Certifications { get; set; } = string.Empty;
    public int YearsOfExperience { get; set; }
    public string Education { get; set; } = string.Empty;
    public string Languages { get; set; } = string.Empty;
    public string ProfilePicture { get; set; } = string.Empty;
}

public class GymClassDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ClassType ClassType { get; set; }
    public int MaxCapacity { get; set; }
    public int CurrentCapacity { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public bool IsRecurring { get; set; }
    public decimal Price { get; set; }
    public string Room { get; set; } = string.Empty;
    public string Equipment { get; set; } = string.Empty;
    public string Requirements { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int TrainerId { get; set; }
    public string TrainerName { get; set; } = string.Empty;
    public TimeSpan Duration { get; set; }
    public decimal Revenue { get; set; }
    public bool IsFullyBooked { get; set; }
    public int AvailableSpots { get; set; }
    public string StatusDisplay { get; set; } = string.Empty;
}

public class TrainerRatingDTO
{
    public int Id { get; set; }
    public int TrainerId { get; set; }
    public int MemberId { get; set; }
    public int Rating { get; set; }
    public string Review { get; set; } = string.Empty;
    public DateTime RatingDate { get; set; }
    public RatingType RatingType { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string RatingStars { get; set; } = string.Empty;
    public string RatingDisplay { get; set; } = string.Empty;
    public bool IsRecent { get; set; }
    public bool HasResponse { get; set; }
    public string Response { get; set; } = string.Empty;
    public DateTime? ResponseDate { get; set; }
}

public class TrainerAvailabilityDTO
{
    public int Id { get; set; }
    public int TrainerId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool IsAvailable { get; set; }
    public string Notes { get; set; } = string.Empty;
    public AvailabilityType AvailabilityType { get; set; }
    public TimeSpan Duration { get; set; }
    public string DayDisplay { get; set; }
    public string AvailabilityTypeDisplay { get; set; }
    public DateTime NextOccurrence { get; set; }
}
