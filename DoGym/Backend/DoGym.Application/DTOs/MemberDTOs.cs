namespace DoGym.Application.DTOs;

public class MemberDTO
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Address { get; set; } = string.Empty;
    public string EmergencyContactName { get; set; } = string.Empty;
    public string EmergencyContactPhone { get; set; } = string.Empty;
    public MembershipType MembershipType { get; set; }
    public DateTime MembershipStartDate { get; set; }
    public DateTime MembershipEndDate { get; set; }
    public bool IsActive { get; set; }
    public string MedicalConditions { get; set; } = string.Empty;
    public string FitnessGoals { get; set; } = string.Empty;
    public string ProfilePicture { get; set; } = string.Empty;
    public DateTime? LastVisit { get; set; }
    public int Age { get; set; }
    public string FullName { get; set; } = string.Empty;
    public bool IsMembershipValid { get; set; }
    public int DaysUntilExpiry { get; set; }
    public int TotalBookings { get; set; }
    public int TotalSessions { get; set; }
    public int TotalWorkouts { get; set; }
}

public class CreateMemberCommand
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Address { get; set; } = string.Empty;
    public string EmergencyContactName { get; set; } = string.Empty;
    public string EmergencyContactPhone { get; set; } = string.Empty;
    public MembershipType MembershipType { get; set; }
    public DateTime MembershipStartDate { get; set; }
    public DateTime MembershipEndDate { get; set; }
    public string MedicalConditions { get; set; } = string.Empty;
    public string FitnessGoals { get; set; } = string.Empty;
}

public class UpdateMemberCommand
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string EmergencyContactName { get; set; } = string.Empty;
    public string EmergencyContactPhone { get; set; } = string.Empty;
    public string MedicalConditions { get; set; } = string.Empty;
    public string FitnessGoals { get; set; } = string.Empty;
    public string ProfilePicture { get; set; } = string.Empty;
}

public class UpdateMembershipCommand
{
    public MembershipType MembershipType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}

public class ClassBookingDTO
{
    public int Id { get; set; }
    public int GymClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public DateTime ClassDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public BookingStatus Status { get; set; }
    public decimal AmountPaid { get; set; }
    public bool IsPaid { get; set; }
    public string TrainerName { get; set; } = string.Empty;
    public string Room { get; set; } = string.Empty;
    public string StatusDisplay { get; set; } = string.Empty;
}

public class PersonalTrainingSessionDTO
{
    public int Id { get; set; }
    public DateTime ScheduledDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public SessionStatus Status { get; set; }
    public decimal Price { get; set; }
    public string Location { get; set; } = string.Empty;
    public string FocusAreas { get; set; } = string.Empty;
    public string TrainerName { get; set; } = string.Empty;
    public bool IsPaid { get; set; }
    public string StatusDisplay { get; set; } = string.Empty;
}

public class WorkoutLogDTO
{
    public int Id { get; set; }
    public DateTime WorkoutDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public int DurationMinutes { get; set; }
    public WorkoutType WorkoutType { get; set; }
    public string Exercises { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public decimal CaloriesBurned { get; set; }
    public string EquipmentUsed { get; set; } = string.Empty;
    public string FocusAreas { get; set; } = string.Empty;
    public int IntensityLevel { get; set; }
    public bool IsPersonalTraining { get; set; }
    public string TrainerName { get; set; } = string.Empty;
    public string WorkoutTypeDisplay { get; set; } = string.Empty;
    public string IntensityDisplay { get; set; } = string.Empty;
}
