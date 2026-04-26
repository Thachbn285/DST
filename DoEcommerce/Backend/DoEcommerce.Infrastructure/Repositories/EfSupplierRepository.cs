using DoEcommerce.Domain.Entities;
using DoEcommerce.Domain.Interfaces;
using DoEcommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DoEcommerce.Infrastructure.Repositories;

public class EfSupplierRepository : ISupplierRepository
{
    private readonly DoEcommerceDbContext _context;

    public EfSupplierRepository(DoEcommerceDbContext context)
    {
        _context = context;
    }

    public async Task<Supplier?> GetByIdAsync(int id)
    {
        return await _context.Suppliers
            .Include(s => s.PurchaseOrders)
            .Include(s => s.Products)
            .ThenInclude(sp => sp.Product)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Supplier?> GetByCodeAsync(string code)
    {
        return await _context.Suppliers
            .Include(s => s.PurchaseOrders)
            .Include(s => s.Products)
            .ThenInclude(sp => sp.Product)
            .FirstOrDefaultAsync(s => s.Code == code);
    }

    public async Task<IReadOnlyList<Supplier>> GetAllAsync()
    {
        return await _context.Suppliers
            .Include(s => s.Products)
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Supplier>> GetActiveAsync()
    {
        return await _context.Suppliers
            .Include(s => s.Products)
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Supplier>> SearchAsync(string searchTerm)
    {
        return await _context.Suppliers
            .Include(s => s.Products)
            .Where(s => s.Name.Contains(searchTerm) || 
                       s.Code.Contains(searchTerm) || 
                       s.ContactPerson.Contains(searchTerm) ||
                       s.Email.Contains(searchTerm))
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<Supplier> AddAsync(Supplier supplier)
    {
        await _context.Suppliers.AddAsync(supplier);
        await _context.SaveChangesAsync();
        return supplier;
    }

    public async Task<Supplier> UpdateAsync(Supplier supplier)
    {
        _context.Suppliers.Update(supplier);
        await _context.SaveChangesAsync();
        return supplier;
    }

    public async Task DeleteAsync(int id)
    {
        var supplier = await GetByIdAsync(id);
        if (supplier != null)
        {
            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Suppliers.AnyAsync(s => s.Id == id);
    }

    public async Task<bool> CodeExistsAsync(string code, int? excludeId = null)
    {
        var query = _context.Suppliers.Where(s => s.Code == code);
        if (excludeId.HasValue)
            query = query.Where(s => s.Id != excludeId.Value);
        
        return await query.AnyAsync();
    }

    public async Task<IReadOnlyList<Supplier>> GetByRatingAsync(decimal minRating)
    {
        return await _context.Suppliers
            .Include(s => s.Products)
            .Where(s => s.IsActive && s.AverageRating >= minRating)
            .OrderByDescending(s => s.AverageRating)
            .ThenBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Supplier>> GetByCountryAsync(string country)
    {
        return await _context.Suppliers
            .Include(s => s.Products)
            .Where(s => s.Country == country && s.IsActive)
            .OrderBy(s => s.Name)
            .ToListAsync();
    }
}
