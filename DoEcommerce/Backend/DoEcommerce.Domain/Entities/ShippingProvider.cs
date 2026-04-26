using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class ShippingProvider : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string ApiKey { get; private set; } = string.Empty;
    public string ApiUrl { get; private set; } = string.Empty;
    public string ContactEmail { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;
    public bool SupportsTracking { get; private set; }
    public bool SupportsInternational { get; private set; }
    public decimal DefaultRate { get; private set; }
    public string RateCalculationMethod { get; private set; } = string.Empty;
    public int EstimatedDeliveryDays { get; private set; }
    public string SupportedCountries { get; private set; } = string.Empty;

    // Navigation properties
    public ICollection<ShippingRate> ShippingRates { get; private set; } = new List<ShippingRate>();
    public ICollection<Shipment> Shipments { get; private set; } = new List<Shipment>();

    private ShippingProvider() { } // EF Core constructor

    public ShippingProvider(string name, string code, string apiUrl, string contactEmail, 
        string phoneNumber, bool supportsTracking, bool supportsInternational, 
        decimal defaultRate, string rateCalculationMethod, int estimatedDeliveryDays)
    {
        Name = name;
        Code = code;
        ApiUrl = apiUrl;
        ContactEmail = contactEmail;
        PhoneNumber = phoneNumber;
        SupportsTracking = supportsTracking;
        SupportsInternational = supportsInternational;
        DefaultRate = defaultRate;
        RateCalculationMethod = rateCalculationMethod;
        EstimatedDeliveryDays = estimatedDeliveryDays;
        SupportedCountries = "US,CA,MX"; // Default supported countries
    }

    public void UpdateDetails(string name, string apiUrl, string contactEmail, 
        string phoneNumber, bool supportsTracking, bool supportsInternational, 
        decimal defaultRate, string rateCalculationMethod, int estimatedDeliveryDays)
    {
        Name = name;
        ApiUrl = apiUrl;
        ContactEmail = contactEmail;
        PhoneNumber = phoneNumber;
        SupportsTracking = supportsTracking;
        SupportsInternational = supportsInternational;
        DefaultRate = defaultRate;
        RateCalculationMethod = rateCalculationMethod;
        EstimatedDeliveryDays = estimatedDeliveryDays;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateApiKey(string apiKey)
    {
        ApiKey = apiKey;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateSupportedCountries(string countries)
    {
        SupportedCountries = countries;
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

    public bool SupportsCountry(string countryCode)
    {
        return SupportedCountries.Split(',').Contains(countryCode.ToUpper());
    }

    public DateTime GetEstimatedDeliveryDate(DateTime shipDate)
    {
        return shipDate.AddDays(EstimatedDeliveryDays);
    }
}
