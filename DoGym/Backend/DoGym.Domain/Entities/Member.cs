namespace DoGym.Domain.Entities;

public class Member : BaseEntity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;
    public DateTime DateOfBirth { get; private set; }
    public string Address { get; private set; } = string.Empty;
    public string EmergencyContactName { get; private set; } = string.Empty;
    public string EmergencyContactPhone { get; private set; } = string.Empty;
    public MembershipType MembershipType { get; private set; }
    public DateTime MembershipStartDate { get; private set; }
    public DateTime MembershipEndDate { get; private set; }
    public bool IsActive { get; private set; }
    public string MedicalConditions { get; private set; } = string.Empty;
    public string FitnessGoals { get; private set; } = string.Empty;
    public string ProfilePicture { get; private set; } = string.Empty;
    public DateTime? LastVisit { get; private set; }

    // Navigation properties
    public virtual ICollection<MemberMembership> Memberships { get; private set; } = new List<MemberMembership>();
    public virtual ICollection<ClassBooking> ClassBookings { get; private set; } = new List<ClassBooking>();
    public virtual ICollection<PersonalTrainingSession> PersonalTrainingSessions { get; private set; } = new List<PersonalTrainingSession>();
    public virtual ICollection<Payment> Payments { get; private set; } = new List<Payment>();
    public virtual ICollection<WorkoutLog> WorkoutLogs { get; private set; } = new List<WorkoutLog>();

    private Member() { } // EF Core constructor

    public Member(string firstName, string lastName, string email, string phoneNumber, 
        DateTime dateOfBirth, string address, string emergencyContactName, string emergencyContactPhone,
        MembershipType membershipType, DateTime membershipStartDate, DateTime membershipEndDate,
        string medicalConditions = "", string fitnessGoals = "")
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        DateOfBirth = dateOfBirth;
        Address = address;
        EmergencyContactName = emergencyContactName;
        EmergencyContactPhone = emergencyContactPhone;
        MembershipType = membershipType;
        MembershipStartDate = membershipStartDate;
        MembershipEndDate = membershipEndDate;
        MedicalConditions = medicalConditions;
        FitnessGoals = fitnessGoals;
        IsActive = true;
    }

    public void UpdatePersonalInfo(string firstName, string lastName, string phoneNumber, 
        string address, string emergencyContactName, string emergencyContactPhone)
    {
        FirstName = firstName;
        LastName = lastName;
        PhoneNumber = phoneNumber;
        Address = address;
        EmergencyContactName = emergencyContactName;
        EmergencyContactPhone = emergencyContactPhone;
        UpdateTimestamp();
    }

    public void UpdateMembership(MembershipType membershipType, DateTime startDate, DateTime endDate)
    {
        MembershipType = membershipType;
        MembershipStartDate = startDate;
        MembershipEndDate = endDate;
        UpdateTimestamp();
    }

    public void UpdateMedicalConditions(string medicalConditions)
    {
        MedicalConditions = medicalConditions;
        UpdateTimestamp();
    }

    public void UpdateFitnessGoals(string fitnessGoals)
    {
        FitnessGoals = fitnessGoals;
        UpdateTimestamp();
    }

    public void UpdateProfilePicture(string profilePicture)
    {
        ProfilePicture = profilePicture;
        UpdateTimestamp();
    }

    public void UpdateLastVisit()
    {
        LastVisit = DateTime.UtcNow;
        UpdateTimestamp();
    }

    public void Activate()
    {
        IsActive = true;
        UpdateTimestamp();
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdateTimestamp();
    }

    public bool IsMembershipValid()
    {
        return IsActive && MembershipEndDate >= DateTime.UtcNow;
    }

    public int GetAge()
    {
        var today = DateTime.Today;
        var age = today.Year - DateOfBirth.Year;
        if (DateOfBirth.Date > today.AddYears(-age)) age--;
        return age;
    }

    public string GetFullName()
    {
        return $"{FirstName} {LastName}";
    }
}

public enum MembershipType
{
    Basic,
    Premium,
    VIP,
    Student,
    Senior,
    Family
}
