using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class CampaignProduct : BaseEntity
{
    public int CampaignId { get; private set; }
    public int ProductId { get; private set; }
    public decimal DiscountPercentage { get; private set; }
    public int Priority { get; private set; }
    public bool IsActive { get; private set; }

    // Navigation properties
    public Campaign Campaign { get; private set; } = null!;
    public Product Product { get; private set; } = null!;

    private CampaignProduct() { } // EF Core constructor

    public CampaignProduct(int campaignId, int productId, decimal discountPercentage, int priority = 1)
    {
        if (discountPercentage < 0 || discountPercentage > 100)
            throw new ArgumentException("Discount percentage must be between 0 and 100");

        CampaignId = campaignId;
        ProductId = productId;
        DiscountPercentage = discountPercentage;
        Priority = priority;
        IsActive = true;
    }

    public void UpdateDiscount(decimal discountPercentage, int priority)
    {
        if (discountPercentage < 0 || discountPercentage > 100)
            throw new ArgumentException("Discount percentage must be between 0 and 100");

        DiscountPercentage = discountPercentage;
        Priority = priority;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public decimal CalculateDiscount(decimal originalPrice)
    {
        if (!IsActive)
            return 0;

        return originalPrice * (DiscountPercentage / 100);
    }
}
