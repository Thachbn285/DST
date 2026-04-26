namespace DoGym.Domain.Entities;

public class TrainerAvailability : BaseEntity
{
    public int TrainerId { get; private set; }
    public DayOfWeek DayOfWeek { get; private set; }
    public TimeSpan StartTime { get; private set; }
    public TimeSpan EndTime { get; private set; }
    public bool IsAvailable { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public AvailabilityType AvailabilityType { get; private set; }

    // Navigation properties
    public virtual Trainer Trainer { get; private set; } = null!;

    private TrainerAvailability() { } // EF Core constructor

    public TrainerAvailability(int trainerId, DayOfWeek dayOfWeek, TimeSpan startTime, TimeSpan endTime,
        AvailabilityType availabilityType = AvailabilityType.Regular, string notes = "")
    {
        TrainerId = trainerId;
        DayOfWeek = dayOfWeek;
        StartTime = startTime;
        EndTime = endTime;
        AvailabilityType = availabilityType;
        IsAvailable = true;
        Notes = notes;
    }

    public void UpdateAvailability(TimeSpan startTime, TimeSpan endTime, AvailabilityType availabilityType, string notes = "")
    {
        StartTime = startTime;
        EndTime = endTime;
        AvailabilityType = availabilityType;
        Notes = notes;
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

    public bool IsAvailableForTime(TimeSpan checkTime)
    {
        return IsAvailable && checkTime >= StartTime && checkTime <= EndTime;
    }

    public TimeSpan GetDuration()
    {
        return EndTime - StartTime;
    }

    public string GetDayDisplay()
    {
        return DayOfWeek.ToString();
    }

    public string GetAvailabilityTypeDisplay()
    {
        return AvailabilityType.ToString();
    }

    public bool IsToday()
    {
        return DateTime.UtcNow.DayOfWeek == DayOfWeek;
    }

    public DateTime GetNextOccurrence()
    {
        var today = DateTime.UtcNow.Date;
        var currentDayOfWeek = today.DayOfWeek;
        var targetDayOfWeek = DayOfWeek;

        var daysUntilTarget = ((int)targetDayOfWeek - (int)currentDayOfWeek + 7) % 7;
        if (daysUntilTarget == 0 && today.TimeOfDay > EndTime)
        {
            daysUntilTarget = 7; // Next week
        }

        var nextDate = today.AddDays(daysUntilTarget);
        return nextDate.Date + StartTime;
    }
}

public enum AvailabilityType
{
    Regular,
    Overtime,
    Substitute,
    Special,
    Vacation,
    SickLeave
}
