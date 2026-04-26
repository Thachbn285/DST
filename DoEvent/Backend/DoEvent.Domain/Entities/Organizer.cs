namespace DoEvent.Domain.Entities;

public class Organizer : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public string Company { get; private set; } = string.Empty;
    public string Bio { get; private set; } = string.Empty;
    public string LogoUrl { get; private set; } = string.Empty;
    public string Website { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    private readonly List<Event> _events = new();
    public IReadOnlyCollection<Event> Events => _events.AsReadOnly();

    private Organizer() { }

    public Organizer(string name, string email, string phone, string company = "",
        string bio = "", string logoUrl = "", string website = "")
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Organizer name cannot be empty.", nameof(name));
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.", nameof(email));

        Name = name;
        Email = email;
        Phone = phone;
        Company = company;
        Bio = bio;
        LogoUrl = logoUrl;
        Website = website;
        IsActive = true;
    }

    public void Update(string name, string email, string phone, string company,
        string bio, string logoUrl, string website)
    {
        Name = name;
        Email = email;
        Phone = phone;
        Company = company;
        Bio = bio;
        LogoUrl = logoUrl;
        Website = website;
        UpdateTimestamp();
    }

    public void Activate() { IsActive = true; UpdateTimestamp(); }
    public void Deactivate() { IsActive = false; UpdateTimestamp(); }
}
