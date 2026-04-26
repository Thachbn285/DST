using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class SeoMetadata : BaseEntity
{
    public int ProductId { get; private set; }
    public string MetaTitle { get; private set; } = string.Empty;
    public string MetaDescription { get; private set; } = string.Empty;
    public string MetaKeywords { get; private set; } = string.Empty;
    public string CanonicalUrl { get; private set; } = string.Empty;
    public string? OgTitle { get; private set; }
    public string? OgDescription { get; private set; }
    public string? OgImage { get; private set; }
    public string? TwitterTitle { get; private set; }
    public string? TwitterDescription { get; private set; }
    public string? TwitterImage { get; private set; }
    public string? StructuredData { get; private set; }
    public string? AltText { get; private set; }
    public string? FocusKeyword { get; private set; }
    public int SeoScore { get; private set; }
    public bool IsIndexable { get; private set; }
    public bool IsFollowable { get; private set; }
    public DateTime LastUpdated { get; private set; }
    public string UpdatedBy { get; private set; } = string.Empty;

    // Navigation properties
    public Product Product { get; private set; } = null!;

    private SeoMetadata() { } // EF Core constructor

    public SeoMetadata(int productId, string metaTitle, string metaDescription, string metaKeywords, 
        string canonicalUrl, string updatedBy)
    {
        if (productId <= 0)
            throw new ArgumentException("Product ID must be positive");

        if (string.IsNullOrWhiteSpace(metaTitle))
            throw new ArgumentException("Meta title is required");

        if (string.IsNullOrWhiteSpace(metaDescription))
            throw new ArgumentException("Meta description is required");

        if (string.IsNullOrWhiteSpace(canonicalUrl))
            throw new ArgumentException("Canonical URL is required");

        ProductId = productId;
        MetaTitle = metaTitle;
        MetaDescription = metaDescription;
        MetaKeywords = metaKeywords;
        CanonicalUrl = canonicalUrl;
        UpdatedBy = updatedBy;
        IsIndexable = true;
        IsFollowable = true;
        SeoScore = 0;
        LastUpdated = DateTime.UtcNow;
    }

    public void UpdateBasicSeo(string metaTitle, string metaDescription, string metaKeywords, 
        string canonicalUrl, string updatedBy)
    {
        if (string.IsNullOrWhiteSpace(metaTitle))
            throw new ArgumentException("Meta title is required");

        if (string.IsNullOrWhiteSpace(metaDescription))
            throw new ArgumentException("Meta description is required");

        if (string.IsNullOrWhiteSpace(canonicalUrl))
            throw new ArgumentException("Canonical URL is required");

        MetaTitle = metaTitle;
        MetaDescription = metaDescription;
        MetaKeywords = metaKeywords;
        CanonicalUrl = canonicalUrl;
        UpdatedBy = updatedBy;
        LastUpdated = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateOpenGraph(string? ogTitle, string? ogDescription, string? ogImage)
    {
        OgTitle = ogTitle;
        OgDescription = ogDescription;
        OgImage = ogImage;
        LastUpdated = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateTwitter(string? twitterTitle, string? twitterDescription, string? twitterImage)
    {
        TwitterTitle = twitterTitle;
        TwitterDescription = twitterDescription;
        TwitterImage = twitterImage;
        LastUpdated = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateStructuredData(string structuredData)
    {
        StructuredData = structuredData;
        LastUpdated = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateMedia(string altText, string? focusKeyword = null)
    {
        AltText = altText;
        FocusKeyword = focusKeyword;
        LastUpdated = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateSeoSettings(bool isIndexable, bool isFollowable)
    {
        IsIndexable = isIndexable;
        IsFollowable = isFollowable;
        LastUpdated = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateSeoScore(int score)
    {
        if (score < 0 || score > 100)
            throw new ArgumentException("SEO score must be between 0 and 100");

        SeoScore = score;
        LastUpdated = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool HasValidMetaTags => !string.IsNullOrWhiteSpace(MetaTitle) && 
                                   !string.IsNullOrWhiteSpace(MetaDescription) && 
                                   !string.IsNullOrWhiteSpace(CanonicalUrl);

    public bool HasOpenGraph => !string.IsNullOrWhiteSpace(OgTitle) || 
                               !string.IsNullOrWhiteSpace(OgDescription) || 
                               !string.IsNullOrWhiteSpace(OgImage);

    public bool HasTwitter => !string.IsNullOrWhiteSpace(TwitterTitle) || 
                             !string.IsNullOrWhiteSpace(TwitterDescription) || 
                             !string.IsNullOrWhiteSpace(TwitterImage);

    public bool HasStructuredData => !string.IsNullOrWhiteSpace(StructuredData);

    public int GetMetaTitleLength => MetaTitle.Length;
    public int GetMetaDescriptionLength => MetaDescription.Length;

    public bool IsMetaTitleOptimal => GetMetaTitleLength >= 30 && GetMetaTitleLength <= 60;
    public bool IsMetaDescriptionOptimal => GetMetaDescriptionLength >= 120 && GetMetaDescriptionLength <= 160;

    public string GetSeoGrade()
    {
        var score = 0;
        if (IsMetaTitleOptimal) score += 20;
        if (IsMetaDescriptionOptimal) score += 20;
        if (HasOpenGraph) score += 15;
        if (HasTwitter) score += 15;
        if (HasStructuredData) score += 10;
        if (!string.IsNullOrWhiteSpace(AltText)) score += 10;
        if (!string.IsNullOrWhiteSpace(FocusKeyword)) score += 10;

        if (score >= 90) return "A";
        if (score >= 80) return "B";
        if (score >= 70) return "C";
        if (score >= 60) return "D";
        return "F";
    }
}
