using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class Shipment : BaseEntity
{
    public string TrackingNumber { get; private set; } = string.Empty;
    public int OrderId { get; private set; }
    public int ShippingProviderId { get; private set; }
    public string CarrierName { get; private set; } = string.Empty;
    public string ServiceType { get; private set; } = string.Empty;
    public string Status { get; private set; } = string.Empty;
    public DateTime ShippedDate { get; private set; }
    public DateTime? EstimatedDeliveryDate { get; private set; }
    public DateTime? ActualDeliveryDate { get; private set; }
    public decimal ShippingCost { get; private set; }
    public decimal Weight { get; private set; }
    public decimal DimensionsLength { get; private set; }
    public decimal DimensionsWidth { get; private set; }
    public decimal DimensionsHeight { get; private set; }
    public string OriginAddress { get; private set; } = string.Empty;
    public string DestinationAddress { get; private set; } = string.Empty;
    public string OriginContactName { get; private set; } = string.Empty;
    public string DestinationContactName { get; private set; } = string.Empty;
    public string OriginContactPhone { get; private set; } = string.Empty;
    public string DestinationContactPhone { get; private set; } = string.Empty;
    public string Notes { get; private set; } = string.Empty;
    public string CreatedBy { get; private set; } = string.Empty;

    // Navigation properties
    public Order Order { get; private set; } = null!;
    public ShippingProvider ShippingProvider { get; private set; } = null!;
    public ICollection<ShipmentTracking> TrackingEvents { get; private set; } = new List<ShipmentTracking>();
    public ICollection<ShipmentItem> Items { get; private set; } = new List<ShipmentItem>();

    private Shipment() { } // EF Core constructor

    public Shipment(int orderId, int shippingProviderId, string carrierName, string serviceType,
        decimal shippingCost, decimal weight, decimal length, decimal width, decimal height,
        string originAddress, string destinationAddress, string originContactName, 
        string destinationContactName, string originContactPhone, string destinationContactPhone, 
        string createdBy)
    {
        OrderId = orderId;
        ShippingProviderId = shippingProviderId;
        TrackingNumber = GenerateTrackingNumber();
        CarrierName = carrierName;
        ServiceType = serviceType;
        Status = ShipmentStatus.Created;
        ShippedDate = DateTime.UtcNow;
        ShippingCost = shippingCost;
        Weight = weight;
        DimensionsLength = length;
        DimensionsWidth = width;
        DimensionsHeight = height;
        OriginAddress = originAddress;
        DestinationAddress = destinationAddress;
        OriginContactName = originContactName;
        DestinationContactName = destinationContactName;
        OriginContactPhone = originContactPhone;
        DestinationContactPhone = destinationContactPhone;
        CreatedBy = createdBy;
    }

    public void AddItem(int productId, string productName, int quantity, decimal unitPrice)
    {
        var existingItem = Items.FirstOrDefault(i => i.ProductId == productId);
        if (existingItem != null)
        {
            existingItem.UpdateQuantity(existingItem.Quantity + quantity);
        }
        else
        {
            var item = new ShipmentItem(productId, productName, quantity, unitPrice);
            Items.Add(item);
        }
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateEstimatedDeliveryDate(DateTime estimatedDate)
    {
        if (estimatedDate < DateTime.UtcNow)
            throw new ArgumentException("Estimated delivery date cannot be in the past");

        EstimatedDeliveryDate = estimatedDate;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsShipped()
    {
        if (Status != ShipmentStatus.Created)
            throw new InvalidOperationException("Only created shipments can be marked as shipped");

        Status = ShipmentStatus.Shipped;
        ShippedDate = DateTime.UtcNow;
        AddTrackingEvent(ShipmentStatus.Shipped, "Shipment has been dispatched", DateTime.UtcNow);
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsInTransit()
    {
        if (Status != ShipmentStatus.Shipped)
            throw new InvalidOperationException("Only shipped shipments can be marked as in transit");

        Status = ShipmentStatus.InTransit;
        AddTrackingEvent(ShipmentStatus.InTransit, "Shipment is in transit", DateTime.UtcNow);
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsDelivered()
    {
        if (Status != ShipmentStatus.InTransit)
            throw new InvalidOperationException("Only in-transit shipments can be marked as delivered");

        Status = ShipmentStatus.Delivered;
        ActualDeliveryDate = DateTime.UtcNow;
        AddTrackingEvent(ShipmentStatus.Delivered, "Shipment has been delivered", DateTime.UtcNow);
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsReturned()
    {
        Status = ShipmentStatus.Returned;
        AddTrackingEvent(ShipmentStatus.Returned, "Shipment has been returned", DateTime.UtcNow);
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsLost()
    {
        Status = ShipmentStatus.Lost;
        AddTrackingEvent(ShipmentStatus.Lost, "Shipment has been marked as lost", DateTime.UtcNow);
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateStatus(string newStatus, string? notes = null)
    {
        if (!IsValidStatus(newStatus))
            throw new ArgumentException("Invalid shipment status");

        Status = newStatus;
        if (!string.IsNullOrEmpty(notes))
            Notes += $"\n\n{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}: {notes}";
        
        AddTrackingEvent(newStatus, $"Status updated to {newStatus}", DateTime.UtcNow);
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateShippingCost(decimal newCost)
    {
        if (newCost < 0)
            throw new ArgumentException("Shipping cost must be non-negative");

        ShippingCost = newCost;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDimensions(decimal length, decimal width, decimal height, decimal weight)
    {
        if (length <= 0 || width <= 0 || height <= 0 || weight <= 0)
            throw new ArgumentException("Dimensions and weight must be positive");

        DimensionsLength = length;
        DimensionsWidth = width;
        DimensionsHeight = height;
        Weight = weight;
        UpdatedAt = DateTime.UtcNow;
    }

    private void AddTrackingEvent(string status, string description, DateTime timestamp)
    {
        var trackingEvent = new ShipmentTracking(Id, TrackingNumber, status, description, timestamp);
        TrackingEvents.Add(trackingEvent);
    }

    private static string GenerateTrackingNumber()
    {
        return $"TRK-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
    }

    private static bool IsValidStatus(string status)
    {
        return status == ShipmentStatus.Created ||
               status == ShipmentStatus.Shipped ||
               status == ShipmentStatus.InTransit ||
               status == ShipmentStatus.OutForDelivery ||
               status == ShipmentStatus.Delivered ||
               status == ShipmentStatus.Returned ||
               status == ShipmentStatus.Lost ||
               status == ShipmentStatus.Cancelled;
    }

    public decimal Volume => DimensionsLength * DimensionsWidth * DimensionsHeight;
    public bool IsDelivered => Status == ShipmentStatus.Delivered;
    public bool IsInTransit => Status == ShipmentStatus.InTransit || Status == ShipmentStatus.OutForDelivery;
    public bool IsDelayed => EstimatedDeliveryDate.HasValue && DateTime.UtcNow > EstimatedDeliveryDate.Value && !IsDelivered;
}

public static class ShipmentStatus
{
    public const string Created = "Created";
    public const string Shipped = "Shipped";
    public const string InTransit = "InTransit";
    public const string OutForDelivery = "OutForDelivery";
    public const string Delivered = "Delivered";
    public const string Returned = "Returned";
    public const string Lost = "Lost";
    public const string Cancelled = "Cancelled";
}
