using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class CouponCustomerUsage : BaseEntity
{
    public int CouponId { get; private set; }
    public int CustomerId { get; private set; }
    public int TimesUsed { get; private set; }
    public DateTime LastUsedAt { get; private set; }

    // Navigation properties
    public Coupon Coupon { get; private set; } = null!;

    private CouponCustomerUsage() { } // EF Core constructor

    public CouponCustomerUsage(int couponId, int customerId)
    {
        CouponId = couponId;
        CustomerId = customerId;
        TimesUsed = 0;
        LastUsedAt = DateTime.UtcNow;
    }

    public void IncrementUsage()
    {
        TimesUsed++;
        LastUsedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ResetUsage()
    {
        TimesUsed = 0;
        LastUsedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
}
