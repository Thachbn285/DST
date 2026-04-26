using DoEcommerce.Domain.Entities;
using DoEcommerce.Domain.Interfaces;
using DoEcommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DoEcommerce.Infrastructure.Repositories;

public class EfCouponRepository : ICouponRepository
{
    private readonly DoEcommerceDbContext _context;

    public EfCouponRepository(DoEcommerceDbContext context)
    {
        _context = context;
    }

    public async Task<Coupon?> GetByIdAsync(int id)
    {
        return await _context.Coupons
            .Include(c => c.CouponUsages)
            .Include(c => c.CustomerUsages)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Coupon?> GetByCodeAsync(string code)
    {
        return await _context.Coupons
            .Include(c => c.CouponUsages)
            .Include(c => c.CustomerUsages)
            .FirstOrDefaultAsync(c => c.Code == code.ToUpper());
    }

    public async Task<IReadOnlyList<Coupon>> GetAllAsync()
    {
        return await _context.Coupons
            .Include(c => c.CouponUsages)
            .Include(c => c.CustomerUsages)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Coupon>> GetActiveAsync()
    {
        return await _context.Coupons
            .Include(c => c.CouponUsages)
            .Include(c => c.CustomerUsages)
            .Where(c => c.IsActive)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Coupon>> GetValidAsync()
    {
        var now = DateTime.UtcNow;
        return await _context.Coupons
            .Include(c => c.CouponUsages)
            .Include(c => c.CustomerUsages)
            .Where(c => c.IsActive && 
                       c.StartDate <= now && 
                       c.EndDate >= now &&
                       (c.UsageLimit == 0 || c.TimesUsed < c.UsageLimit))
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Coupon>> GetExpiredAsync()
    {
        var now = DateTime.UtcNow;
        return await _context.Coupons
            .Include(c => c.CouponUsages)
            .Include(c => c.CustomerUsages)
            .Where(c => c.EndDate < now)
            .OrderByDescending(c => c.EndDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Coupon>> GetByUsageLimitAsync()
    {
        return await _context.Coupons
            .Include(c => c.CouponUsages)
            .Include(c => c.CustomerUsages)
            .Where(c => c.UsageLimit > 0 && c.TimesUsed >= c.UsageLimit)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<Coupon> AddAsync(Coupon coupon)
    {
        await _context.Coupons.AddAsync(coupon);
        await _context.SaveChangesAsync();
        return coupon;
    }

    public async Task<Coupon> UpdateAsync(Coupon coupon)
    {
        _context.Coupons.Update(coupon);
        await _context.SaveChangesAsync();
        return coupon;
    }

    public async Task DeleteAsync(int id)
    {
        var coupon = await GetByIdAsync(id);
        if (coupon != null)
        {
            _context.Coupons.Remove(coupon);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Coupons.AnyAsync(c => c.Id == id);
    }

    public async Task<bool> CodeExistsAsync(string code, int? excludeId = null)
    {
        var query = _context.Coupons.Where(c => c.Code == code.ToUpper());
        if (excludeId.HasValue)
            query = query.Where(c => c.Id != excludeId.Value);
        
        return await query.AnyAsync();
    }
}
