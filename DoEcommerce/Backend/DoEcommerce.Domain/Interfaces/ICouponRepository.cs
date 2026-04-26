using DoEcommerce.Domain.Entities;

namespace DoEcommerce.Domain.Interfaces;

public interface ICouponRepository
{
    Task<Coupon?> GetByIdAsync(int id);
    Task<Coupon?> GetByCodeAsync(string code);
    Task<IReadOnlyList<Coupon>> GetAllAsync();
    Task<IReadOnlyList<Coupon>> GetActiveAsync();
    Task<IReadOnlyList<Coupon>> GetValidAsync();
    Task<IReadOnlyList<Coupon>> GetExpiredAsync();
    Task<IReadOnlyList<Coupon>> GetByUsageLimitAsync();
    Task<Coupon> AddAsync(Coupon coupon);
    Task<Coupon> UpdateAsync(Coupon coupon);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> CodeExistsAsync(string code, int? excludeId = null);
}
