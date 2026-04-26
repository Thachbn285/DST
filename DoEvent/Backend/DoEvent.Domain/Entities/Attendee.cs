namespace DoEvent.Domain.Entities;

public class Attendee : BaseEntity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public string Company { get; private set; } = string.Empty;
    public string JobTitle { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    private readonly List<Registration> _registrations = new();
    public IReadOnlyCollection<Registration> Registrations => _registrations.AsReadOnly();

    private Attendee() { }

    public Attendee(string firstName, string lastName, string email,
        string phone = "", string company = "", string jobTitle = "")
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be empty.", nameof(firstName));
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.", nameof(email));

        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
        Company = company;
        JobTitle = jobTitle;
        IsActive = true;
    }

    public void Update(string firstName, string lastName, string phone, string company, string jobTitle)
    {
        FirstName = firstName;
        LastName = lastName;
        Phone = phone;
        Company = company;
        JobTitle = jobTitle;
        UpdateTimestamp();
    }

    public string GetFullName() => $"{FirstName} {LastName}";
    public void Activate() { IsActive = true; UpdateTimestamp(); }
    public void Deactivate() { IsActive = false; UpdateTimestamp(); }
}
