using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class StockMovement : BaseEntity
{
    public int ProductId { get; private set; }
    public int WarehouseId { get; private set; }
    public int Quantity { get; private set; }
    public string MovementType { get; private set; } = string.Empty;
    public string Reason { get; private set; } = string.Empty;
    public string ReferenceNumber { get; private set; } = string.Empty;
    public decimal UnitCost { get; private set; }
    public DateTime MovementDate { get; private set; }
    public string CreatedBy { get; private set; } = string.Empty;

    // Navigation properties
    public Product Product { get; private set; } = null!;
    public Warehouse Warehouse { get; private set; } = null!;
    public PurchaseOrder? PurchaseOrder { get; private set; }
    public Order? SalesOrder { get; private set; }

    private StockMovement() { } // EF Core constructor

    public StockMovement(int productId, int warehouseId, int quantity, string movementType, 
        string reason, string referenceNumber, decimal unitCost, string createdBy)
    {
        ProductId = productId;
        WarehouseId = warehouseId;
        Quantity = quantity;
        MovementType = movementType;
        Reason = reason;
        ReferenceNumber = referenceNumber;
        UnitCost = unitCost;
        MovementDate = DateTime.UtcNow;
        CreatedBy = createdBy;
    }

    // Factory methods for different movement types
    public static StockMovement CreatePurchaseReceipt(int productId, int warehouseId, 
        int quantity, decimal unitCost, int purchaseOrderId, string createdBy)
    {
        return new StockMovement(productId, warehouseId, quantity, StockMovementType.PurchaseReceipt,
            $"Purchase order #{purchaseOrderId}", purchaseOrderId.ToString(), unitCost, createdBy);
    }

    public static StockMovement CreateSaleIssue(int productId, int warehouseId, 
        int quantity, int orderId, string createdBy)
    {
        return new StockMovement(productId, warehouseId, -quantity, StockMovementType.SaleIssue,
            $"Sales order #{orderId}", orderId.ToString(), 0, createdBy);
    }

    public static StockMovement CreateStockAdjustment(int productId, int warehouseId, 
        int quantity, string reason, decimal unitCost, string createdBy)
    {
        var movementType = quantity > 0 ? StockMovementType.StockIn : StockMovementType.StockOut;
        return new StockMovement(productId, warehouseId, quantity, movementType,
            reason, "ADJ-" + Guid.NewGuid().ToString("N")[..8].ToUpper(), unitCost, createdBy);
    }

    public static StockMovement CreateTransfer(int productId, int fromWarehouseId, 
        int toWarehouseId, int quantity, decimal unitCost, string createdBy)
    {
        // Create two movements: one out, one in
        var movementOut = new StockMovement(productId, fromWarehouseId, -quantity, 
            StockMovementType.TransferOut, $"Transfer to warehouse {toWarehouseId}", 
            $"TR-OUT-{Guid.NewGuid().ToString("N")[..8].ToUpper()}", unitCost, createdBy);
        
        var movementIn = new StockMovement(productId, toWarehouseId, quantity, 
            StockMovementType.TransferIn, $"Transfer from warehouse {fromWarehouseId}", 
            $"TR-IN-{Guid.NewGuid().ToString("N")[..8].ToUpper()}", unitCost, createdBy);
        
        return movementOut; // Return the out movement, in movement will be created separately
    }

    public static StockMovement CreateReturn(int productId, int warehouseId, 
        int quantity, int orderId, decimal unitCost, string createdBy)
    {
        return new StockMovement(productId, warehouseId, quantity, StockMovementType.Return,
            $"Return from order #{orderId}", orderId.ToString(), unitCost, createdBy);
    }

    public void UpdateQuantity(int newQuantity)
    {
        Quantity = newQuantity;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateReason(string newReason)
    {
        Reason = newReason;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateUnitCost(decimal newUnitCost)
    {
        if (newUnitCost < 0)
            throw new ArgumentException("Unit cost must be non-negative");

        UnitCost = newUnitCost;
        UpdatedAt = DateTime.UtcNow;
    }
}

public static class StockMovementType
{
    public const string PurchaseReceipt = "PurchaseReceipt";
    public const string SaleIssue = "SaleIssue";
    public const string StockIn = "StockIn";
    public const string StockOut = "StockOut";
    public const string TransferIn = "TransferIn";
    public const string TransferOut = "TransferOut";
    public const string Return = "Return";
    public const string Adjustment = "Adjustment";
}
