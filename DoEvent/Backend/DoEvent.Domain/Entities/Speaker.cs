namespace DoEvent.Domain.Entities;

public class Speaker : BaseEntity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public string Bio { get; private set; } = string.Empty;
    public string Company { get; private set; } = string.Empty;
    public string JobTitle { get; private set; } = string.Empty;
    public string PhotoUrl { get; private set; } = string.Empty;
    public string LinkedInUrl { get; private set; } = string.Empty;
    public string Topic { get; private set; } = string.Empty;
    public DateTime? SessionStart { get; private set; }
    public DateTime? SessionEnd { get; private set; }
    public string SessionRoom { get; private set; } = string.Empty;

    public int EventId { get; private set; }
    public virtual Event Event { get; private set; } = null!;

    private Speaker() { }

    public Speaker(string firstName, string lastName, string email, int eventId,
        string topic = "", string bio = "", string company = "", string jobTitle = "",
        string photoUrl = "", string linkedInUrl = "", string phone = "",
        DateTime? sessionStart = null, DateTime? sessionEnd = null, string sessionRoom = "")
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be empty.", nameof(firstName));

        FirstName = firstName;
        LastName = lastName;
        Email = email;
        EventId = eventId;
        Topic = topic;
        Bio = bio;
        Company = company;
        JobTitle = jobTitle;
        PhotoUrl = photoUrl;
        LinkedInUrl = linkedInUrl;
        Phone = phone;
        SessionStart = sessionStart;
        SessionEnd = sessionEnd;
        SessionRoom = sessionRoom;
    }

    public void Update(string firstName, string lastName, string bio, string company,
        string jobTitle, string photoUrl, string linkedInUrl, string topic,
        DateTime? sessionStart, DateTime? sessionEnd, string sessionRoom)
    {
        FirstName = firstName;
        LastName = lastName;
        Bio = bio;
        Company = company;
        JobTitle = jobTitle;
        PhotoUrl = photoUrl;
        LinkedInUrl = linkedInUrl;
        Topic = topic;
        SessionStart = sessionStart;
        SessionEnd = sessionEnd;
        SessionRoom = sessionRoom;
        UpdateTimestamp();
    }

    public string GetFullName() => $"{FirstName} {LastName}";
}
