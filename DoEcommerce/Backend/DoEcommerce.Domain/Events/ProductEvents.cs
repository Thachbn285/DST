namespace DoEcommerce.Domain.Events;

public class ProductCreatedEvent : DomainEvent
{
    public int ProductId { get; private set; }
    public string ProductName { get; private set; }
    public decimal Price { get; private set; }
    public string Category { get; private set; }
    public int StockQuantity { get; private set; }

    public ProductCreatedEvent(int productId, string productName, decimal price, string category, int stockQuantity)
    {
        ProductId = productId;
        ProductName = productName;
        Price = price;
        Category = category;
        StockQuantity = stockQuantity;
    }
}

public class ProductUpdatedEvent : DomainEvent
{
    public int ProductId { get; private set; }
    public string ProductName { get; private set; }
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }

    public ProductUpdatedEvent(int productId, string productName, decimal price, int stockQuantity)
    {
        ProductId = productId;
        ProductName = productName;
        Price = price;
        StockQuantity = stockQuantity;
    }
}

public class ProductStockUpdatedEvent : DomainEvent
{
    public int ProductId { get; private set; }
    public string ProductName { get; private set; }
    public int OldStockQuantity { get; private set; }
    public int NewStockQuantity { get; private set; }
    public int QuantityChange => NewStockQuantity - OldStockQuantity;

    public ProductStockUpdatedEvent(int productId, string productName, int oldStockQuantity, int newStockQuantity)
    {
        ProductId = productId;
        ProductName = productName;
        OldStockQuantity = oldStockQuantity;
        NewStockQuantity = newStockQuantity;
    }
}

public class ProductDeactivatedEvent : DomainEvent
{
    public int ProductId { get; private set; }
    public string ProductName { get; private set; }

    public ProductDeactivatedEvent(int productId, string productName)
    {
        ProductId = productId;
        ProductName = productName;
    }
}
