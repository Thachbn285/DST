using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class SearchFilter : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Type { get; private set; } = string.Empty;
    public string Field { get; private set; } = string.Empty;
    public string? Options { get; private set; }
    public string? DefaultValue { get; private set; }
    public bool IsRequired { get; private set; }
    public bool IsMultiSelect { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsActive { get; private set; }
    public string? CategoryIds { get; private set; }
    public string? Icon { get; private set; }
    public string? Description { get; private set; }

    // Navigation properties
    public ICollection<SearchFilterOption> FilterOptions { get; private set; } = new List<SearchFilterOption>();

    private SearchFilter() { } // EF Core constructor

    public SearchFilter(string name, string type, string field, bool isRequired = false, 
        bool isMultiSelect = false, int displayOrder = 0, string? categoryIds = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Filter name is required");

        if (string.IsNullOrWhiteSpace(field))
            throw new ArgumentException("Filter field is required");

        if (!IsValidFilterType(type))
            throw new ArgumentException("Invalid filter type");

        Name = name;
        Type = type;
        Field = field;
        IsRequired = isRequired;
        IsMultiSelect = isMultiSelect;
        DisplayOrder = displayOrder;
        CategoryIds = categoryIds;
        IsActive = true;
    }

    public void AddOption(string value, string label, string? icon = null, int count = 0)
    {
        var existingOption = FilterOptions.FirstOrDefault(fo => fo.Value == value);
        if (existingOption != null)
        {
            existingOption.UpdateDetails(label, icon, count);
        }
        else
        {
            var option = new SearchFilterOption(Id, value, label, icon, count);
            FilterOptions.Add(option);
        }
        UpdatedAt = DateTime.UtcNow;
    }

    public void RemoveOption(string value)
    {
        var option = FilterOptions.FirstOrDefault(fo => fo.Value == value);
        if (option != null)
        {
            FilterOptions.Remove(option);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void UpdateDetails(string name, string? description, string? icon)
    {
        Name = name;
        Description = description;
        Icon = icon;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDisplayOrder(int displayOrder)
    {
        DisplayOrder = displayOrder;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateOptions(string options)
    {
        Options = options;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDefaultValue(string defaultValue)
    {
        DefaultValue = defaultValue;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateCategoryIds(string categoryIds)
    {
        CategoryIds = categoryIds;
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

    public bool IsApplicableToCategory(int categoryId)
    {
        if (string.IsNullOrEmpty(CategoryIds))
            return true;

        var categoryList = CategoryIds.Split(',').Select(int.Parse).ToList();
        return categoryList.Contains(categoryId);
    }

    private static bool IsValidFilterType(string type)
    {
        return type == SearchFilterType.Range ||
               type == SearchFilterType.Select ||
               type == SearchFilterType.MultiSelect ||
               type == SearchFilterType.CheckBox ||
               type == SearchFilterType.Rating ||
               type == SearchFilterType.DateRange ||
               type == SearchFilterType.PriceRange ||
               type == SearchFilterType.Boolean;
    }
}

public static class SearchFilterType
{
    public const string Range = "Range";
    public const string Select = "Select";
    public const string MultiSelect = "MultiSelect";
    public const string CheckBox = "CheckBox";
    public const string Rating = "Rating";
    public const string DateRange = "DateRange";
    public const string PriceRange = "PriceRange";
    public const string Boolean = "Boolean";
}
