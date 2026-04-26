namespace DoEvent.Domain.Entities;

public enum TicketType
{
    General,
    VIP,
    EarlyBird,
    Student,
    Group,
    Free
}

public class Ticket : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public TicketType Type { get; private set; }
    public decimal Price { get; private set; }
    public int TotalQuantity { get; private set; }
    public int SoldQuantity { get; private set; }
    public DateTime SaleStartDate { get; private set; }
    public DateTime SaleEndDate { get; private set; }
    public int MaxPerPerson { get; private set; }
    public bool IsActive { get; private set; }

    // Foreign key
    public int EventId { get; private set; }
    public virtual Event Event { get; private set; } = null!;

    private readonly List<Registration> _registrations = new();
    public IReadOnlyCollection<Registration> Registrations => _registrations.AsReadOnly();

    private Ticket() { }

    public Ticket(string name, string description, TicketType type, decimal price,
        int totalQuantity, DateTime saleStartDate, DateTime saleEndDate,
        int eventId, int maxPerPerson = 10)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Ticket name cannot be empty.", nameof(name));
        if (price < 0) throw new ArgumentException("Price cannot be negative.", nameof(price));
        if (totalQuantity <= 0) throw new ArgumentException("Total quantity must be positive.", nameof(totalQuantity));
        if (saleEndDate <= saleStartDate) throw new ArgumentException("Sale end date must be after start date.");

        Name = name;
        Description = description;
        Type = type;
        Price = price;
        TotalQuantity = totalQuantity;
        SoldQuantity = 0;
        SaleStartDate = saleStartDate;
        SaleEndDate = saleEndDate;
        EventId = eventId;
        MaxPerPerson = maxPerPerson;
        IsActive = true;
    }

    public void Sell(int quantity = 1)
    {
        if (SoldQuantity + quantity > TotalQuantity)
            throw new InvalidOperationException("Not enough tickets available.");
        SoldQuantity += quantity;
        UpdateTimestamp();
    }

    public void Refund(int quantity = 1)
    {
        if (SoldQuantity - quantity < 0) SoldQuantity = 0;
        else SoldQuantity -= quantity;
        UpdateTimestamp();
    }

    public int AvailableQuantity() => TotalQuantity - SoldQuantity;
    public bool IsAvailable() => IsActive && SoldQuantity < TotalQuantity && DateTime.UtcNow >= SaleStartDate && DateTime.UtcNow <= SaleEndDate;

    public void Activate() { IsActive = true; UpdateTimestamp(); }
    public void Deactivate() { IsActive = false; UpdateTimestamp(); }
}
