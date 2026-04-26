using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class InventoryItem : BaseEntity
{
    public int ProductId { get; private set; }
    public int WarehouseId { get; private set; }
    public int Quantity { get; private set; }
    public int ReservedQuantity { get; private set; }
    public int AvailableQuantity => Quantity - ReservedQuantity;
    public decimal CostPerUnit { get; private set; }
    public string Location { get; private set; } = string.Empty;
    public string BinLocation { get; private set; } = string.Empty;
    public DateTime LastStockUpdate { get; private set; }
    public DateTime LastCountDate { get; private set; }
    public int ReorderLevel { get; private set; }
    public int ReorderQuantity { get; private set; }
    public bool IsActive { get; private set; } = true;

    // Navigation properties
    public Product Product { get; private set; } = null!;
    public Warehouse Warehouse { get; private set; } = null!;
    public ICollection<StockMovement> StockMovements { get; private set; } = new List<StockMovement>();
    public ICollection<InventoryAlert> Alerts { get; private set; } = new List<InventoryAlert>();

    private InventoryItem() { } // EF Core constructor

    public InventoryItem(int productId, int warehouseId, int quantity, decimal costPerUnit, 
        string location, string binLocation, int reorderLevel, int reorderQuantity)
    {
        ProductId = productId;
        WarehouseId = warehouseId;
        Quantity = quantity;
        CostPerUnit = costPerUnit;
        Location = location;
        BinLocation = binLocation;
        ReorderLevel = reorderLevel;
        ReorderQuantity = reorderQuantity;
        ReservedQuantity = 0;
        LastStockUpdate = DateTime.UtcNow;
        LastCountDate = DateTime.UtcNow;
    }

    public void AddStock(int quantity, decimal? newCostPerUnit = null)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than 0");

        Quantity += quantity;
        if (newCostPerUnit.HasValue)
            CostPerUnit = newCostPerUnit.Value;
        
        LastStockUpdate = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void RemoveStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than 0");

        if (AvailableQuantity < quantity)
            throw new InvalidOperationException("Insufficient available stock");

        Quantity -= quantity;
        LastStockUpdate = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ReserveStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than 0");

        if (AvailableQuantity < quantity)
            throw new InvalidOperationException("Insufficient available stock for reservation");

        ReservedQuantity += quantity;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ReleaseReservedStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than 0");

        if (ReservedQuantity < quantity)
            throw new InvalidOperationException("Cannot release more than reserved quantity");

        ReservedQuantity -= quantity;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ConfirmReservedStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than 0");

        if (ReservedQuantity < quantity)
            throw new InvalidOperationException("Cannot confirm more than reserved quantity");

        Quantity -= quantity;
        ReservedQuantity -= quantity;
        LastStockUpdate = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateReorderLevel(int newReorderLevel, int newReorderQuantity)
    {
        if (newReorderLevel < 0 || newReorderQuantity < 0)
            throw new ArgumentException("Reorder level and quantity must be non-negative");

        ReorderLevel = newReorderLevel;
        ReorderQuantity = newReorderQuantity;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateLocation(string location, string binLocation)
    {
        Location = location;
        BinLocation = binLocation;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateCost(decimal newCostPerUnit)
    {
        if (newCostPerUnit < 0)
            throw new ArgumentException("Cost per unit must be non-negative");

        CostPerUnit = newCostPerUnit;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateLastCountDate()
    {
        LastCountDate = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool NeedsReorder => AvailableQuantity <= ReorderLevel;
    public decimal TotalValue => Quantity * CostPerUnit;
}
