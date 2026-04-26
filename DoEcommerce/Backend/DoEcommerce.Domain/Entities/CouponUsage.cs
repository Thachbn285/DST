using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class CouponUsage : BaseEntity
{
    public int CouponId { get; private set; }
    public int OrderId { get; private set; }
    public int CustomerId { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public DateTime UsedAt { get; private set; }

    // Navigation properties
    public Coupon Coupon { get; private set; } = null!;
    public Order Order { get; private set; } = null!;

    private CouponUsage() { } // EF Core constructor

    public CouponUsage(int couponId, int orderId, int customerId, DateTime usedAt)
    {
        CouponId = couponId;
        OrderId = orderId;
        CustomerId = customerId;
        UsedAt = usedAt;
        DiscountAmount = 0; // Will be set when coupon is applied
    }

    public CouponUsage(int couponId, int orderId, int customerId, decimal discountAmount, DateTime usedAt)
    {
        CouponId = couponId;
        OrderId = orderId;
        CustomerId = customerId;
        DiscountAmount = discountAmount;
        UsedAt = usedAt;
    }

    public void UpdateDiscountAmount(decimal discountAmount)
    {
        if (discountAmount < 0)
            throw new ArgumentException("Discount amount must be non-negative");

        DiscountAmount = discountAmount;
        UpdatedAt = DateTime.UtcNow;
    }
}
