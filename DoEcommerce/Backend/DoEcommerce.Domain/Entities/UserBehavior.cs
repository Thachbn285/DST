using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class UserBehavior : BaseEntity
{
    public int UserId { get; private set; }
    public int ProductId { get; private set; }
    public string BehaviorType { get; private set; } = string.Empty;
    public DateTime Timestamp { get; private set; }
    public string? SessionId { get; private set; }
    public string? Source { get; private set; }
    public decimal? Value { get; private set; }
    public string? Metadata { get; private set; }
    public string? ReferralUrl { get; private set; }
    public string? UserAgent { get; private set; }
    public string? IpAddress { get; private set; }

    // Navigation properties
    public User User { get; private set; } = null!;
    public Product Product { get; private set; } = null!;

    private UserBehavior() { } // EF Core constructor

    public UserBehavior(int userId, int productId, string behaviorType, string? sessionId = null, 
        string? source = null, decimal? value = null, string? metadata = null)
    {
        if (userId <= 0 || productId <= 0)
            throw new ArgumentException("User ID and Product ID must be positive");

        UserId = userId;
        ProductId = productId;
        BehaviorType = behaviorType;
        Timestamp = DateTime.UtcNow;
        SessionId = sessionId;
        Source = source;
        Value = value;
        Metadata = metadata;
    }

    public static UserBehavior CreateView(int userId, int productId, string? sessionId = null, string? source = null)
    {
        return new UserBehavior(userId, productId, UserBehaviorType.View, sessionId, source);
    }

    public static UserBehavior CreateClick(int userId, int productId, string? sessionId = null, string? source = null)
    {
        return new UserBehavior(userId, productId, UserBehaviorType.Click, sessionId, source);
    }

    public static UserBehavior CreateAddToCart(int userId, int productId, int quantity, string? sessionId = null)
    {
        return new UserBehavior(userId, productId, UserBehaviorType.AddToCart, sessionId, null, quantity);
    }

    public static UserBehavior CreatePurchase(int userId, int productId, decimal price, int quantity, string? sessionId = null)
    {
        var metadata = System.Text.Json.JsonSerializer.Serialize(new { quantity, price });
        return new UserBehavior(userId, productId, UserBehaviorType.Purchase, sessionId, null, price * quantity, metadata);
    }

    public static UserBehavior CreateSearch(int userId, int productId, string searchTerm, string? sessionId = null)
    {
        var metadata = System.Text.Json.JsonSerializer.Serialize(new { searchTerm });
        return new UserBehavior(userId, productId, UserBehaviorType.Search, sessionId, null, null, metadata);
    }

    public static UserBehavior CreateWishlist(int userId, int productId, string? sessionId = null)
    {
        return new UserBehavior(userId, productId, UserBehaviorType.Wishlist, sessionId);
    }

    public static UserBehavior CreateReview(int userId, int productId, int rating, string? sessionId = null)
    {
        var metadata = System.Text.Json.JsonSerializer.Serialize(new { rating });
        return new UserBehavior(userId, productId, UserBehaviorType.Review, sessionId, null, rating, metadata);
    }

    public static UserBehavior CreateCompare(int userId, int productId, List<int> comparedProductIds, string? sessionId = null)
    {
        var metadata = System.Text.Json.JsonSerializer.Serialize(new { comparedProductIds });
        return new UserBehavior(userId, productId, UserBehaviorType.Compare, sessionId, null, null, metadata);
    }

    public void UpdateMetadata(string metadata)
    {
        Metadata = metadata;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateValue(decimal? value)
    {
        Value = value;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateSource(string source)
    {
        Source = source;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetTrackingInfo(string referralUrl, string userAgent, string ipAddress)
    {
        ReferralUrl = referralUrl;
        UserAgent = userAgent;
        IpAddress = ipAddress;
        UpdatedAt = DateTime.UtcNow;
    }
}

public static class UserBehaviorType
{
    public const string View = "View";
    public const string Click = "Click";
    public const string AddToCart = "AddToCart";
    public const string Purchase = "Purchase";
    public const string Search = "Search";
    public const string Wishlist = "Wishlist";
    public const string Review = "Review";
    public const string Compare = "Compare";
    public const string Share = "Share";
    public const string Filter = "Filter";
    public const string Sort = "Sort";
}
