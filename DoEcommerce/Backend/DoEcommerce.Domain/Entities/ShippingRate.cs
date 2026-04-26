using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class ShippingRate : BaseEntity
{
    public int ShippingProviderId { get; private set; }
    public string OriginCountry { get; private set; } = string.Empty;
    public string OriginPostalCode { get; private set; } = string.Empty;
    public string DestinationCountry { get; private set; } = string.Empty;
    public string DestinationPostalCode { get; private set; } = string.Empty;
    public decimal BaseRate { get; private set; }
    public decimal RatePerKg { get; private set; }
    public decimal RatePerKm { get; private set; }
    public decimal MinimumCharge { get; private set; }
    public decimal MaximumCharge { get; private set; }
    public decimal FreeShippingThreshold { get; private set; }
    public string RateType { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;
    public DateTime EffectiveFrom { get; private set; }
    public DateTime? EffectiveTo { get; private set; }

    // Navigation properties
    public ShippingProvider ShippingProvider { get; private set; } = null!;

    private ShippingRate() { } // EF Core constructor

    public ShippingRate(int shippingProviderId, string originCountry, string destinationCountry,
        decimal baseRate, decimal ratePerKg, decimal ratePerKm, string rateType, DateTime effectiveFrom)
    {
        ShippingProviderId = shippingProviderId;
        OriginCountry = originCountry;
        DestinationCountry = destinationCountry;
        BaseRate = baseRate;
        RatePerKg = ratePerKg;
        RatePerKm = ratePerKm;
        RateType = rateType;
        EffectiveFrom = effectiveFrom;
        MinimumCharge = 0;
        MaximumCharge = decimal.MaxValue;
        FreeShippingThreshold = decimal.MaxValue;
    }

    public void UpdateRates(decimal baseRate, decimal ratePerKg, decimal ratePerKm, 
        decimal minimumCharge, decimal maximumCharge, decimal freeShippingThreshold)
    {
        if (baseRate < 0 || ratePerKg < 0 || ratePerKm < 0)
            throw new ArgumentException("Rates must be non-negative");

        BaseRate = baseRate;
        RatePerKg = ratePerKg;
        RatePerKm = ratePerKm;
        MinimumCharge = minimumCharge;
        MaximumCharge = maximumCharge;
        FreeShippingThreshold = freeShippingThreshold;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdatePostalCodes(string originPostalCode, string destinationPostalCode)
    {
        OriginPostalCode = originPostalCode;
        DestinationPostalCode = destinationPostalCode;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateEffectivePeriod(DateTime effectiveFrom, DateTime? effectiveTo)
    {
        if (effectiveTo.HasValue && effectiveTo.Value <= effectiveFrom)
            throw new ArgumentException("Effective to date must be after effective from date");

        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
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

    public decimal CalculateShippingCost(decimal weight, decimal distance, decimal orderValue)
    {
        if (!IsActive)
            throw new InvalidOperationException("Shipping rate is not active");

        if (EffectiveFrom > DateTime.UtcNow || (EffectiveTo.HasValue && EffectiveTo.Value < DateTime.UtcNow))
            throw new InvalidOperationException("Shipping rate is not effective for current date");

        decimal cost = BaseRate;

        switch (RateType)
        {
            case ShippingRateType.Flat:
                // Base rate only
                break;

            case ShippingRateType.Weight:
                cost += weight * RatePerKg;
                break;

            case ShippingRateType.Distance:
                cost += distance * RatePerKm;
                break;

            case ShippingRateType.WeightAndDistance:
                cost += (weight * RatePerKg) + (distance * RatePerKm);
                break;

            case ShippingRateType.OrderValue:
                cost = BaseRate;
                if (orderValue >= FreeShippingThreshold)
                    cost = 0;
                break;
        }

        // Apply minimum and maximum charges
        cost = Math.Max(cost, MinimumCharge);
        cost = Math.Min(cost, MaximumCharge);

        return cost;
    }

    public bool IsApplicable(string originCountry, string destinationCountry, 
        string? originPostalCode = null, string? destinationPostalCode = null)
    {
        if (!IsActive)
            return false;

        var now = DateTime.UtcNow;
        if (EffectiveFrom > now || (EffectiveTo.HasValue && EffectiveTo.Value < now))
            return false;

        if (!string.IsNullOrEmpty(OriginCountry) && OriginCountry != originCountry)
            return false;

        if (!string.IsNullOrEmpty(DestinationCountry) && DestinationCountry != destinationCountry)
            return false;

        if (!string.IsNullOrEmpty(OriginPostalCode) && !string.IsNullOrEmpty(originPostalCode))
        {
            if (!IsPostalCodeMatch(OriginPostalCode, originPostalCode))
                return false;
        }

        if (!string.IsNullOrEmpty(DestinationPostalCode) && !string.IsNullOrEmpty(destinationPostalCode))
        {
            if (!IsPostalCodeMatch(DestinationPostalCode, destinationPostalCode))
                return false;
        }

        return true;
    }

    private static bool IsPostalCodeMatch(string pattern, string postalCode)
    {
        if (pattern.Contains("*"))
        {
            // Simple wildcard matching
            var patternParts = pattern.Split('*');
            if (patternParts.Length == 2)
            {
                return postalCode.StartsWith(patternParts[0]) && postalCode.EndsWith(patternParts[1]);
            }
        }

        return string.Equals(pattern, postalCode, StringComparison.OrdinalIgnoreCase);
    }
}

public static class ShippingRateType
{
    public const string Flat = "Flat";
    public const string Weight = "Weight";
    public const string Distance = "Distance";
    public const string WeightAndDistance = "WeightAndDistance";
    public const string OrderValue = "OrderValue";
}
