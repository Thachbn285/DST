using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class SearchFilterOption : BaseEntity
{
    public int SearchFilterId { get; private set; }
    public string Value { get; private set; } = string.Empty;
    public string Label { get; private set; } = string.Empty;
    public string? Icon { get; private set; }
    public int Count { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsActive { get; private set; }
    public string? Color { get; private set; }
    public string? Description { get; private set; }

    // Navigation properties
    public SearchFilter SearchFilter { get; private set; } = null!;

    private SearchFilterOption() { } // EF Core constructor

    public SearchFilterOption(int searchFilterId, string value, string label, string? icon = null, int count = 0)
    {
        if (searchFilterId <= 0)
            throw new ArgumentException("SearchFilter ID must be positive");

        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Option value is required");

        if (string.IsNullOrWhiteSpace(label))
            throw new ArgumentException("Option label is required");

        SearchFilterId = searchFilterId;
        Value = value;
        Label = label;
        Icon = icon;
        Count = count;
        DisplayOrder = 0;
        IsActive = true;
    }

    public void UpdateDetails(string label, string? icon = null, int count = 0)
    {
        Label = label;
        Icon = icon;
        Count = Math.Max(0, count);
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDisplayOrder(int displayOrder)
    {
        DisplayOrder = displayOrder;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateCount(int newCount)
    {
        Count = Math.Max(0, newCount);
        UpdatedAt = DateTime.UtcNow;
    }

    public void IncrementCount()
    {
        Count++;
        UpdatedAt = DateTime.UtcNow;
    }

    public void DecrementCount()
    {
        Count = Math.Max(0, Count - 1);
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateStyling(string? color, string? description)
    {
        Color = color;
        Description = description;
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

    public bool HasResults => Count > 0;
}
