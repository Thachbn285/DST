using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class Coupon : BaseEntity
{
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string DiscountType { get; private set; } = string.Empty;
    public decimal DiscountValue { get; private set; }
    public decimal MinimumOrderAmount { get; private set; }
    public decimal MaximumDiscountAmount { get; private set; }
    public int UsageLimit { get; private set; }
    public int UsageLimitPerCustomer { get; private set; }
    public int TimesUsed { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public bool IsActive { get; private set; }
    public bool IsPublic { get; private set; }
    public string? ApplicableProductIds { get; private set; }
    public string? ApplicableCategoryIds { get; private set; }
    public string? ExcludedProductIds { get; private set; }
    public string? ExcludedCategoryIds { get; private set; }
    public bool FreeShipping { get; private set; }
    public bool FirstTimeCustomerOnly { get; private set; }

    // Navigation properties
    public ICollection<CouponUsage> CouponUsages { get; private set; } = new List<CouponUsage>();
    public ICollection<CouponCustomerUsage> CustomerUsages { get; private set; } = new List<CouponCustomerUsage>();

    private Coupon() { } // EF Core constructor

    public Coupon(string code, string name, string description, string discountType, 
        decimal discountValue, decimal minimumOrderAmount, DateTime startDate, DateTime endDate,
        int usageLimit = 0, int usageLimitPerCustomer = 1, decimal maximumDiscountAmount = decimal.MaxValue)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Coupon code is required");

        if (discountValue <= 0)
            throw new ArgumentException("Discount value must be greater than 0");

        if (discountType == CouponDiscountType.Percentage && discountValue > 100)
            throw new ArgumentException("Percentage discount cannot exceed 100");

        Code = code.ToUpper();
        Name = name;
        Description = description;
        DiscountType = discountType;
        DiscountValue = discountValue;
        MinimumOrderAmount = minimumOrderAmount;
        MaximumDiscountAmount = maximumDiscountAmount;
        UsageLimit = usageLimit;
        UsageLimitPerCustomer = usageLimitPerCustomer;
        StartDate = startDate;
        EndDate = endDate;
        TimesUsed = 0;
        IsActive = true;
        IsPublic = true;
        FreeShipping = false;
        FirstTimeCustomerOnly = false;
    }

    public decimal CalculateDiscount(decimal orderAmount, int customerId, List<int> productIds, List<int> categoryIds)
    {
        if (!IsValid(orderAmount, customerId, productIds, categoryIds))
            return 0;

        decimal discount = 0;

        switch (DiscountType)
        {
            case CouponDiscountType.Percentage:
                discount = orderAmount * (DiscountValue / 100);
                break;
            case CouponDiscountType.FixedAmount:
                discount = DiscountValue;
                break;
        }

        // Apply maximum discount limit
        if (MaximumDiscountAmount != decimal.MaxValue && discount > MaximumDiscountAmount)
            discount = MaximumDiscountAmount;

        // Ensure discount doesn't exceed order amount
        if (discount > orderAmount)
            discount = orderAmount;

        return discount;
    }

    public bool IsValid(decimal orderAmount, int customerId, List<int> productIds, List<int> categoryIds)
    {
        if (!IsActive)
            return false;

        var now = DateTime.UtcNow;
        if (now < StartDate || now > EndDate)
            return false;

        if (UsageLimit > 0 && TimesUsed >= UsageLimit)
            return false;

        if (orderAmount < MinimumOrderAmount)
            return false;

        if (UsageLimitPerCustomer > 0)
        {
            var customerUsage = CustomerUsages.FirstOrDefault(cu => cu.CustomerId == customerId);
            if (customerUsage != null && customerUsage.TimesUsed >= UsageLimitPerCustomer)
                return false;
        }

        if (!IsApplicableToProducts(productIds, categoryIds))
            return false;

        return true;
    }

    private bool IsApplicableToProducts(List<int> productIds, List<int> categoryIds)
    {
        // If no restrictions, applicable to all products
        if (string.IsNullOrEmpty(ApplicableProductIds) && string.IsNullOrEmpty(ApplicableCategoryIds))
            return true;

        bool isApplicable = false;

        // Check applicable products
        if (!string.IsNullOrEmpty(ApplicableProductIds))
        {
            var applicableProductList = ApplicableProductIds.Split(',').Select(int.Parse).ToList();
            isApplicable = productIds.Any(pid => applicableProductList.Contains(pid));
        }

        // Check applicable categories
        if (!string.IsNullOrEmpty(ApplicableCategoryIds))
        {
            var applicableCategoryList = ApplicableCategoryIds.Split(',').Select(int.Parse).ToList();
            isApplicable = isApplicable || categoryIds.Any(cid => applicableCategoryList.Contains(cid));
        }

        // Check excluded products
        if (!string.IsNullOrEmpty(ExcludedProductIds))
        {
            var excludedProductList = ExcludedProductIds.Split(',').Select(int.Parse).ToList();
            if (productIds.Any(pid => excludedProductList.Contains(pid)))
                return false;
        }

        // Check excluded categories
        if (!string.IsNullOrEmpty(ExcludedCategoryIds))
        {
            var excludedCategoryList = ExcludedCategoryIds.Split(',').Select(int.Parse).ToList();
            if (categoryIds.Any(cid => excludedCategoryList.Contains(cid)))
                return false;
        }

        return isApplicable;
    }

    public void UseCoupon(int customerId, int orderId)
    {
        if (!IsActive)
            throw new InvalidOperationException("Coupon is not active");

        TimesUsed++;
        
        var customerUsage = CustomerUsages.FirstOrDefault(cu => cu.CustomerId == customerId);
        if (customerUsage == null)
        {
            customerUsage = new CouponCustomerUsage(Id, customerId);
            CustomerUsages.Add(customerUsage);
        }
        customerUsage.IncrementUsage();

        var couponUsage = new CouponUsage(Id, orderId, customerId, DateTime.UtcNow);
        CouponUsages.Add(couponUsage);

        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(string name, string description, decimal discountValue, 
        decimal minimumOrderAmount, decimal maximumDiscountAmount)
    {
        if (discountValue <= 0)
            throw new ArgumentException("Discount value must be greater than 0");

        if (DiscountType == CouponDiscountType.Percentage && discountValue > 100)
            throw new ArgumentException("Percentage discount cannot exceed 100");

        Name = name;
        Description = description;
        DiscountValue = discountValue;
        MinimumOrderAmount = minimumOrderAmount;
        MaximumDiscountAmount = maximumDiscountAmount;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDates(DateTime startDate, DateTime endDate)
    {
        if (startDate >= endDate)
            throw new ArgumentException("Start date must be before end date");

        StartDate = startDate;
        EndDate = endDate;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateUsageLimits(int usageLimit, int usageLimitPerCustomer)
    {
        if (usageLimit < 0 || usageLimitPerCustomer < 0)
            throw new ArgumentException("Usage limits must be non-negative");

        UsageLimit = usageLimit;
        UsageLimitPerCustomer = usageLimitPerCustomer;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateApplicableProducts(string? applicableProductIds, string? applicableCategoryIds, 
        string? excludedProductIds, string? excludedCategoryIds)
    {
        ApplicableProductIds = applicableProductIds;
        ApplicableCategoryIds = applicableCategoryIds;
        ExcludedProductIds = excludedProductIds;
        ExcludedCategoryIds = excludedCategoryIds;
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

    public void MakePublic()
    {
        IsPublic = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MakePrivate()
    {
        IsPublic = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void EnableFreeShipping()
    {
        FreeShipping = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void DisableFreeShipping()
    {
        FreeShipping = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetFirstTimeCustomerOnly(bool firstTimeOnly)
    {
        FirstTimeCustomerOnly = firstTimeOnly;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsExpired => DateTime.UtcNow > EndDate;
    public bool IsUpcoming => DateTime.UtcNow < StartDate;
    public bool HasReachedUsageLimit => UsageLimit > 0 && TimesUsed >= UsageLimit;
    public decimal UsagePercentage => UsageLimit > 0 ? (decimal)TimesUsed / UsageLimit * 100 : 0;
}

public static class CouponDiscountType
{
    public const string Percentage = "Percentage";
    public const string FixedAmount = "FixedAmount";
}
