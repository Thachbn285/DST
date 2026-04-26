using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class SupplierProduct : BaseEntity
{
    public int SupplierId { get; private set; }
    public int ProductId { get; private set; }
    public string SupplierProductCode { get; private set; } = string.Empty;
    public decimal UnitPrice { get; private set; }
    public decimal? BulkPrice { get; private set; }
    public int BulkQuantity { get; private set; }
    public int LeadTimeDays { get; private set; }
    public int MinimumOrderQuantity { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime LastUpdated { get; private set; }
    public string Notes { get; private set; } = string.Empty;

    // Navigation properties
    public Supplier Supplier { get; private set; } = null!;
    public Product Product { get; private set; } = null!;

    private SupplierProduct() { } // EF Core constructor

    public SupplierProduct(int supplierId, int productId, string supplierProductCode, 
        decimal unitPrice, int leadTimeDays, int minimumOrderQuantity = 1)
    {
        SupplierId = supplierId;
        ProductId = productId;
        SupplierProductCode = supplierProductCode;
        UnitPrice = unitPrice;
        LeadTimeDays = leadTimeDays;
        MinimumOrderQuantity = minimumOrderQuantity;
        BulkQuantity = minimumOrderQuantity * 10; // Default bulk quantity
        LastUpdated = DateTime.UtcNow;
    }

    public void UpdatePricing(decimal unitPrice, decimal? bulkPrice = null, int bulkQuantity = 0)
    {
        if (unitPrice < 0)
            throw new ArgumentException("Unit price must be non-negative");

        UnitPrice = unitPrice;
        
        if (bulkPrice.HasValue)
        {
            if (bulkPrice.Value < 0)
                throw new ArgumentException("Bulk price must be non-negative");
            
            BulkPrice = bulkPrice.Value;
            BulkQuantity = bulkQuantity > 0 ? bulkQuantity : MinimumOrderQuantity * 10;
        }

        LastUpdated = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateLeadTime(int leadTimeDays)
    {
        if (leadTimeDays < 0)
            throw new ArgumentException("Lead time must be non-negative");

        LeadTimeDays = leadTimeDays;
        LastUpdated = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateMinimumOrderQuantity(int minimumOrderQuantity)
    {
        if (minimumOrderQuantity <= 0)
            throw new ArgumentException("Minimum order quantity must be greater than 0");

        MinimumOrderQuantity = minimumOrderQuantity;
        LastUpdated = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateNotes(string notes)
    {
        Notes = notes;
        LastUpdated = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        LastUpdated = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        LastUpdated = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public decimal GetPriceForQuantity(int quantity)
    {
        if (BulkPrice.HasValue && quantity >= BulkQuantity)
            return BulkPrice.Value;
        
        return UnitPrice;
    }

    public bool CanFulfillQuantity(int quantity)
    {
        return quantity >= MinimumOrderQuantity;
    }

    public DateTime GetEstimatedDeliveryDate(DateTime orderDate)
    {
        return orderDate.AddDays(LeadTimeDays);
    }
}
