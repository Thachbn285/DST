namespace DoEvent.Domain.Entities;

public enum EventStatus
{
    Draft,
    Published,
    Cancelled,
    Postponed,
    Completed
}

public class Event : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string ShortDescription { get; private set; } = string.Empty;
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public int MaxAttendees { get; private set; }
    public int CurrentAttendees { get; private set; }
    public EventStatus Status { get; private set; }
    public string ImageUrl { get; private set; } = string.Empty;
    public string Tags { get; private set; } = string.Empty;
    public bool IsFree { get; private set; }
    public bool IsOnline { get; private set; }
    public string OnlineUrl { get; private set; } = string.Empty;

    // Foreign keys
    public int CategoryId { get; private set; }
    public int VenueId { get; private set; }
    public int OrganizerId { get; private set; }

    // Navigation properties
    public virtual EventCategory Category { get; private set; } = null!;
    public virtual Venue Venue { get; private set; } = null!;
    public virtual Organizer Organizer { get; private set; } = null!;

    private readonly List<Ticket> _tickets = new();
    public IReadOnlyCollection<Ticket> Tickets => _tickets.AsReadOnly();

    private readonly List<Registration> _registrations = new();
    public IReadOnlyCollection<Registration> Registrations => _registrations.AsReadOnly();

    private readonly List<Speaker> _speakers = new();
    public IReadOnlyCollection<Speaker> Speakers => _speakers.AsReadOnly();

    private readonly List<Sponsor> _sponsors = new();
    public IReadOnlyCollection<Sponsor> Sponsors => _sponsors.AsReadOnly();

    private Event() { }

    public Event(string name, string description, string shortDescription,
        DateTime startDate, DateTime endDate, int maxAttendees,
        int categoryId, int venueId, int organizerId,
        bool isFree = false, bool isOnline = false,
        string imageUrl = "", string tags = "", string onlineUrl = "")
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Event name cannot be empty.", nameof(name));
        if (endDate <= startDate)
            throw new ArgumentException("End date must be after start date.");
        if (maxAttendees <= 0)
            throw new ArgumentException("Max attendees must be positive.", nameof(maxAttendees));

        Name = name;
        Description = description;
        ShortDescription = shortDescription;
        StartDate = startDate;
        EndDate = endDate;
        MaxAttendees = maxAttendees;
        CurrentAttendees = 0;
        CategoryId = categoryId;
        VenueId = venueId;
        OrganizerId = organizerId;
        IsFree = isFree;
        IsOnline = isOnline;
        ImageUrl = imageUrl;
        Tags = tags;
        OnlineUrl = onlineUrl;
        Status = EventStatus.Draft;
    }

    public void UpdateDetails(string name, string description, string shortDescription,
        DateTime startDate, DateTime endDate, int maxAttendees, bool isFree, bool isOnline,
        string imageUrl, string tags, string onlineUrl)
    {
        if (Status == EventStatus.Completed)
            throw new InvalidOperationException("Cannot update a completed event.");

        Name = name;
        Description = description;
        ShortDescription = shortDescription;
        StartDate = startDate;
        EndDate = endDate;
        MaxAttendees = maxAttendees;
        IsFree = isFree;
        IsOnline = isOnline;
        ImageUrl = imageUrl;
        Tags = tags;
        OnlineUrl = onlineUrl;
        UpdateTimestamp();
    }

    public void Publish()
    {
        if (Status != EventStatus.Draft)
            throw new InvalidOperationException("Only draft events can be published.");
        Status = EventStatus.Published;
        UpdateTimestamp();
    }

    public void Cancel()
    {
        if (Status == EventStatus.Completed)
            throw new InvalidOperationException("Cannot cancel a completed event.");
        Status = EventStatus.Cancelled;
        UpdateTimestamp();
    }

    public void Postpone()
    {
        if (Status == EventStatus.Completed)
            throw new InvalidOperationException("Cannot postpone a completed event.");
        Status = EventStatus.Postponed;
        UpdateTimestamp();
    }

    public void Complete()
    {
        Status = EventStatus.Completed;
        UpdateTimestamp();
    }

    public void IncrementAttendees()
    {
        if (CurrentAttendees >= MaxAttendees)
            throw new InvalidOperationException("Event is at full capacity.");
        CurrentAttendees++;
        UpdateTimestamp();
    }

    public void DecrementAttendees()
    {
        if (CurrentAttendees > 0) CurrentAttendees--;
        UpdateTimestamp();
    }

    public bool HasAvailableCapacity() => CurrentAttendees < MaxAttendees;
    public int AvailableSpots() => MaxAttendees - CurrentAttendees;
}
