using DoEcommerce.Domain.Entities;

namespace DoEcommerce.Domain.Interfaces;

public interface IStockMovementRepository
{
    Task<StockMovement?> GetByIdAsync(int id);
    Task<IReadOnlyList<StockMovement>> GetAllAsync();
    Task<IReadOnlyList<StockMovement>> GetByProductAsync(int productId);
    Task<IReadOnlyList<StockMovement>> GetByWarehouseAsync(int warehouseId);
    Task<IReadOnlyList<StockMovement>> GetByProductAndWarehouseAsync(int productId, int warehouseId);
    Task<IReadOnlyList<StockMovement>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<IReadOnlyList<StockMovement>> GetByMovementTypeAsync(string movementType);
    Task<IReadOnlyList<StockMovement>> GetByReferenceNumberAsync(string referenceNumber);
    Task<IReadOnlyList<StockMovement>> GetRecentMovementsAsync(int days = 30);
    Task<StockMovement> AddAsync(StockMovement stockMovement);
    Task<StockMovement> UpdateAsync(StockMovement stockMovement);
    Task DeleteAsync(int id);
    Task<decimal> GetTotalCostByProductAsync(int productId);
    Task<decimal> GetTotalCostByWarehouseAsync(int warehouseId);
    Task<IReadOnlyList<StockMovement>> GetUnusualMovementsAsync(int thresholdQuantity = 100);
}
