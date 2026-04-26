using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class ShipmentItem : BaseEntity
{
    public int ShipmentId { get; private set; }
    public int ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal Weight { get; private set; }
    public decimal DimensionsLength { get; private set; }
    public decimal DimensionsWidth { get; private set; }
    public decimal DimensionsHeight { get; private set; }
    public string SKU { get; private set; } = string.Empty;

    // Navigation properties
    public Shipment Shipment { get; private set; } = null!;

    private ShipmentItem() { } // EF Core constructor

    public ShipmentItem(int productId, string productName, int quantity, decimal unitPrice)
    {
        ShipmentId = 0; // Will be set by EF Core
        ProductId = productId;
        ProductName = productName;
        Quantity = quantity;
        UnitPrice = unitPrice;
        Weight = 0; // Default weight
        DimensionsLength = 0;
        DimensionsWidth = 0;
        DimensionsHeight = 0;
    }

    public ShipmentItem(int productId, string productName, int quantity, decimal unitPrice,
        decimal weight, decimal length, decimal width, decimal height, string sku)
    {
        ShipmentId = 0; // Will be set by EF Core
        ProductId = productId;
        ProductName = productName;
        Quantity = quantity;
        UnitPrice = unitPrice;
        Weight = weight;
        DimensionsLength = length;
        DimensionsWidth = width;
        DimensionsHeight = height;
        SKU = sku;
    }

    public void UpdateQuantity(int newQuantity)
    {
        if (newQuantity <= 0)
            throw new ArgumentException("Quantity must be greater than 0");

        Quantity = newQuantity;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDimensions(decimal weight, decimal length, decimal width, decimal height)
    {
        if (weight <= 0 || length <= 0 || width <= 0 || height <= 0)
            throw new ArgumentException("Dimensions and weight must be positive");

        Weight = weight;
        DimensionsLength = length;
        DimensionsWidth = width;
        DimensionsHeight = height;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdatePrice(decimal newUnitPrice)
    {
        if (newUnitPrice < 0)
            throw new ArgumentException("Unit price must be non-negative");

        UnitPrice = newUnitPrice;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateSKU(string newSKU)
    {
        SKU = newSKU;
        UpdatedAt = DateTime.UtcNow;
    }

    public decimal TotalValue => Quantity * UnitPrice;
    public decimal Volume => DimensionsLength * DimensionsWidth * DimensionsHeight;
    public decimal TotalWeight => Quantity * Weight;
}
