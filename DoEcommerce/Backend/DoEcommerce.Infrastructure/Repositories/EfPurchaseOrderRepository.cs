using DoEcommerce.Domain.Entities;
using DoEcommerce.Domain.Interfaces;
using DoEcommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DoEcommerce.Infrastructure.Repositories;

public class EfPurchaseOrderRepository : IPurchaseOrderRepository
{
    private readonly DoEcommerceDbContext _context;

    public EfPurchaseOrderRepository(DoEcommerceDbContext context)
    {
        _context = context;
    }

    public async Task<PurchaseOrder?> GetByIdAsync(int id)
    {
        return await _context.PurchaseOrders
            .Include(po => po.Supplier)
            .Include(po => po.Items)
            .Include(po => po.StockMovements)
            .FirstOrDefaultAsync(po => po.Id == id);
    }

    public async Task<PurchaseOrder?> GetByOrderNumberAsync(string orderNumber)
    {
        return await _context.PurchaseOrders
            .Include(po => po.Supplier)
            .Include(po => po.Items)
            .Include(po => po.StockMovements)
            .FirstOrDefaultAsync(po => po.OrderNumber == orderNumber);
    }

    public async Task<IReadOnlyList<PurchaseOrder>> GetAllAsync()
    {
        return await _context.PurchaseOrders
            .Include(po => po.Supplier)
            .Include(po => po.Items)
            .OrderByDescending(po => po.OrderDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PurchaseOrder>> GetBySupplierAsync(int supplierId)
    {
        return await _context.PurchaseOrders
            .Include(po => po.Supplier)
            .Include(po => po.Items)
            .Where(po => po.SupplierId == supplierId)
            .OrderByDescending(po => po.OrderDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PurchaseOrder>> GetByStatusAsync(string status)
    {
        return await _context.PurchaseOrders
            .Include(po => po.Supplier)
            .Include(po => po.Items)
            .Where(po => po.Status == status)
            .OrderByDescending(po => po.OrderDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PurchaseOrder>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.PurchaseOrders
            .Include(po => po.Supplier)
            .Include(po => po.Items)
            .Where(po => po.OrderDate >= startDate && po.OrderDate <= endDate)
            .OrderByDescending(po => po.OrderDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PurchaseOrder>> GetPendingAsync()
    {
        return await _context.PurchaseOrders
            .Include(po => po.Supplier)
            .Include(po => po.Items)
            .Where(po => po.Status == PurchaseOrderStatus.Pending)
            .OrderBy(po => po.OrderDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PurchaseOrder>> GetApprovedAsync()
    {
        return await _context.PurchaseOrders
            .Include(po => po.Supplier)
            .Include(po => po.Items)
            .Where(po => po.Status == PurchaseOrderStatus.Approved)
            .OrderByDescending(po => po.OrderDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PurchaseOrder>> GetShippedAsync()
    {
        return await _context.PurchaseOrders
            .Include(po => po.Supplier)
            .Include(po => po.Items)
            .Where(po => po.Status == PurchaseOrderStatus.Shipped)
            .OrderByDescending(po => po.OrderDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PurchaseOrder>> GetDeliveredAsync()
    {
        return await _context.PurchaseOrders
            .Include(po => po.Supplier)
            .Include(po => po.Items)
            .Where(po => po.Status == PurchaseOrderStatus.Delivered)
            .OrderByDescending(po => po.OrderDate)
            .ToListAsync();
    }

    public async Task<PurchaseOrder> AddAsync(PurchaseOrder purchaseOrder)
    {
        await _context.PurchaseOrders.AddAsync(purchaseOrder);
        await _context.SaveChangesAsync();
        return purchaseOrder;
    }

    public async Task<PurchaseOrder> UpdateAsync(PurchaseOrder purchaseOrder)
    {
        _context.PurchaseOrders.Update(purchaseOrder);
        await _context.SaveChangesAsync();
        return purchaseOrder;
    }

    public async Task DeleteAsync(int id)
    {
        var purchaseOrder = await GetByIdAsync(id);
        if (purchaseOrder != null)
        {
            _context.PurchaseOrders.Remove(purchaseOrder);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.PurchaseOrders.AnyAsync(po => po.Id == id);
    }

    public async Task<bool> OrderNumberExistsAsync(string orderNumber, int? excludeId = null)
    {
        var query = _context.PurchaseOrders.Where(po => po.OrderNumber == orderNumber);
        if (excludeId.HasValue)
            query = query.Where(po => po.Id != excludeId.Value);
        
        return await query.AnyAsync();
    }
}
