using DoEcommerce.Domain.Entities;
using DoEcommerce.Domain.Interfaces;
using DoEcommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DoEcommerce.Infrastructure.Repositories;

public class EfStockMovementRepository : IStockMovementRepository
{
    private readonly DoEcommerceDbContext _context;

    public EfStockMovementRepository(DoEcommerceDbContext context)
    {
        _context = context;
    }

    public async Task<StockMovement?> GetByIdAsync(int id)
    {
        return await _context.Set<StockMovement>().FindAsync(id);
    }

    public async Task<IReadOnlyList<StockMovement>> GetByProductIdAsync(int productId)
    {
        return await _context.Set<StockMovement>()
            .Where(sm => sm.ProductId == productId)
            .OrderByDescending(sm => sm.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<StockMovement>> GetByWarehouseIdAsync(int warehouseId)
    {
        return await _context.Set<StockMovement>()
            .Where(sm => sm.WarehouseId == warehouseId)
            .OrderByDescending(sm => sm.CreatedAt)
            .ToListAsync();
    }

    public async Task<StockMovement> AddAsync(StockMovement stockMovement)
    {
        await _context.Set<StockMovement>().AddAsync(stockMovement);
        await _context.SaveChangesAsync();
        return stockMovement;
    }
}
