namespace DoGym.Domain.Entities;

public class MaintenanceRecord : BaseEntity
{
    public int EquipmentId { get; private set; }
    public DateTime MaintenanceDate { get; private set; }
    public MaintenanceType MaintenanceType { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public decimal Cost { get; private set; }
    public string PerformedBy { get; private set; } = string.Empty;
    public string Notes { get; private set; } = string.Empty;
    public string PartsReplaced { get; private set; } = string.Empty;
    public DateTime? NextMaintenanceDate { get; private set; }
    public bool IsScheduledMaintenance { get; private set; }
    public string Vendor { get; private set; } = string.Empty;
    public string InvoiceNumber { get; private set; } = string.Empty;

    // Navigation properties
    public virtual Equipment Equipment { get; private set; } = null!;

    private MaintenanceRecord() { } // EF Core constructor

    public MaintenanceRecord(int equipmentId, DateTime maintenanceDate, MaintenanceType maintenanceType,
        string description, decimal cost, string performedBy, string notes = "", string partsReplaced = "",
        DateTime? nextMaintenanceDate = null, bool isScheduledMaintenance = false, string vendor = "", string invoiceNumber = "")
    {
        EquipmentId = equipmentId;
        MaintenanceDate = maintenanceDate;
        MaintenanceType = maintenanceType;
        Description = description;
        Cost = cost;
        PerformedBy = performedBy;
        Notes = notes;
        PartsReplaced = partsReplaced;
        NextMaintenanceDate = nextMaintenanceDate;
        IsScheduledMaintenance = isScheduledMaintenance;
        Vendor = vendor;
        InvoiceNumber = invoiceNumber;
    }

    public static MaintenanceRecord CreateScheduledMaintenance(int equipmentId, DateTime maintenanceDate,
        string description, decimal estimatedCost, string vendor = "")
    {
        return new MaintenanceRecord(equipmentId, maintenanceDate, MaintenanceType.Scheduled,
            description, estimatedCost, "System", "", "", maintenanceDate.AddDays(30), true, vendor);
    }

    public static MaintenanceRecord CreateCorrectiveMaintenance(int equipmentId, DateTime maintenanceDate,
        string description, decimal cost, string performedBy, string notes = "", string partsReplaced = "", string vendor = "", string invoiceNumber = "")
    {
        return new MaintenanceRecord(equipmentId, maintenanceDate, MaintenanceType.Corrective,
            description, cost, performedBy, notes, partsReplaced, null, false, vendor, invoiceNumber);
    }

    public void UpdateMaintenanceDetails(string description, decimal cost, string performedBy,
        string notes, string partsReplaced, string vendor, string invoiceNumber)
    {
        Description = description;
        Cost = cost;
        PerformedBy = performedBy;
        Notes = notes;
        PartsReplaced = partsReplaced;
        Vendor = vendor;
        InvoiceNumber = invoiceNumber;
        UpdateTimestamp();
    }

    public void ScheduleNextMaintenance(DateTime nextDate)
    {
        NextMaintenanceDate = nextDate;
        UpdateTimestamp();
    }

    public bool IsOverdue()
    {
        return !IsScheduledMaintenance && MaintenanceDate < DateTime.UtcNow;
    }

    public bool IsUpcoming()
    {
        return IsScheduledMaintenance && MaintenanceDate > DateTime.UtcNow;
    }

    public int GetDaysUntilMaintenance()
    {
        if (!IsScheduledMaintenance) return -1;
        return (int)(MaintenanceDate - DateTime.UtcNow).TotalDays;
    }

    public string GetStatusDisplay()
    {
        if (IsScheduledMaintenance)
        {
            var daysUntil = GetDaysUntilMaintenance();
            return daysUntil switch
            {
                <= 0 => "Due Today",
                <= 7 => $"Due in {daysUntil} days",
                _ => "Scheduled"
            };
        }
        
        return MaintenanceDate < DateTime.UtcNow ? "Completed" : "In Progress";
    }
}

public enum MaintenanceType
{
    Scheduled,
    Corrective,
    Emergency,
    Inspection,
    Calibration,
    Cleaning,
    Repair,
    Replacement
}
