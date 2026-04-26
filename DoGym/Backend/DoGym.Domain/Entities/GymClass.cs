namespace DoGym.Domain.Entities;

public class GymClass : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public ClassType ClassType { get; private set; }
    public int MaxCapacity { get; private set; }
    public int CurrentCapacity { get; private set; }
    public DateTime StartTime { get; private set; }
    public DateTime EndTime { get; private set; }
    public DayOfWeek DayOfWeek { get; private set; }
    public bool IsRecurring { get; private set; }
    public DateTime? RecurrenceEndDate { get; private set; }
    public decimal Price { get; private set; }
    public string Room { get; private set; } = string.Empty;
    public string Equipment { get; private set; } = string.Empty;
    public string Requirements { get; private set; } = string.Empty;
    public string ImageUrl { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public int TrainerId { get; private set; }

    // Navigation properties
    public virtual Trainer Trainer { get; private set; } = null!;
    public virtual ICollection<ClassBooking> Bookings { get; private set; } = new List<ClassBooking>();
    public virtual ICollection<ClassSchedule> Schedules { get; private set; } = new List<ClassSchedule>();

    private GymClass() { } // EF Core constructor

    public GymClass(string name, string description, ClassType classType, int maxCapacity,
        DateTime startTime, DateTime endTime, DayOfWeek dayOfWeek, bool isRecurring,
        decimal price, string room, string equipment = "", string requirements = "",
        DateTime? recurrenceEndDate = null, int trainerId = 0)
    {
        Name = name;
        Description = description;
        ClassType = classType;
        MaxCapacity = maxCapacity;
        CurrentCapacity = 0;
        StartTime = startTime;
        EndTime = endTime;
        DayOfWeek = dayOfWeek;
        IsRecurring = isRecurring;
        RecurrenceEndDate = recurrenceEndDate;
        Price = price;
        Room = room;
        Equipment = equipment;
        Requirements = requirements;
        IsActive = true;
        TrainerId = trainerId;
    }

    public void UpdateDetails(string name, string description, int maxCapacity,
        DateTime startTime, DateTime endTime, decimal price, string room,
        string equipment, string requirements)
    {
        Name = name;
        Description = description;
        MaxCapacity = maxCapacity;
        StartTime = startTime;
        EndTime = endTime;
        Price = price;
        Room = room;
        Equipment = equipment;
        Requirements = requirements;
        UpdateTimestamp();
    }

    public void UpdateImage(string imageUrl)
    {
        ImageUrl = imageUrl;
        UpdateTimestamp();
    }

    public void SetTrainer(int trainerId)
    {
        TrainerId = trainerId;
        UpdateTimestamp();
    }

    public void Activate()
    {
        IsActive = true;
        UpdateTimestamp();
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdateTimestamp();
    }

    public bool IsFullyBooked()
    {
        return CurrentCapacity >= MaxCapacity;
    }

    public bool HasAvailableSpots()
    {
        return CurrentCapacity < MaxCapacity;
    }

    public int GetAvailableSpots()
    {
        return MaxCapacity - CurrentCapacity;
    }

    public bool CanBook()
    {
        return IsActive && HasAvailableSpots() && StartTime > DateTime.UtcNow;
    }

    public void IncreaseCapacity()
    {
        if (CurrentCapacity < MaxCapacity)
        {
            CurrentCapacity++;
            UpdateTimestamp();
        }
    }

    public void DecreaseCapacity()
    {
        if (CurrentCapacity > 0)
        {
            CurrentCapacity--;
            UpdateTimestamp();
        }
    }

    public TimeSpan GetDuration()
    {
        return EndTime - StartTime;
    }

    public decimal GetRevenue()
    {
        return CurrentCapacity * Price;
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
        if (daysUntilTarget == 0 && today.TimeOfDay > StartTime.TimeOfDay)
        {
            daysUntilTarget = 7; // Next week
        }

        var nextDate = today.AddDays(daysUntilTarget);
        return nextDate.Date + StartTime.TimeOfDay;
    }

    public List<DateTime> GetUpcomingOccurrences(int count = 4)
    {
        var occurrences = new List<DateTime>();
        var nextOccurrence = GetNextOccurrence();

        for (int i = 0; i < count; i++)
        {
            if (IsRecurring && (!RecurrenceEndDate.HasValue || nextOccurrence <= RecurrenceEndDate.Value))
            {
                occurrences.Add(nextOccurrence);
                nextOccurrence = nextOccurrence.AddDays(7);
            }
            else if (!IsRecurring && i == 0)
            {
                occurrences.Add(nextOccurrence);
                break;
            }
        }

        return occurrences;
    }
}

public enum ClassType
{
    Yoga,
    Pilates,
    CrossFit,
    Spinning,
    Zumba,
    BodyPump,
    BodyCombat,
    Swimming,
    Boxing,
    MartialArts,
    Dance,
    StrengthTraining,
    Cardio,
    HIIT,
    FunctionalTraining,
    GroupFitness,
    PersonalTraining,
    SeniorFitness,
    KidsFitness,
    Prenatal,
    Rehabilitation
}
