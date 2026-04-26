using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class InventoryAlert : BaseEntity
{
    public int ProductId { get; private set; }
    public int WarehouseId { get; private set; }
    public string AlertType { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public int CurrentStock { get; private set; }
    public int ReorderLevel { get; private set; }
    public bool IsAcknowledged { get; private set; }
    public DateTime? AcknowledgedAt { get; private set; }
    public string? AcknowledgedBy { get; private set; }
    public DateTime AlertDate { get; private set; }
    public string Severity { get; private set; } = string.Empty;

    // Navigation properties
    public Product Product { get; private set; } = null!;
    public Warehouse Warehouse { get; private set; } = null!;

    private InventoryAlert() { } // EF Core constructor

    public InventoryAlert(int productId, int warehouseId, string alertType, string message,
        int currentStock, int reorderLevel, string severity = AlertSeverity.Medium)
    {
        ProductId = productId;
        WarehouseId = warehouseId;
        AlertType = alertType;
        Message = message;
        CurrentStock = currentStock;
        ReorderLevel = reorderLevel;
        AlertDate = DateTime.UtcNow;
        Severity = severity;
        IsAcknowledged = false;
    }

    public static InventoryAlert CreateLowStockAlert(int productId, int warehouseId, 
        string productName, string warehouseName, int currentStock, int reorderLevel)
    {
        var message = $"Low stock alert: {productName} in {warehouseName}. Current stock: {currentStock}, Reorder level: {reorderLevel}";
        var severity = currentStock == 0 ? AlertSeverity.Critical : AlertSeverity.High;
        
        return new InventoryAlert(productId, warehouseId, InventoryAlertType.LowStock, 
            message, currentStock, reorderLevel, severity);
    }

    public static InventoryAlert CreateOutOfStockAlert(int productId, int warehouseId, 
        string productName, string warehouseName)
    {
        var message = $"OUT OF STOCK: {productName} in {warehouseName}. Stock level: 0";
        
        return new InventoryAlert(productId, warehouseId, InventoryAlertType.OutOfStock, 
            message, 0, 0, AlertSeverity.Critical);
    }

    public static InventoryAlert CreateOverstockAlert(int productId, int warehouseId, 
        string productName, string warehouseName, int currentStock, int maxStock)
    {
        var message = $"Overstock alert: {productName} in {warehouseName}. Current stock: {currentStock}, Maximum stock: {maxStock}";
        
        return new InventoryAlert(productId, warehouseId, InventoryAlertType.Overstock, 
            message, currentStock, maxStock, AlertSeverity.Low);
    }

    public static InventoryAlert CreateExpiryAlert(int productId, int warehouseId, 
        string productName, string warehouseName, DateTime expiryDate)
    {
        var message = $"Expiry alert: {productName} in {warehouseName} expires on {expiryDate:yyyy-MM-dd}";
        
        return new InventoryAlert(productId, warehouseId, InventoryAlertType.Expiry, 
            message, 0, 0, AlertSeverity.Medium);
    }

    public static InventoryAlert CreateMovementAlert(int productId, int warehouseId, 
        string productName, string warehouseName, int movementQuantity, string movementType)
    {
        var message = $"Unusual movement detected: {movementType} of {Math.Abs(movementQuantity)} units of {productName} in {warehouseName}";
        var severity = Math.Abs(movementQuantity) > 100 ? AlertSeverity.High : AlertSeverity.Medium;
        
        return new InventoryAlert(productId, warehouseId, InventoryAlertType.UnusualMovement, 
            message, 0, 0, severity);
    }

    public void Acknowledge(string acknowledgedBy)
    {
        IsAcknowledged = true;
        AcknowledgedAt = DateTime.UtcNow;
        AcknowledgedBy = acknowledgedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateMessage(string newMessage)
    {
        Message = newMessage;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateSeverity(string newSeverity)
    {
        if (!IsValidSeverity(newSeverity))
            throw new ArgumentException("Invalid severity level");

        Severity = newSeverity;
        UpdatedAt = DateTime.UtcNow;
    }

    private static bool IsValidSeverity(string severity)
    {
        return severity == AlertSeverity.Low || 
               severity == AlertSeverity.Medium || 
               severity == AlertSeverity.High || 
               severity == AlertSeverity.Critical;
    }
}

public static class InventoryAlertType
{
    public const string LowStock = "LowStock";
    public const string OutOfStock = "OutOfStock";
    public const string Overstock = "Overstock";
    public const string Expiry = "Expiry";
    public const string UnusualMovement = "UnusualMovement";
    public const string ReorderRequired = "ReorderRequired";
}

public static class AlertSeverity
{
    public const string Low = "Low";
    public const string Medium = "Medium";
    public const string High = "High";
    public const string Critical = "Critical";
}
