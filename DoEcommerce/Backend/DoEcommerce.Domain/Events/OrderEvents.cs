namespace DoEcommerce.Domain.Events;

public class OrderCreatedEvent : DomainEvent
{
    public int OrderId { get; private set; }
    public int UserId { get; private set; }
    public string UserEmail { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string ShippingAddress { get; private set; }
    public string PaymentMethod { get; private set; }
    public List<OrderItemDto> Items { get; private set; }

    public OrderCreatedEvent(int orderId, int userId, string userEmail, decimal totalAmount, 
        string shippingAddress, string paymentMethod, List<OrderItemDto> items)
    {
        OrderId = orderId;
        UserId = userId;
        UserEmail = userEmail;
        TotalAmount = totalAmount;
        ShippingAddress = shippingAddress;
        PaymentMethod = paymentMethod;
        Items = items;
    }
}

public class OrderConfirmedEvent : DomainEvent
{
    public int OrderId { get; private set; }
    public int UserId { get; private set; }
    public string UserEmail { get; private set; }
    public decimal TotalAmount { get; private set; }

    public OrderConfirmedEvent(int orderId, int userId, string userEmail, decimal totalAmount)
    {
        OrderId = orderId;
        UserId = userId;
        UserEmail = userEmail;
        TotalAmount = totalAmount;
    }
}

public class OrderShippedEvent : DomainEvent
{
    public int OrderId { get; private set; }
    public int UserId { get; private set; }
    public string UserEmail { get; private set; }
    public string TrackingNumber { get; private set; }
    public DateTime ShippedDate { get; private set; }

    public OrderShippedEvent(int orderId, int userId, string userEmail, string trackingNumber, DateTime shippedDate)
    {
        OrderId = orderId;
        UserId = userId;
        UserEmail = userEmail;
        TrackingNumber = trackingNumber;
        ShippedDate = shippedDate;
    }
}

public class OrderDeliveredEvent : DomainEvent
{
    public int OrderId { get; private set; }
    public int UserId { get; private set; }
    public string UserEmail { get; private set; }
    public DateTime DeliveredDate { get; private set; }

    public OrderDeliveredEvent(int orderId, int userId, string userEmail, DateTime deliveredDate)
    {
        OrderId = orderId;
        UserId = userId;
        UserEmail = userEmail;
        DeliveredDate = deliveredDate;
    }
}

public class OrderCancelledEvent : DomainEvent
{
    public int OrderId { get; private set; }
    public int UserId { get; private set; }
    public string UserEmail { get; private set; }
    public string Reason { get; private set; }

    public OrderCancelledEvent(int orderId, int userId, string userEmail, string reason)
    {
        OrderId = orderId;
        UserId = userId;
        UserEmail = userEmail;
        Reason = reason;
    }
}

public class OrderItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
