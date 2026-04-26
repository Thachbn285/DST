namespace DoGym.Domain.Entities;

public class Equipment : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public EquipmentType EquipmentType { get; private set; }
    public string Brand { get; private set; } = string.Empty;
    public string Model { get; private set; } = string.Empty;
    public string SerialNumber { get; private set; } = string.Empty;
    public DateTime PurchaseDate { get; private set; }
    public decimal PurchasePrice { get; private set; }
    public string Location { get; private set; } = string.Empty;
    public string Room { get; private set; } = string.Empty;
    public EquipmentStatus Status { get; private set; }
    public DateTime? LastMaintenanceDate { get; private set; }
    public DateTime? NextMaintenanceDate { get; private set; }
    public int MaintenanceIntervalDays { get; private set; }
    public string ImageUrl { get; private set; } = string.Empty;
    public bool IsAvailable { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public string Specifications { get; private set; } = string.Empty;

    // Navigation properties
    public virtual ICollection<MaintenanceRecord> MaintenanceRecords { get; private set; } = new List<MaintenanceRecord>();
    public virtual ICollection<EquipmentUsage> UsageRecords { get; private set; } = new List<EquipmentUsage>();

    private Equipment() { } // EF Core constructor

    public Equipment(string name, string description, EquipmentType equipmentType,
        string brand, string model, string serialNumber, DateTime purchaseDate,
        decimal purchasePrice, string location, string room, int maintenanceIntervalDays = 30,
        string specifications = "", string notes = "")
    {
        Name = name;
        Description = description;
        EquipmentType = equipmentType;
        Brand = brand;
        Model = model;
        SerialNumber = serialNumber;
        PurchaseDate = purchaseDate;
        PurchasePrice = purchasePrice;
        Location = location;
        Room = room;
        Status = EquipmentStatus.Operational;
        LastMaintenanceDate = purchaseDate;
        NextMaintenanceDate = purchaseDate.AddDays(maintenanceIntervalDays);
        MaintenanceIntervalDays = maintenanceIntervalDays;
        IsAvailable = true;
        Specifications = specifications;
        Notes = notes;
    }

    public void UpdateDetails(string name, string description, string location, string room,
        string specifications, string notes)
    {
        Name = name;
        Description = description;
        Location = location;
        Room = room;
        Specifications = specifications;
        Notes = notes;
        UpdateTimestamp();
    }

    public void UpdateImage(string imageUrl)
    {
        ImageUrl = imageUrl;
        UpdateTimestamp();
    }

    public void SetStatus(EquipmentStatus status)
    {
        Status = status;
        IsAvailable = status == EquipmentStatus.Operational;
        UpdateTimestamp();
    }

    public void SetAvailable()
    {
        IsAvailable = true;
        UpdateTimestamp();
    }

    public void SetUnavailable()
    {
        IsAvailable = false;
        UpdateTimestamp();
    }

    public void ScheduleMaintenance(DateTime maintenanceDate)
    {
        NextMaintenanceDate = maintenanceDate;
        UpdateTimestamp();
    }

    public void CompleteMaintenance(DateTime maintenanceDate, string notes = "")
    {
        LastMaintenanceDate = maintenanceDate;
        NextMaintenanceDate = maintenanceDate.AddDays(MaintenanceIntervalDays);
        Status = EquipmentStatus.Operational;
        IsAvailable = true;
        
        if (!string.IsNullOrEmpty(notes))
        {
            Notes = notes;
        }
        
        UpdateTimestamp();
    }

    public bool IsDueForMaintenance()
    {
        return NextMaintenanceDate.HasValue && NextMaintenanceDate.Value <= DateTime.UtcNow;
    }

    public bool IsOverdueForMaintenance()
    {
        return NextMaintenanceDate.HasValue && NextMaintenanceDate.Value < DateTime.UtcNow;
    }

    public int GetDaysUntilMaintenance()
    {
        if (!NextMaintenanceDate.HasValue) return -1;
        return (int)(NextMaintenanceDate.Value - DateTime.UtcNow).TotalDays;
    }

    public int GetAgeInDays()
    {
        return (int)(DateTime.UtcNow - PurchaseDate).TotalDays;
    }

    public decimal GetDepreciatedValue(double depreciationRate = 0.15)
    {
        var ageInYears = GetAgeInDays() / 365.25;
        var depreciatedValue = PurchasePrice * (decimal)Math.Pow(1 - depreciationRate, ageInYears);
        return Math.Max(depreciatedValue, 0);
    }

    public void RecordUsage(DateTime usageDate, int durationMinutes, string userId, string notes = "")
    {
        var usage = new EquipmentUsage(Id, usageDate, durationMinutes, userId, notes);
        UsageRecords.Add(usage);
        UpdateTimestamp();
    }

    public TimeSpan GetTotalUsageTime()
    {
        return TimeSpan.FromMinutes(UsageRecords.Sum(u => u.DurationMinutes));
    }

    public int GetUsageCount()
    {
        return UsageRecords.Count;
    }

    public DateTime? GetLastUsageDate()
    {
        return UsageRecords.OrderByDescending(u => u.UsageDate).FirstOrDefault()?.UsageDate;
    }

    public List<MaintenanceRecord> GetMaintenanceHistory()
    {
        return MaintenanceRecords.OrderByDescending(m => m.MaintenanceDate).ToList();
    }

    public int GetMaintenanceCount()
    {
        return MaintenanceRecords.Count;
    }

    public decimal GetTotalMaintenanceCost()
    {
        return MaintenanceRecords.Sum(m => m.Cost);
    }

    public bool CanBeUsed()
    {
        return IsAvailable && Status == EquipmentStatus.Operational && !IsDueForMaintenance();
    }

    public string GetStatusDisplay()
    {
        if (IsOverdueForMaintenance())
            return "Overdue for Maintenance";
        if (IsDueForMaintenance())
            return "Due for Maintenance";
        
        return Status.ToString();
    }
}

public enum EquipmentType
{
    Cardio,
    Strength,
    FreeWeights,
    Functional,
    Yoga,
    Pilates,
    Boxing,
    Swimming,
    Recovery,
    Miscellaneous
}

public enum EquipmentStatus
{
    Operational,
    UnderMaintenance,
    OutOfOrder,
    Retired,
    Missing
}
