using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class PurchaseOrderItem : BaseEntity
{
    public int PurchaseOrderId { get; private set; }
    public int ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal TaxRate { get; private set; }
    public decimal TotalPrice => Quantity * UnitPrice;
    public decimal TaxAmount => TotalPrice * (TaxRate / 100);
    public decimal TotalWithTax => TotalPrice + TaxAmount;

    // Navigation properties
    public PurchaseOrder PurchaseOrder { get; private set; } = null!;

    private PurchaseOrderItem() { } // EF Core constructor

    public PurchaseOrderItem(int productId, string productName, int quantity, decimal unitPrice, decimal taxRate)
    {
        PurchaseOrderId = 0; // Will be set by EF Core
        ProductId = productId;
        ProductName = productName;
        Quantity = quantity;
        UnitPrice = unitPrice;
        TaxRate = taxRate;
    }

    public void UpdateQuantity(int newQuantity, decimal newUnitPrice)
    {
        if (newQuantity <= 0)
            throw new ArgumentException("Quantity must be greater than 0");

        if (newUnitPrice < 0)
            throw new ArgumentException("Unit price must be non-negative");

        Quantity = newQuantity;
        UnitPrice = newUnitPrice;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateTaxRate(decimal newTaxRate)
    {
        if (newTaxRate < 0 || newTaxRate > 100)
            throw new ArgumentException("Tax rate must be between 0 and 100");

        TaxRate = newTaxRate;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateUnitPrice(decimal newUnitPrice)
    {
        if (newUnitPrice < 0)
            throw new ArgumentException("Unit price must be non-negative");

        UnitPrice = newUnitPrice;
        UpdatedAt = DateTime.UtcNow;
    }
}
