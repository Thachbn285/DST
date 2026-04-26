namespace DoGym.Domain.Entities;

public class Trainer : BaseEntity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;
    public string Specialization { get; private set; } = string.Empty;
    public string Bio { get; private set; } = string.Empty;
    public string ProfilePicture { get; private set; } = string.Empty;
    public DateTime HireDate { get; private set; }
    public decimal HourlyRate { get; private set; }
    public bool IsAvailable { get; private set; }
    public string Certifications { get; private set; } = string.Empty;
    public int YearsOfExperience { get; private set; }
    public string Education { get; private set; } = string.Empty;
    public string Languages { get; private set; } = string.Empty;
    public DateTime? LastUpdated { get; private set; }

    // Navigation properties
    public virtual ICollection<GymClass> Classes { get; private set; } = new List<GymClass>();
    public virtual ICollection<PersonalTrainingSession> PersonalTrainingSessions { get; private set; } = new List<PersonalTrainingSession>();
    public virtual ICollection<TrainerAvailability> Availabilities { get; private set; } = new List<TrainerAvailability>();
    public virtual ICollection<TrainerRating> Ratings { get; private set; } = new List<TrainerRating>();

    private Trainer() { } // EF Core constructor

    public Trainer(string firstName, string lastName, string email, string phoneNumber,
        string specialization, string bio, DateTime hireDate, decimal hourlyRate,
        string certifications = "", int yearsOfExperience = 0, string education = "", string languages = "")
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        Specialization = specialization;
        Bio = bio;
        HireDate = hireDate;
        HourlyRate = hourlyRate;
        Certifications = certifications;
        YearsOfExperience = yearsOfExperience;
        Education = education;
        Languages = languages;
        IsAvailable = true;
    }

    public void UpdatePersonalInfo(string firstName, string lastName, string email, string phoneNumber)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        UpdateTimestamp();
    }

    public void UpdateProfessionalInfo(string specialization, string bio, decimal hourlyRate,
        string certifications, int yearsOfExperience, string education, string languages)
    {
        Specialization = specialization;
        Bio = bio;
        HourlyRate = hourlyRate;
        Certifications = certifications;
        YearsOfExperience = yearsOfExperience;
        Education = education;
        Languages = languages;
        UpdateTimestamp();
    }

    public void UpdateProfilePicture(string profilePicture)
    {
        ProfilePicture = profilePicture;
        UpdateTimestamp();
    }

    public void SetAvailable()
    {
        IsAvailable = true;
        UpdateTimestamp();
    }

    public void SetUnavailable()
    {
        IsAvailable = false;
        UpdateTimestamp();
    }

    public string GetFullName()
    {
        return $"{FirstName} {LastName}";
    }

    public decimal GetAverageRating()
    {
        if (!Ratings.Any()) return 0;
        return Ratings.Average(r => r.Rating);
    }

    public int GetTotalRatings()
    {
        return Ratings.Count;
    }

    public bool IsAvailableForTimeSlot(DateTime startTime, DateTime endTime)
    {
        if (!IsAvailable) return false;

        // Check against trainer's availability schedule
        var dayOfWeek = startTime.DayOfWeek;
        var availability = Availabilities.FirstOrDefault(a => a.DayOfWeek == dayOfWeek);
        
        if (availability == null) return false;

        return startTime.TimeOfDay >= availability.StartTime && 
               endTime.TimeOfDay <= availability.EndTime;
    }

    public bool HasConflict(DateTime startTime, DateTime endTime)
    {
        // Check for conflicts with existing classes
        var hasClassConflict = Classes.Any(c => 
            (startTime >= c.StartTime && startTime < c.EndTime) ||
            (endTime > c.StartTime && endTime <= c.EndTime) ||
            (startTime <= c.StartTime && endTime >= c.EndTime));

        // Check for conflicts with personal training sessions
        var hasSessionConflict = PersonalTrainingSessions.Any(s => 
            s.Status != SessionStatus.Cancelled &&
            (startTime >= s.StartTime && startTime < s.EndTime) ||
            (endTime > s.StartTime && endTime <= s.EndTime) ||
            (startTime <= s.StartTime && endTime >= s.EndTime));

        return hasClassConflict || hasSessionConflict;
    }
}
