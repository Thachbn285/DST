using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class Warehouse : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string State { get; private set; } = string.Empty;
    public string Country { get; private set; } = string.Empty;
    public string PostalCode { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;
    public decimal StorageCapacity { get; private set; }
    public decimal CurrentUtilization { get; private set; }

    // Navigation properties
    public ICollection<InventoryItem> InventoryItems { get; private set; } = new List<InventoryItem>();
    public ICollection<StockMovement> StockMovements { get; private set; } = new List<StockMovement>();

    private Warehouse() { } // EF Core constructor

    public Warehouse(string name, string code, string address, string city, string state, 
        string country, string postalCode, string phoneNumber, string email, decimal storageCapacity)
    {
        Name = name;
        Code = code;
        Address = address;
        City = city;
        State = state;
        Country = country;
        PostalCode = postalCode;
        PhoneNumber = phoneNumber;
        Email = email;
        StorageCapacity = storageCapacity;
        CurrentUtilization = 0;
    }

    public void UpdateDetails(string name, string address, string city, string state, 
        string country, string postalCode, string phoneNumber, string email)
    {
        Name = name;
        Address = address;
        City = city;
        State = state;
        Country = country;
        PostalCode = postalCode;
        PhoneNumber = phoneNumber;
        Email = email;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateCapacity(decimal newCapacity)
    {
        if (newCapacity <= 0)
            throw new ArgumentException("Storage capacity must be greater than 0");

        StorageCapacity = newCapacity;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateUtilization(decimal utilization)
    {
        if (utilization < 0 || utilization > StorageCapacity)
            throw new ArgumentException("Utilization must be between 0 and storage capacity");

        CurrentUtilization = utilization;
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

    public decimal AvailableCapacity => StorageCapacity - CurrentUtilization;
    public decimal UtilizationPercentage => StorageCapacity > 0 ? (CurrentUtilization / StorageCapacity) * 100 : 0;
}
