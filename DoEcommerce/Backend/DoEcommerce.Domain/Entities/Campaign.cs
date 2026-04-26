using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class Campaign : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string CampaignType { get; private set; } = string.Empty;
    public string Status { get; private set; } = string.Empty;
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public decimal Budget { get; private set; }
    public decimal Spent { get; private set; }
    public string TargetAudience { get; private set; } = string.Empty;
    public string? CouponId { get; private set; }
    public string? BannerImageUrl { get; private set; }
    public string? LandingPageUrl { get; private set; }
    public bool IsActive { get; private set; }
    public int Impressions { get; private set; }
    public int Clicks { get; private set; }
    public int Conversions { get; private set; }
    public decimal Revenue { get; private set; }
    public string CreatedBy { get; private set; } = string.Empty;

    // Navigation properties
    public Coupon? Coupon { get; private set; } = null!;
    public ICollection<CampaignProduct> CampaignProducts { get; private set; } = new List<CampaignProduct>();
    public ICollection<CampaignMetric> Metrics { get; private set; } = new List<CampaignMetric>();

    private Campaign() { } // EF Core constructor

    public Campaign(string name, string description, string campaignType, DateTime startDate, DateTime endDate,
        decimal budget, string targetAudience, string createdBy)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Campaign name is required");

        if (startDate >= endDate)
            throw new ArgumentException("Start date must be before end date");

        if (budget < 0)
            throw new ArgumentException("Budget must be non-negative");

        Name = name;
        Description = description;
        CampaignType = campaignType;
        StartDate = startDate;
        EndDate = endDate;
        Budget = budget;
        TargetAudience = targetAudience;
        CreatedBy = createdBy;
        Status = CampaignStatus.Draft;
        Spent = 0;
        IsActive = false;
        Impressions = 0;
        Clicks = 0;
        Conversions = 0;
        Revenue = 0;
    }

    public void Activate()
    {
        if (Status != CampaignStatus.Draft)
            throw new InvalidOperationException("Only draft campaigns can be activated");

        Status = CampaignStatus.Active;
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Pause()
    {
        if (Status != CampaignStatus.Active)
            throw new InvalidOperationException("Only active campaigns can be paused");

        Status = CampaignStatus.Paused;
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Resume()
    {
        if (Status != CampaignStatus.Paused)
            throw new InvalidOperationException("Only paused campaigns can be resumed");

        Status = CampaignStatus.Active;
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Complete()
    {
        if (Status != CampaignStatus.Active && Status != CampaignStatus.Paused)
            throw new InvalidOperationException("Only active or paused campaigns can be completed");

        Status = CampaignStatus.Completed;
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel(string reason)
    {
        if (Status == CampaignStatus.Completed || Status == CampaignStatus.Cancelled)
            throw new InvalidOperationException("Completed or cancelled campaigns cannot be cancelled again");

        Status = CampaignStatus.Cancelled;
        IsActive = false;
        Description += $"\n\nCancelled on {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}. Reason: {reason}";
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDates(DateTime startDate, DateTime endDate)
    {
        if (startDate >= endDate)
            throw new ArgumentException("Start date must be before end date");

        if (Status == CampaignStatus.Completed || Status == CampaignStatus.Cancelled)
            throw new InvalidOperationException("Cannot change dates of completed or cancelled campaigns");

        StartDate = startDate;
        EndDate = endDate;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateBudget(decimal newBudget)
    {
        if (newBudget < 0)
            throw new ArgumentException("Budget must be non-negative");

        if (newBudget < Spent)
            throw new ArgumentException("New budget cannot be less than amount already spent");

        Budget = newBudget;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(string name, string description, string targetAudience)
    {
        Name = name;
        Description = description;
        TargetAudience = targetAudience;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddProduct(int productId, decimal discountPercentage, int priority = 1)
    {
        var existingProduct = CampaignProducts.FirstOrDefault(cp => cp.ProductId == productId);
        if (existingProduct != null)
        {
            existingProduct.UpdateDiscount(discountPercentage, priority);
        }
        else
        {
            var campaignProduct = new CampaignProduct(Id, productId, discountPercentage, priority);
            CampaignProducts.Add(campaignProduct);
        }
        UpdatedAt = DateTime.UtcNow;
    }

    public void RemoveProduct(int productId)
    {
        var product = CampaignProducts.FirstOrDefault(cp => cp.ProductId == productId);
        if (product != null)
        {
            CampaignProducts.Remove(product);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void TrackImpression()
    {
        Impressions++;
        UpdatedAt = DateTime.UtcNow;
    }

    public void TrackClick()
    {
        Clicks++;
        UpdatedAt = DateTime.UtcNow;
    }

    public void TrackConversion(decimal revenueAmount)
    {
        Conversions++;
        Revenue += revenueAmount;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SpendAmount(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Spent amount must be non-negative");

        if (Spent + amount > Budget)
            throw new InvalidOperationException("Cannot spend more than the campaign budget");

        Spent += amount;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateCoupon(int? couponId)
    {
        CouponId = couponId?.ToString();
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateVisuals(string? bannerImageUrl, string? landingPageUrl)
    {
        BannerImageUrl = bannerImageUrl;
        LandingPageUrl = landingPageUrl;
        UpdatedAt = DateTime.UtcNow;
    }

    public decimal GetCTR() => Impressions > 0 ? (decimal)Clicks / Impressions * 100 : 0;
    public decimal GetConversionRate() => Clicks > 0 ? (decimal)Conversions / Clicks * 100 : 0;
    public decimal GetROI() => Spent > 0 ? (Revenue - Spent) / Spent * 100 : 0;
    public decimal GetBudgetUtilization() => Budget > 0 ? Spent / Budget * 100 : 0;
    public decimal GetCPC() => Clicks > 0 ? Spent / Clicks : 0;
    public decimal GetCPA() => Conversions > 0 ? Spent / Conversions : 0;
    public decimal GetRevenuePerConversion() => Conversions > 0 ? Revenue / Conversions : 0;

    public bool IsRunning => Status == CampaignStatus.Active && IsActive;
    public bool IsScheduled => Status == CampaignStatus.Draft && StartDate > DateTime.UtcNow;
    public bool IsExpired => EndDate < DateTime.UtcNow;
    public bool IsOverBudget => Spent >= Budget;
}

public static class CampaignType
{
    public const string Email = "Email";
    public const string SocialMedia = "SocialMedia";
    public const string SearchEngine = "SearchEngine";
    public const string Display = "Display";
    public const string Affiliate = "Affiliate";
    public const string Influencer = "Influencer";
    public const string Content = "Content";
    public const string Referral = "Referral";
}

public static class CampaignStatus
{
    public const string Draft = "Draft";
    public const string Active = "Active";
    public const string Paused = "Paused";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";
}
