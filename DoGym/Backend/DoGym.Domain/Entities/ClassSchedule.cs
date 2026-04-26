namespace DoGym.Domain.Entities;

public class ClassSchedule : BaseEntity
{
    public int GymClassId { get; private set; }
    public DateTime ScheduledDate { get; private set; }
    public TimeSpan StartTime { get; private set; }
    public TimeSpan EndTime { get; private set; }
    public string Room { get; private set; } = string.Empty;
    public int TrainerId { get; private set; }
    public ScheduleStatus Status { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public DateTime? CancelledDate { get; private set; }
    public string CancellationReason { get; private set; } = string.Empty;
    public int BookedCount { get; private set; }
    public int MaxCapacity { get; private set; }
    public bool IsRecurring { get; private set; }
    public DateTime? RecurrenceEndDate { get; private set; }

    // Navigation properties
    public virtual GymClass GymClass { get; private set; } = null!;
    public virtual Trainer Trainer { get; private set; } = null!;
    public virtual ICollection<ClassBooking> Bookings { get; private set; } = new List<ClassBooking>();

    private ClassSchedule() { } // EF Core constructor

    public ClassSchedule(int gymClassId, DateTime scheduledDate, TimeSpan startTime, TimeSpan endTime,
        string room, int trainerId, int maxCapacity, bool isRecurring = false, DateTime? recurrenceEndDate = null)
    {
        GymClassId = gymClassId;
        ScheduledDate = scheduledDate;
        StartTime = startTime;
        EndTime = endTime;
        Room = room;
        TrainerId = trainerId;
        Status = ScheduleStatus.Scheduled;
        MaxCapacity = maxCapacity;
        BookedCount = 0;
        IsRecurring = isRecurring;
        RecurrenceEndDate = recurrenceEndDate;
    }

    public void UpdateSchedule(DateTime scheduledDate, TimeSpan startTime, TimeSpan endTime, string room, int trainerId)
    {
        ScheduledDate = scheduledDate;
        StartTime = startTime;
        EndTime = endTime;
        Room = room;
        TrainerId = trainerId;
        UpdateTimestamp();
    }

    public void ConfirmSchedule()
    {
        Status = ScheduleStatus.Confirmed;
        UpdateTimestamp();
    }

    public void CancelSchedule(string reason = "")
    {
        Status = ScheduleStatus.Cancelled;
        CancelledDate = DateTime.UtcNow;
        CancellationReason = reason;
        UpdateTimestamp();
    }

    public void CompleteSchedule()
    {
        Status = ScheduleStatus.Completed;
        UpdateTimestamp();
    }

    public void IncrementBookedCount()
    {
        if (BookedCount < MaxCapacity)
        {
            BookedCount++;
            UpdateTimestamp();
        }
    }

    public void DecrementBookedCount()
    {
        if (BookedCount > 0)
        {
            BookedCount--;
            UpdateTimestamp();
        }
    }

    public bool IsFullyBooked()
    {
        return BookedCount >= MaxCapacity;
    }

    public bool HasAvailableSpots()
    {
        return BookedCount < MaxCapacity;
    }

    public int GetAvailableSpots()
    {
        return MaxCapacity - BookedCount;
    }

    public bool CanBook()
    {
        return Status == ScheduleStatus.Confirmed && HasAvailableSpots() && GetFullStartTime() > DateTime.UtcNow;
    }

    public DateTime GetFullStartTime()
    {
        return ScheduledDate.Date + StartTime;
    }

    public DateTime GetFullEndTime()
    {
        return ScheduledDate.Date + EndTime;
    }

    public TimeSpan GetDuration()
    {
        return EndTime - StartTime;
    }

    public TimeSpan GetTimeUntilClass()
    {
        return GetFullStartTime() - DateTime.UtcNow;
    }

    public bool IsToday()
    {
        return ScheduledDate.Date == DateTime.UtcNow.Date;
    }

    public bool IsUpcoming()
    {
        return Status == ScheduleStatus.Confirmed && GetFullStartTime() > DateTime.UtcNow;
    }

    public bool IsPast()
    {
        return GetFullEndTime() < DateTime.UtcNow;
    }

    public bool IsInProgress()
    {
        var now = DateTime.UtcNow;
        return Status == ScheduleStatus.Confirmed && now >= GetFullStartTime() && now <= GetFullEndTime();
    }

    public string GetStatusDisplay()
    {
        return Status switch
        {
            ScheduleStatus.Scheduled => "Scheduled",
            ScheduleStatus.Confirmed => "Confirmed",
            ScheduleStatus.Cancelled => "Cancelled",
            ScheduleStatus.Completed => "Completed",
            _ => Status.ToString()
        };
    }

    public decimal GetRevenue()
    {
        return BookedCount * (GymClass?.Price ?? 0);
    }
}

public enum ScheduleStatus
{
    Scheduled,
    Confirmed,
    Cancelled,
    Completed
}
