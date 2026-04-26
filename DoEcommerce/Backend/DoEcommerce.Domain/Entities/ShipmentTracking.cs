using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class ShipmentTracking : BaseEntity
{
    public int ShipmentId { get; private set; }
    public string TrackingNumber { get; private set; } = string.Empty;
    public string Status { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public DateTime Timestamp { get; private set; }
    public string Location { get; private set; } = string.Empty;
    public string? Comments { get; private set; }

    // Navigation property
    public Shipment Shipment { get; private set; } = null!;

    private ShipmentTracking() { } // EF Core constructor

    public ShipmentTracking(int shipmentId, string trackingNumber, string status, string description, DateTime timestamp, string location = "")
    {
        ShipmentId = shipmentId;
        TrackingNumber = trackingNumber;
        Status = status;
        Description = description;
        Timestamp = timestamp;
        Location = location;
    }

    public void UpdateDescription(string newDescription)
    {
        Description = newDescription;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateLocation(string newLocation)
    {
        Location = newLocation;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddComment(string comment)
    {
        Comments = string.IsNullOrEmpty(Comments) ? comment : $"{Comments}\n{comment}";
        UpdatedAt = DateTime.UtcNow;
    }
}
