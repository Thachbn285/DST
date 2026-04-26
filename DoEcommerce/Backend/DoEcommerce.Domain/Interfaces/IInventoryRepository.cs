using DoEcommerce.Domain.Entities;

namespace DoEcommerce.Domain.Interfaces;

public interface IInventoryRepository
{
    Task<InventoryItem?> GetByIdAsync(int id);
    Task<InventoryItem?> GetByProductAndWarehouseAsync(int productId, int warehouseId);
    Task<IReadOnlyList<InventoryItem>> GetAllAsync();
    Task<IReadOnlyList<InventoryItem>> GetByProductAsync(int productId);
    Task<IReadOnlyList<InventoryItem>> GetByWarehouseAsync(int warehouseId);
    Task<IReadOnlyList<InventoryItem>> GetActiveAsync();
    Task<IReadOnlyList<InventoryItem>> GetLowStockAsync();
    Task<IReadOnlyList<InventoryItem>> GetOutOfStockAsync();
    Task<IReadOnlyList<InventoryItem>> SearchAsync(string searchTerm);
    Task<InventoryItem> AddAsync(InventoryItem inventoryItem);
    Task<InventoryItem> UpdateAsync(InventoryItem inventoryItem);
    Task DeleteAsync(int id);
    Task<int> GetTotalStockAsync(int productId);
    Task<int> GetAvailableStockAsync(int productId, int warehouseId);
    Task<IReadOnlyList<InventoryItem>> GetItemsNeedingReorderAsync();
}
