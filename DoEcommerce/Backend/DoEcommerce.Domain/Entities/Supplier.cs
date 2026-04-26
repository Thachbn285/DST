using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class Supplier : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string ContactPerson { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string State { get; private set; } = string.Empty;
    public string Country { get; private set; } = string.Empty;
    public string PostalCode { get; private set; } = string.Empty;
    public string Website { get; private set; } = string.Empty;
    public string TaxId { get; private set; } = string.Empty;
    public string PaymentTerms { get; private set; } = string.Empty;
    public int LeadTimeDays { get; private set; }
    public decimal AverageRating { get; private set; }
    public int TotalOrders { get; private set; }
    public bool IsActive { get; private set; } = true;

    // Navigation properties
    public ICollection<PurchaseOrder> PurchaseOrders { get; private set; } = new List<PurchaseOrder>();
    public ICollection<SupplierProduct> Products { get; private set; } = new List<SupplierProduct>();

    private Supplier() { } // EF Core constructor

    public Supplier(string name, string code, string contactPerson, string email, string phoneNumber,
        string address, string city, string state, string country, string postalCode, 
        string website, string taxId, string paymentTerms, int leadTimeDays)
    {
        Name = name;
        Code = code;
        ContactPerson = contactPerson;
        Email = email;
        PhoneNumber = phoneNumber;
        Address = address;
        City = city;
        State = state;
        Country = country;
        PostalCode = postalCode;
        Website = website;
        TaxId = taxId;
        PaymentTerms = paymentTerms;
        LeadTimeDays = leadTimeDays;
        AverageRating = 0;
        TotalOrders = 0;
    }

    public void UpdateDetails(string name, string contactPerson, string email, string phoneNumber,
        string address, string city, string state, string country, string postalCode, 
        string website, string taxId, string paymentTerms, int leadTimeDays)
    {
        Name = name;
        ContactPerson = contactPerson;
        Email = email;
        PhoneNumber = phoneNumber;
        Address = address;
        City = city;
        State = state;
        Country = country;
        PostalCode = postalCode;
        Website = website;
        TaxId = taxId;
        PaymentTerms = paymentTerms;
        LeadTimeDays = leadTimeDays;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateRating(decimal newRating)
    {
        if (newRating < 0 || newRating > 5)
            throw new ArgumentException("Rating must be between 0 and 5");

        AverageRating = newRating;
        UpdatedAt = DateTime.UtcNow;
    }

    public void IncrementOrderCount()
    {
        TotalOrders++;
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

    public string FullAddress => $"{Address}, {City}, {State} {PostalCode}, {Country}";
}
