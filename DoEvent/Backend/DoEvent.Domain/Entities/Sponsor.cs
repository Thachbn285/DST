namespace DoEvent.Domain.Entities;

public enum SponsorLevel
{
    Platinum,
    Gold,
    Silver,
    Bronze,
    Partner
}

public class Sponsor : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public SponsorLevel Level { get; private set; }
    public string LogoUrl { get; private set; } = string.Empty;
    public string Website { get; private set; } = string.Empty;
    public string ContactEmail { get; private set; } = string.Empty;
    public string ContactPhone { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal ContributionAmount { get; private set; }

    public int EventId { get; private set; }
    public virtual Event Event { get; private set; } = null!;

    private Sponsor() { }

    public Sponsor(string name, SponsorLevel level, int eventId,
        string logoUrl = "", string website = "", string contactEmail = "",
        string contactPhone = "", string description = "", decimal contributionAmount = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Sponsor name cannot be empty.", nameof(name));

        Name = name;
        Level = level;
        EventId = eventId;
        LogoUrl = logoUrl;
        Website = website;
        ContactEmail = contactEmail;
        ContactPhone = contactPhone;
        Description = description;
        ContributionAmount = contributionAmount;
    }

    public void Update(string name, SponsorLevel level, string logoUrl, string website,
        string contactEmail, string contactPhone, string description, decimal contributionAmount)
    {
        Name = name;
        Level = level;
        LogoUrl = logoUrl;
        Website = website;
        ContactEmail = contactEmail;
        ContactPhone = contactPhone;
        Description = description;
        ContributionAmount = contributionAmount;
        UpdateTimestamp();
    }
}
