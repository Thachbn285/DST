using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public string ImageUrl { get; private set; } = string.Empty;
    public int StockQuantity { get; private set; }
    public string Category { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;

    // Navigation properties
    public ICollection<OrderItem> OrderItems { get; private set; } = new List<OrderItem>();
    public ICollection<CartItem> CartItems { get; private set; } = new List<CartItem>();
    public SeoMetadata? SeoMetadata { get; private set; }

    private Product() { } // EF Core constructor

    public Product(string name, string description, decimal price, string imageUrl, int stockQuantity, string category)
    {
        Name = name;
        Description = description;
        Price = price;
        ImageUrl = imageUrl;
        StockQuantity = stockQuantity;
        Category = category;
    }

    public void UpdateDetails(string name, string description, decimal price, string imageUrl, string category)
    {
        Name = name;
        Description = description;
        Price = price;
        ImageUrl = imageUrl;
        Category = category;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateStock(int newQuantity)
    {
        StockQuantity = newQuantity;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool CanPurchase(int quantity)
    {
        return IsActive && StockQuantity >= quantity;
    }
}
