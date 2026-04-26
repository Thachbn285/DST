namespace DoEcommerce.Domain.Events;

public class ItemAddedToCartEvent : DomainEvent
{
    public int UserId { get; private set; }
    public int ProductId { get; private set; }
    public string ProductName { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal TotalPrice => UnitPrice * Quantity;

    public ItemAddedToCartEvent(int userId, int productId, string productName, int quantity, decimal unitPrice)
    {
        UserId = userId;
        ProductId = productId;
        ProductName = productName;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }
}

public class ItemRemovedFromCartEvent : DomainEvent
{
    public int UserId { get; private set; }
    public int ProductId { get; private set; }
    public string ProductName { get; private set; }
    public int Quantity { get; private set; }

    public ItemRemovedFromCartEvent(int userId, int productId, string productName, int quantity)
    {
        UserId = userId;
        ProductId = productId;
        ProductName = productName;
        Quantity = quantity;
    }
}

public class CartClearedEvent : DomainEvent
{
    public int UserId { get; private set; }
    public int ItemCount { get; private set; }
    public decimal TotalValue { get; private set; }

    public CartClearedEvent(int userId, int itemCount, decimal totalValue)
    {
        UserId = userId;
        ItemCount = itemCount;
        TotalValue = totalValue;
    }
}

public class CartAbandonedEvent : DomainEvent
{
    public int UserId { get; private set; }
    public int ItemCount { get; private set; }
    public decimal TotalValue { get; private set; }
    public DateTime LastActivity { get; private set; }

    public CartAbandonedEvent(int userId, int itemCount, decimal totalValue, DateTime lastActivity)
    {
        UserId = userId;
        ItemCount = itemCount;
        TotalValue = totalValue;
        LastActivity = lastActivity;
    }
}
