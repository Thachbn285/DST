using DoEcommerce.Domain.Entities;
using DoEcommerce.Domain.Interfaces;
using DoEcommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DoEcommerce.Infrastructure.Repositories;

public class EfInventoryRepository : IInventoryRepository
{
    private readonly DoEcommerceDbContext _context;

    public EfInventoryRepository(DoEcommerceDbContext context)
    {
        _context = context;
    }

    public async Task<InventoryItem?> GetByIdAsync(int id)
    {
        return await _context.InventoryItems
            .Include(i => i.Product)
            .Include(i => i.Warehouse)
            .Include(i => i.StockMovements)
            .Include(i => i.Alerts)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<InventoryItem?> GetByProductAndWarehouseAsync(int productId, int warehouseId)
    {
        return await _context.InventoryItems
            .Include(i => i.Product)
            .Include(i => i.Warehouse)
            .Include(i => i.StockMovements)
            .Include(i => i.Alerts)
            .FirstOrDefaultAsync(i => i.ProductId == productId && i.WarehouseId == warehouseId);
    }

    public async Task<IReadOnlyList<InventoryItem>> GetAllAsync()
    {
        return await _context.InventoryItems
            .Include(i => i.Product)
            .Include(i => i.Warehouse)
            .OrderBy(i => i.Product.Name)
            .ThenBy(i => i.Warehouse.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<InventoryItem>> GetByProductAsync(int productId)
    {
        return await _context.InventoryItems
            .Include(i => i.Product)
            .Include(i => i.Warehouse)
            .Include(i => i.StockMovements)
            .Include(i => i.Alerts)
            .Where(i => i.ProductId == productId)
            .OrderBy(i => i.Warehouse.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<InventoryItem>> GetByWarehouseAsync(int warehouseId)
    {
        return await _context.InventoryItems
            .Include(i => i.Product)
            .Include(i => i.Warehouse)
            .Include(i => i.StockMovements)
            .Include(i => i.Alerts)
            .Where(i => i.WarehouseId == warehouseId)
            .OrderBy(i => i.Product.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<InventoryItem>> GetActiveAsync()
    {
        return await _context.InventoryItems
            .Include(i => i.Product)
            .Include(i => i.Warehouse)
            .Where(i => i.IsActive)
            .OrderBy(i => i.Product.Name)
            .ThenBy(i => i.Warehouse.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<InventoryItem>> GetLowStockAsync()
    {
        return await _context.InventoryItems
            .Include(i => i.Product)
            .Include(i => i.Warehouse)
            .Include(i => i.Alerts)
            .Where(i => i.IsActive && i.AvailableQuantity <= i.ReorderLevel)
            .OrderBy(i => i.AvailableQuantity)
            .ThenBy(i => i.Product.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<InventoryItem>> GetOutOfStockAsync()
    {
        return await _context.InventoryItems
            .Include(i => i.Product)
            .Include(i => i.Warehouse)
            .Include(i => i.Alerts)
            .Where(i => i.IsActive && i.AvailableQuantity == 0)
            .OrderBy(i => i.Product.Name)
            .ThenBy(i => i.Warehouse.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<InventoryItem>> SearchAsync(string searchTerm)
    {
        return await _context.InventoryItems
            .Include(i => i.Product)
            .Include(i => i.Warehouse)
            .Where(i => i.Product.Name.Contains(searchTerm) || 
                       i.Product.Category.Contains(searchTerm) ||
                       i.Warehouse.Name.Contains(searchTerm) ||
                       i.Location.Contains(searchTerm))
            .OrderBy(i => i.Product.Name)
            .ToListAsync();
    }

    public async Task<InventoryItem> AddAsync(InventoryItem inventoryItem)
    {
        await _context.InventoryItems.AddAsync(inventoryItem);
        await _context.SaveChangesAsync();
        return inventoryItem;
    }

    public async Task<InventoryItem> UpdateAsync(InventoryItem inventoryItem)
    {
        _context.InventoryItems.Update(inventoryItem);
        await _context.SaveChangesAsync();
        return inventoryItem;
    }

    public async Task DeleteAsync(int id)
    {
        var inventoryItem = await GetByIdAsync(id);
        if (inventoryItem != null)
        {
            _context.InventoryItems.Remove(inventoryItem);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<int> GetTotalStockAsync(int productId)
    {
        return await _context.InventoryItems
            .Where(i => i.ProductId == productId && i.IsActive)
            .SumAsync(i => i.Quantity);
    }

    public async Task<int> GetAvailableStockAsync(int productId, int warehouseId)
    {
        return await _context.InventoryItems
            .Where(i => i.ProductId == productId && i.WarehouseId == warehouseId && i.IsActive)
            .SumAsync(i => i.AvailableQuantity);
    }

    public async Task<IReadOnlyList<InventoryItem>> GetItemsNeedingReorderAsync()
    {
        return await _context.InventoryItems
            .Include(i => i.Product)
            .Include(i => i.Warehouse)
            .Include(i => i.Alerts)
            .Where(i => i.IsActive && i.NeedsReorder)
            .OrderBy(i => i.AvailableQuantity)
            .ThenBy(i => i.Product.Name)
            .ToListAsync();
    }
}
