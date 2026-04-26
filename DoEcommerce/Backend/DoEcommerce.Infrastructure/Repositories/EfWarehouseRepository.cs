using DoEcommerce.Domain.Entities;
using DoEcommerce.Domain.Interfaces;
using DoEcommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DoEcommerce.Infrastructure.Repositories;

public class EfWarehouseRepository : IWarehouseRepository
{
    private readonly DoEcommerceDbContext _context;

    public EfWarehouseRepository(DoEcommerceDbContext context)
    {
        _context = context;
    }

    public async Task<Warehouse?> GetByIdAsync(int id)
    {
        return await _context.Warehouses
            .Include(w => w.InventoryItems)
            .Include(w => w.StockMovements)
            .FirstOrDefaultAsync(w => w.Id == id);
    }

    public async Task<Warehouse?> GetByCodeAsync(string code)
    {
        return await _context.Warehouses
            .Include(w => w.InventoryItems)
            .Include(w => w.StockMovements)
            .FirstOrDefaultAsync(w => w.Code == code);
    }

    public async Task<IReadOnlyList<Warehouse>> GetAllAsync()
    {
        return await _context.Warehouses
            .Include(w => w.InventoryItems)
            .OrderBy(w => w.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Warehouse>> GetActiveAsync()
    {
        return await _context.Warehouses
            .Include(w => w.InventoryItems)
            .Where(w => w.IsActive)
            .OrderBy(w => w.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Warehouse>> SearchAsync(string searchTerm)
    {
        return await _context.Warehouses
            .Include(w => w.InventoryItems)
            .Where(w => w.Name.Contains(searchTerm) || 
                       w.Code.Contains(searchTerm) || 
                       w.City.Contains(searchTerm) || 
                       w.Country.Contains(searchTerm))
            .OrderBy(w => w.Name)
            .ToListAsync();
    }

    public async Task<Warehouse> AddAsync(Warehouse warehouse)
    {
        await _context.Warehouses.AddAsync(warehouse);
        await _context.SaveChangesAsync();
        return warehouse;
    }

    public async Task<Warehouse> UpdateAsync(Warehouse warehouse)
    {
        _context.Warehouses.Update(warehouse);
        await _context.SaveChangesAsync();
        return warehouse;
    }

    public async Task DeleteAsync(int id)
    {
        var warehouse = await GetByIdAsync(id);
        if (warehouse != null)
        {
            _context.Warehouses.Remove(warehouse);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Warehouses.AnyAsync(w => w.Id == id);
    }

    public async Task<bool> CodeExistsAsync(string code, int? excludeId = null)
    {
        var query = _context.Warehouses.Where(w => w.Code == code);
        if (excludeId.HasValue)
            query = query.Where(w => w.Id != excludeId.Value);
        
        return await query.AnyAsync();
    }

    public async Task<IReadOnlyList<Warehouse>> GetByCityAsync(string city)
    {
        return await _context.Warehouses
            .Include(w => w.InventoryItems)
            .Where(w => w.City == city && w.IsActive)
            .OrderBy(w => w.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Warehouse>> GetByCountryAsync(string country)
    {
        return await _context.Warehouses
            .Include(w => w.InventoryItems)
            .Where(w => w.Country == country && w.IsActive)
            .OrderBy(w => w.Name)
            .ToListAsync();
    }
}
