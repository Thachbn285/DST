using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class ProductRecommendation : BaseEntity
{
    public int UserId { get; private set; }
    public int ProductId { get; private set; }
    public int RecommendedProductId { get; private set; }
    public string RecommendationType { get; private set; } = string.Empty;
    public decimal Score { get; private set; }
    public string Reason { get; private set; } = string.Empty;
    public DateTime GeneratedAt { get; private set; }
    public DateTime? ExpiresAt { get; private set; }
    public bool IsViewed { get; private set; }
    public DateTime? ViewedAt { get; private set; }
    public bool IsClicked { get; private set; }
    public DateTime? ClickedAt { get; private set; }
    public bool IsPurchased { get; private set; }
    public DateTime? PurchasedAt { get; private set; }

    // Navigation properties
    public User User { get; private set; } = null!;
    public Product Product { get; private set; } = null!;
    public Product RecommendedProduct { get; private set; } = null!;

    private ProductRecommendation() { } // EF Core constructor

    public ProductRecommendation(int userId, int productId, int recommendedProductId, 
        string recommendationType, decimal score, string reason, DateTime? expiresAt = null)
    {
        if (userId <= 0 || productId <= 0 || recommendedProductId <= 0)
            throw new ArgumentException("User ID, Product ID, and Recommended Product ID must be positive");

        if (userId == recommendedProductId || productId == recommendedProductId)
            throw new ArgumentException("Cannot recommend the same product or user to themselves");

        if (score < 0 || score > 1)
            throw new ArgumentException("Score must be between 0 and 1");

        UserId = userId;
        ProductId = productId;
        RecommendedProductId = recommendedProductId;
        RecommendationType = recommendationType;
        Score = score;
        Reason = reason;
        GeneratedAt = DateTime.UtcNow;
        ExpiresAt = expiresAt;
        IsViewed = false;
        IsClicked = false;
        IsPurchased = false;
    }

    public void MarkAsViewed()
    {
        if (!IsViewed)
        {
            IsViewed = true;
            ViewedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void MarkAsClicked()
    {
        if (!IsClicked)
        {
            IsClicked = true;
            ClickedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void MarkAsPurchased()
    {
        if (!IsPurchased)
        {
            IsPurchased = true;
            PurchasedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void UpdateScore(decimal newScore, string newReason)
    {
        if (newScore < 0 || newScore > 1)
            throw new ArgumentException("Score must be between 0 and 1");

        Score = newScore;
        Reason = newReason;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ExtendExpiry(DateTime newExpiryDate)
    {
        if (newExpiryDate <= DateTime.UtcNow)
            throw new ArgumentException("Expiry date must be in the future");

        ExpiresAt = newExpiryDate;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsExpired => ExpiresAt.HasValue && DateTime.UtcNow > ExpiresAt.Value;
    public bool IsActive => !IsExpired && !IsPurchased;
}

public static class RecommendationType
{
    public const string CollaborativeFiltering = "CollaborativeFiltering";
    public const string ContentBased = "ContentBased";
    public const string Popular = "Popular";
    public const string Trending = "Trending";
    public const string FrequentlyBoughtTogether = "FrequentlyBoughtTogether";
    public const string SimilarProducts = "SimilarProducts";
    public const string CategoryBased = "CategoryBased";
    public const string PriceBased = "PriceBased";
    public const string BrandBased = "BrandBased";
    public const string Seasonal = "Seasonal";
    public const string Personalized = "Personalized";
}
