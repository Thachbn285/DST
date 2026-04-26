namespace DoHospital.Domain.Entities;

public enum BloodType { A_Positive, A_Negative, B_Positive, B_Negative, AB_Positive, AB_Negative, O_Positive, O_Negative, Unknown }
public enum Gender { Male, Female, Other }

public class Patient : BaseEntity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public DateTime DateOfBirth { get; private set; }
    public Gender Gender { get; private set; }
    public BloodType BloodType { get; private set; }
    public string Address { get; private set; } = string.Empty;
    public string Allergies { get; private set; } = string.Empty;
    public string ChronicConditions { get; private set; } = string.Empty;
    public string EmergencyContactName { get; private set; } = string.Empty;
    public string EmergencyContactPhone { get; private set; } = string.Empty;
    public string PatientNumber { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    private readonly List<Appointment> _appointments = new();
    public IReadOnlyCollection<Appointment> Appointments => _appointments.AsReadOnly();

    private readonly List<MedicalRecord> _medicalRecords = new();
    public IReadOnlyCollection<MedicalRecord> MedicalRecords => _medicalRecords.AsReadOnly();

    private readonly List<Admission> _admissions = new();
    public IReadOnlyCollection<Admission> Admissions => _admissions.AsReadOnly();

    private Patient() { }

    public Patient(string firstName, string lastName, string email, string phone,
        DateTime dateOfBirth, Gender gender, BloodType bloodType, string address,
        string emergencyContactName, string emergencyContactPhone,
        string allergies = "", string chronicConditions = "")
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be empty.", nameof(firstName));
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.", nameof(email));

        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
        DateOfBirth = dateOfBirth;
        Gender = gender;
        BloodType = bloodType;
        Address = address;
        EmergencyContactName = emergencyContactName;
        EmergencyContactPhone = emergencyContactPhone;
        Allergies = allergies;
        ChronicConditions = chronicConditions;
        PatientNumber = $"PT{DateTime.UtcNow:yyyyMMdd}{Guid.NewGuid().ToString("N")[..6].ToUpper()}";
        IsActive = true;
    }

    public void UpdatePersonalInfo(string firstName, string lastName, string phone,
        string address, string emergencyContactName, string emergencyContactPhone)
    {
        FirstName = firstName;
        LastName = lastName;
        Phone = phone;
        Address = address;
        EmergencyContactName = emergencyContactName;
        EmergencyContactPhone = emergencyContactPhone;
        UpdateTimestamp();
    }

    public void UpdateMedicalInfo(string allergies, string chronicConditions, BloodType bloodType)
    {
        Allergies = allergies;
        ChronicConditions = chronicConditions;
        BloodType = bloodType;
        UpdateTimestamp();
    }

    public int GetAge()
    {
        var today = DateTime.Today;
        var age = today.Year - DateOfBirth.Year;
        if (DateOfBirth.Date > today.AddYears(-age)) age--;
        return age;
    }

    public string GetFullName() => $"{FirstName} {LastName}";
    public void Activate() { IsActive = true; UpdateTimestamp(); }
    public void Deactivate() { IsActive = false; UpdateTimestamp(); }
}
