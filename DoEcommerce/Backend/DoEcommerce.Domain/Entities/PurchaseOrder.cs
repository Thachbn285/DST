using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class PurchaseOrder : BaseEntity
{
    public string OrderNumber { get; private set; } = string.Empty;
    public int SupplierId { get; private set; }
    public DateTime OrderDate { get; private set; }
    public DateTime? ExpectedDeliveryDate { get; private set; }
    public DateTime? ActualDeliveryDate { get; private set; }
    public decimal TotalAmount { get; private set; }
    public decimal TaxAmount { get; private set; }
    public decimal ShippingCost { get; private set; }
    public string Status { get; private set; } = string.Empty;
    public string PaymentStatus { get; private set; } = string.Empty;
    public string Notes { get; private set; } = string.Empty;
    public string CreatedBy { get; private set; } = string.Empty;

    // Navigation properties
    public Supplier Supplier { get; private set; } = null!;
    public ICollection<PurchaseOrderItem> Items { get; private set; } = new List<PurchaseOrderItem>();
    public ICollection<StockMovement> StockMovements { get; private set; } = new List<StockMovement>();

    private PurchaseOrder() { } // EF Core constructor

    public PurchaseOrder(int supplierId, string createdBy, string notes = "")
    {
        SupplierId = supplierId;
        OrderNumber = GenerateOrderNumber();
        OrderDate = DateTime.UtcNow;
        Status = PurchaseOrderStatus.Pending;
        PaymentStatus = PaymentStatusConstants.Pending;
        Notes = notes;
        CreatedBy = createdBy;
        TotalAmount = 0;
        TaxAmount = 0;
        ShippingCost = 0;
    }

    public void AddItem(int productId, string productName, int quantity, decimal unitPrice, decimal taxRate = 0)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than 0");

        if (unitPrice < 0)
            throw new ArgumentException("Unit price must be non-negative");

        var existingItem = Items.FirstOrDefault(i => i.ProductId == productId);
        if (existingItem != null)
        {
            existingItem.UpdateQuantity(existingItem.Quantity + quantity, unitPrice);
        }
        else
        {
            var item = new PurchaseOrderItem(productId, productName, quantity, unitPrice, taxRate);
            Items.Add(item);
        }

        RecalculateTotals();
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateItem(int productId, int quantity, decimal unitPrice)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than 0");

        if (unitPrice < 0)
            throw new ArgumentException("Unit price must be non-negative");

        var item = Items.FirstOrDefault(i => i.ProductId == productId);
        if (item == null)
            throw new ArgumentException($"Item with product ID {productId} not found");

        item.UpdateQuantity(quantity, unitPrice);
        RecalculateTotals();
        UpdatedAt = DateTime.UtcNow;
    }

    public void RemoveItem(int productId)
    {
        var item = Items.FirstOrDefault(i => i.ProductId == productId);
        if (item != null)
        {
            Items.Remove(item);
            RecalculateTotals();
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void UpdateExpectedDeliveryDate(DateTime expectedDate)
    {
        if (expectedDate < DateTime.UtcNow)
            throw new ArgumentException("Expected delivery date cannot be in the past");

        ExpectedDeliveryDate = expectedDate;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Confirm()
    {
        if (Status != PurchaseOrderStatus.Pending)
            throw new InvalidOperationException("Only pending orders can be confirmed");

        Status = PurchaseOrderStatus.Confirmed;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Approve()
    {
        if (Status != PurchaseOrderStatus.Confirmed)
            throw new InvalidOperationException("Only confirmed orders can be approved");

        Status = PurchaseOrderStatus.Approved;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsShipped()
    {
        if (Status != PurchaseOrderStatus.Approved)
            throw new InvalidOperationException("Only approved orders can be marked as shipped");

        Status = PurchaseOrderStatus.Shipped;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsDelivered()
    {
        if (Status != PurchaseOrderStatus.Shipped)
            throw new InvalidOperationException("Only shipped orders can be marked as delivered");

        Status = PurchaseOrderStatus.Delivered;
        ActualDeliveryDate = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel(string reason)
    {
        if (Status == PurchaseOrderStatus.Delivered)
            throw new InvalidOperationException("Delivered orders cannot be cancelled");

        Status = PurchaseOrderStatus.Cancelled;
        Notes += $"\n\nCancelled on {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}. Reason: {reason}";
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdatePaymentStatus(string newStatus)
    {
        PaymentStatus = newStatus;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateShippingCost(decimal shippingCost)
    {
        if (shippingCost < 0)
            throw new ArgumentException("Shipping cost must be non-negative");

        ShippingCost = shippingCost;
        RecalculateTotals();
        UpdatedAt = DateTime.UtcNow;
    }

    private void RecalculateTotals()
    {
        TotalAmount = Items.Sum(i => i.TotalPrice);
        TaxAmount = Items.Sum(i => i.TaxAmount);
    }

    private static string GenerateOrderNumber()
    {
        return $"PO-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(1000, 9999)}";
    }
}

public static class PurchaseOrderStatus
{
    public const string Pending = "Pending";
    public const string Confirmed = "Confirmed";
    public const string Approved = "Approved";
    public const string Shipped = "Shipped";
    public const string Delivered = "Delivered";
    public const string Cancelled = "Cancelled";
}

public static class PaymentStatusConstants
{
    public const string Pending = "Pending";
    public const string PartiallyPaid = "PartiallyPaid";
    public const string Paid = "Paid";
    public const string Overdue = "Overdue";
    public const string Refunded = "Refunded";
}
