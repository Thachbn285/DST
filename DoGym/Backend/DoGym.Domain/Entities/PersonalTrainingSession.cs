namespace DoGym.Domain.Entities;

public class PersonalTrainingSession : BaseEntity
{
    public int MemberId { get; private set; }
    public int TrainerId { get; private set; }
    public DateTime ScheduledDate { get; private set; }
    public TimeSpan StartTime { get; private set; }
    public TimeSpan EndTime { get; private set; }
    public SessionStatus Status { get; private set; }
    public decimal Price { get; private set; }
    public string Location { get; private set; } = string.Empty;
    public string FocusAreas { get; private set; } = string.Empty;
    public string Notes { get; private set; } = string.Empty;
    public string TrainerNotes { get; private set; } = string.Empty;
    public DateTime? ActualStartTime { get; private set; }
    public DateTime? ActualEndTime { get; private set; }
    public int DurationMinutes { get; private set; }
    public bool IsPaid { get; private set; }
    public DateTime? CancellationDate { get; private set; }
    public string CancellationReason { get; private set; } = string.Empty;
    public string RescheduleReason { get; private set; } = string.Empty;

    // Navigation properties
    public virtual Member Member { get; private set; } = null!;
    public virtual Trainer Trainer { get; private set; } = null!;
    public virtual Payment? Payment { get; private set; }

    private PersonalTrainingSession() { } // EF Core constructor

    public PersonalTrainingSession(int memberId, int trainerId, DateTime scheduledDate,
        TimeSpan startTime, TimeSpan endTime, decimal price, string location = "",
        string focusAreas = "", int durationMinutes = 60)
    {
        MemberId = memberId;
        TrainerId = trainerId;
        ScheduledDate = scheduledDate;
        StartTime = startTime;
        EndTime = endTime;
        Status = SessionStatus.Scheduled;
        Price = price;
        Location = location;
        FocusAreas = focusAreas;
        DurationMinutes = durationMinutes;
        IsPaid = false;
    }

    public void ConfirmSession()
    {
        Status = SessionStatus.Confirmed;
        UpdateTimestamp();
    }

    public void StartSession(DateTime actualStartTime)
    {
        Status = SessionStatus.InProgress;
        ActualStartTime = actualStartTime;
        UpdateTimestamp();
    }

    public void CompleteSession(DateTime actualEndTime, string trainerNotes = "")
    {
        Status = SessionStatus.Completed;
        ActualEndTime = actualEndTime;
        TrainerNotes = trainerNotes;
        
        // Calculate actual duration if not provided
        if (ActualStartTime.HasValue)
        {
            var actualDuration = actualEndTime - ActualStartTime.Value;
            DurationMinutes = (int)actualDuration.TotalMinutes;
        }
        
        UpdateTimestamp();
    }

    public void CancelSession(string reason = "")
    {
        Status = SessionStatus.Cancelled;
        CancellationDate = DateTime.UtcNow;
        CancellationReason = reason;
        UpdateTimestamp();
    }

    public void NoShow()
    {
        Status = SessionStatus.NoShow;
        UpdateTimestamp();
    }

    public void Reschedule(DateTime newDate, TimeSpan newStartTime, TimeSpan newEndTime, string reason = "")
    {
        ScheduledDate = newDate;
        StartTime = newStartTime;
        EndTime = newEndTime;
        Status = SessionStatus.Rescheduled;
        RescheduleReason = reason;
        UpdateTimestamp();
    }

    public void MarkAsPaid()
    {
        IsPaid = true;
        UpdateTimestamp();
    }

    public bool CanCancel()
    {
        var cancellationDeadline = ScheduledDate.AddHours(-24); // 24 hours before session
        return Status == SessionStatus.Scheduled && DateTime.UtcNow < cancellationDeadline;
    }

    public bool CanReschedule()
    {
        var rescheduleDeadline = ScheduledDate.AddHours(-12); // 12 hours before session
        return Status == SessionStatus.Scheduled && DateTime.UtcNow < rescheduleDeadline;
    }

    public bool IsUpcoming()
    {
        return Status == SessionStatus.Scheduled && ScheduledDate > DateTime.UtcNow;
    }

    public bool IsPast()
    {
        return ScheduledDate < DateTime.UtcNow;
    }

    public bool IsInProgress()
    {
        return Status == SessionStatus.InProgress;
    }

    public TimeSpan GetDuration()
    {
        return EndTime - StartTime;
    }

    public DateTime GetFullStartTime()
    {
        return ScheduledDate.Date + StartTime;
    }

    public DateTime GetFullEndTime()
    {
        return ScheduledDate.Date + EndTime;
    }

    public TimeSpan GetTimeUntilSession()
    {
        return GetFullStartTime() - DateTime.UtcNow;
    }

    public string GetStatusDisplay()
    {
        return Status switch
        {
            SessionStatus.Scheduled => IsPaid ? "Scheduled (Paid)" : "Scheduled (Pending Payment)",
            SessionStatus.Confirmed => "Confirmed",
            SessionStatus.InProgress => "In Progress",
            SessionStatus.Completed => "Completed",
            SessionStatus.Cancelled => "Cancelled",
            SessionStatus.NoShow => "No Show",
            SessionStatus.Rescheduled => "Rescheduled",
            _ => Status.ToString()
        };
    }

    public decimal GetActualPrice()
    {
        // This could include discounts based on membership type
        return Price;
    }

    public bool HasTrainerConflict()
    {
        if (Trainer == null) return false;
        return Trainer.HasConflict(GetFullStartTime(), GetFullEndTime());
    }
}

public enum SessionStatus
{
    Scheduled,
    Confirmed,
    InProgress,
    Completed,
    Cancelled,
    NoShow,
    Rescheduled
}
