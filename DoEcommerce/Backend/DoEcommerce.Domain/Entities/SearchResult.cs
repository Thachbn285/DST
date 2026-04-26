using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class SearchResult : BaseEntity
{
    public int SearchQueryId { get; private set; }
    public int ProductId { get; private set; }
    public decimal RelevanceScore { get; private set; }
    public int Rank { get; private set; }
    public string? MatchedFields { get; private set; }
    public string? HighlightedText { get; private set; }
    public bool IsClicked { get; private set; }
    public DateTime? ClickedAt { get; private set; }
    public bool IsAddedToCart { get; private set; }
    public DateTime? AddedToCartAt { get; private set; }
    public bool IsPurchased { get; private set; }
    public DateTime? PurchasedAt { get; private set; }

    // Navigation properties
    public SearchQuery SearchQuery { get; private set; } = null!;
    public Product Product { get; private set; } = null!;

    private SearchResult() { } // EF Core constructor

    public SearchResult(int searchQueryId, int productId, decimal relevanceScore, int rank, 
        string? matchedFields = null, string? highlightedText = null)
    {
        if (searchQueryId <= 0 || productId <= 0)
            throw new ArgumentException("SearchQuery ID and Product ID must be positive");

        if (relevanceScore < 0 || relevanceScore > 1)
            throw new ArgumentException("Relevance score must be between 0 and 1");

        if (rank <= 0)
            throw new ArgumentException("Rank must be positive");

        SearchQueryId = searchQueryId;
        ProductId = productId;
        RelevanceScore = relevanceScore;
        Rank = rank;
        MatchedFields = matchedFields;
        HighlightedText = highlightedText;
        IsClicked = false;
        IsAddedToCart = false;
        IsPurchased = false;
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

    public void MarkAsAddedToCart()
    {
        if (!IsAddedToCart)
        {
            IsAddedToCart = true;
            AddedToCartAt = DateTime.UtcNow;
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

    public void UpdateRelevanceScore(decimal newScore)
    {
        if (newScore < 0 || newScore > 1)
            throw new ArgumentException("Relevance score must be between 0 and 1");

        RelevanceScore = newScore;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateRank(int newRank)
    {
        if (newRank <= 0)
            throw new ArgumentException("Rank must be positive");

        Rank = newRank;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateMatchedFields(string matchedFields)
    {
        MatchedFields = matchedFields;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateHighlightedText(string highlightedText)
    {
        HighlightedText = highlightedText;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool HasConversion => IsAddedToCart || IsPurchased;
    public bool IsHighRelevance => RelevanceScore >= 0.8m;
    public bool IsTopResult => Rank <= 3;
}
