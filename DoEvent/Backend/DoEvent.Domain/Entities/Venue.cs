namespace DoEvent.Domain.Entities;

public class Venue : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string Country { get; private set; } = string.Empty;
    public int Capacity { get; private set; }
    public string Phone { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Website { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string ImageUrl { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    private readonly List<Event> _events = new();
    public IReadOnlyCollection<Event> Events => _events.AsReadOnly();

    private Venue() { }

    public Venue(string name, string address, string city, string country,
        int capacity, string phone = "", string email = "", string website = "",
        string description = "", string imageUrl = "")
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Venue name cannot be empty.", nameof(name));
        if (capacity <= 0)
            throw new ArgumentException("Capacity must be positive.", nameof(capacity));

        Name = name;
        Address = address;
        City = city;
        Country = country;
        Capacity = capacity;
        Phone = phone;
        Email = email;
        Website = website;
        Description = description;
        ImageUrl = imageUrl;
        IsActive = true;
    }

    public void Update(string name, string address, string city, string country,
        int capacity, string phone, string email, string website, string description, string imageUrl)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Venue name cannot be empty.", nameof(name));
        if (capacity <= 0)
            throw new ArgumentException("Capacity must be positive.", nameof(capacity));

        Name = name;
        Address = address;
        City = city;
        Country = country;
        Capacity = capacity;
        Phone = phone;
        Email = email;
        Website = website;
        Description = description;
        ImageUrl = imageUrl;
        UpdateTimestamp();
    }

    public void Activate() { IsActive = true; UpdateTimestamp(); }
    public void Deactivate() { IsActive = false; UpdateTimestamp(); }
}
