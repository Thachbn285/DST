using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class Order : BaseEntity
{
    public int UserId { get; private set; }
    public User? User { get; private set; }
    public decimal TotalAmount { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public string ShippingAddress { get; private set; } = string.Empty;
    public string PaymentMethod { get; private set; } = string.Empty;
    public string? Notes { get; private set; }

    // Navigation properties
    public ICollection<OrderItem> Items { get; private set; } = new List<OrderItem>();

    private Order() { } // EF Core constructor

    public Order(int userId, string shippingAddress, string paymentMethod, string? notes = null)
    {
        UserId = userId;
        ShippingAddress = shippingAddress;
        PaymentMethod = paymentMethod;
        Notes = notes;
    }

    public void AddItem(OrderItem item)
    {
        Items.Add(item);
        CalculateTotal();
    }

    public void RemoveItem(OrderItem item)
    {
        Items.Remove(item);
        CalculateTotal();
    }

    public void UpdateStatus(OrderStatus newStatus)
    {
        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (!CanCancel())
            throw new InvalidOperationException("Order cannot be cancelled in its current status");

        Status = OrderStatus.Cancelled;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateShippingAddress(string address)
    {
        ShippingAddress = address;
        UpdatedAt = DateTime.UtcNow;
    }

    private void CalculateTotal()
    {
        TotalAmount = Items.Sum(item => item.TotalPrice);
        UpdatedAt = DateTime.UtcNow;
    }

    public bool CanCancel()
    {
        return Status == OrderStatus.Pending || Status == OrderStatus.Processing;
    }

    public bool CanShip()
    {
        return Status == OrderStatus.Processing;
    }

    public bool CanDeliver()
    {
        return Status == OrderStatus.Shipped;
    }
}

public enum OrderStatus
{
    Pending,
    Processing,
    Shipped,
    Delivered,
    Cancelled
}
