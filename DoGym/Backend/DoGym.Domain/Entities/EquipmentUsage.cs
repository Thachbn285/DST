namespace DoGym.Domain.Entities;

public class EquipmentUsage : BaseEntity
{
    public int EquipmentId { get; private set; }
    public DateTime UsageDate { get; private set; }
    public int DurationMinutes { get; private set; }
    public string UserId { get; private set; } = string.Empty; // Can be MemberId or TrainerId
    public UserType UserType { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public UsageType UsageType { get; private set; }
    public int? ClassId { get; private set; }
    public int? PersonalTrainingSessionId { get; private set; }

    // Navigation properties
    public virtual Equipment Equipment { get; private set; } = null!;

    private EquipmentUsage() { } // EF Core constructor

    public EquipmentUsage(int equipmentId, DateTime usageDate, int durationMinutes, string userId,
        UserType userType, UsageType usageType = UsageType.General, int? classId = null, int? personalTrainingSessionId = null, string notes = "")
    {
        EquipmentId = equipmentId;
        UsageDate = usageDate;
        DurationMinutes = durationMinutes;
        UserId = userId;
        UserType = userType;
        UsageType = usageType;
        ClassId = classId;
        PersonalTrainingSessionId = personalTrainingSessionId;
        Notes = notes;
    }

    public static EquipmentUsage CreateMemberUsage(int equipmentId, int memberId, DateTime usageDate,
        int durationMinutes, UsageType usageType = UsageType.General, int? classId = null, int? personalTrainingSessionId = null, string notes = "")
    {
        return new EquipmentUsage(equipmentId, usageDate, durationMinutes, memberId.ToString(),
            UserType.Member, usageType, classId, personalTrainingSessionId, notes);
    }

    public static EquipmentUsage CreateTrainerUsage(int equipmentId, int trainerId, DateTime usageDate,
        int durationMinutes, UsageType usageType = UsageType.Training, int? classId = null, int? personalTrainingSessionId = null, string notes = "")
    {
        return new EquipmentUsage(equipmentId, usageDate, durationMinutes, trainerId.ToString(),
            UserType.Trainer, usageType, classId, personalTrainingSessionId, notes);
    }

    public void UpdateUsage(int durationMinutes, string notes = "")
    {
        DurationMinutes = durationMinutes;
        Notes = notes;
        UpdateTimestamp();
    }

    public bool IsToday()
    {
        return UsageDate.Date == DateTime.UtcNow.Date;
    }

    public bool IsThisWeek()
    {
        var today = DateTime.UtcNow.Date;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
        var endOfWeek = startOfWeek.AddDays(7);
        return UsageDate >= startOfWeek && UsageDate < endOfWeek;
    }

    public bool IsThisMonth()
    {
        return UsageDate.Year == DateTime.UtcNow.Year && UsageDate.Month == DateTime.UtcNow.Month;
    }

    public string GetUserTypeDisplay()
    {
        return UserType.ToString();
    }

    public string GetUsageTypeDisplay()
    {
        return UsageType.ToString();
    }
}

public enum UserType
{
    Member,
    Trainer,
    Admin
}

public enum UsageType
{
    General,
    Training,
    Class,
    PersonalTraining,
    Maintenance,
    Inspection
}
