using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class CampaignMetric : BaseEntity
{
    public int CampaignId { get; private set; }
    public DateTime Date { get; private set; }
    public int Impressions { get; private set; }
    public int Clicks { get; private set; }
    public int Conversions { get; private set; }
    public decimal Cost { get; private set; }
    public decimal Revenue { get; private set; }
    public string MetricType { get; private set; } = string.Empty;

    // Navigation properties
    public Campaign Campaign { get; private set; } = null!;

    private CampaignMetric() { } // EF Core constructor

    public CampaignMetric(int campaignId, DateTime date, string metricType)
    {
        CampaignId = campaignId;
        Date = date;
        MetricType = metricType;
        Impressions = 0;
        Clicks = 0;
        Conversions = 0;
        Cost = 0;
        Revenue = 0;
    }

    public CampaignMetric(int campaignId, DateTime date, string metricType,
        int impressions, int clicks, int conversions, decimal cost, decimal revenue)
    {
        CampaignId = campaignId;
        Date = date;
        MetricType = metricType;
        Impressions = impressions;
        Clicks = clicks;
        Conversions = conversions;
        Cost = cost;
        Revenue = revenue;
    }

    public void UpdateMetrics(int impressions, int clicks, int conversions, decimal cost, decimal revenue)
    {
        Impressions = impressions;
        Clicks = clicks;
        Conversions = conversions;
        Cost = cost;
        Revenue = revenue;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddImpressions(int count)
    {
        if (count < 0)
            throw new ArgumentException("Impressions count must be non-negative");

        Impressions += count;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddClicks(int count)
    {
        if (count < 0)
            throw new ArgumentException("Clicks count must be non-negative");

        Clicks += count;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddConversions(int count, decimal revenue)
    {
        if (count < 0)
            throw new ArgumentException("Conversions count must be non-negative");

        if (revenue < 0)
            throw new ArgumentException("Revenue must be non-negative");

        Conversions += count;
        Revenue += revenue;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddCost(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Cost amount must be non-negative");

        Cost += amount;
        UpdatedAt = DateTime.UtcNow;
    }

    public decimal GetCTR() => Impressions > 0 ? (decimal)Clicks / Impressions * 100 : 0;
    public decimal GetConversionRate() => Clicks > 0 ? (decimal)Conversions / Clicks * 100 : 0;
    public decimal GetROI() => Cost > 0 ? (Revenue - Cost) / Cost * 100 : 0;
    public decimal GetCPC() => Clicks > 0 ? Cost / Clicks : 0;
    public decimal GetCPA() => Conversions > 0 ? Cost / Conversions : 0;
}

public static class CampaignMetricType
{
    public const string Daily = "Daily";
    public const string Weekly = "Weekly";
    public const string Monthly = "Monthly";
    public const string Hourly = "Hourly";
}
