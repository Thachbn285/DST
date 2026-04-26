namespace DoGym.Domain.Entities;

public class WorkoutLog : BaseEntity
{
    public int MemberId { get; private set; }
    public DateTime WorkoutDate { get; private set; }
    public TimeSpan StartTime { get; private set; }
    public TimeSpan EndTime { get; private set; }
    public int DurationMinutes { get; private set; }
    public WorkoutType WorkoutType { get; private set; }
    public string Exercises { get; private set; } = string.Empty;
    public string Notes { get; private set; } = string.Empty;
    public decimal CaloriesBurned { get; private set; }
    public string EquipmentUsed { get; private set; } = string.Empty;
    public string FocusAreas { get; private set; } = string.Empty;
    public int IntensityLevel { get; private set; } // 1-10 scale
    public bool IsPersonalTraining { get; private set; }
    public int? TrainerId { get; private set; }

    // Navigation properties
    public virtual Member Member { get; private set; } = null!;
    public virtual Trainer? Trainer { get; private set; }

    private WorkoutLog() { } // EF Core constructor

    public WorkoutLog(int memberId, DateTime workoutDate, TimeSpan startTime, TimeSpan endTime,
        WorkoutType workoutType, string exercises = "", string notes = "", decimal caloriesBurned = 0,
        string equipmentUsed = "", string focusAreas = "", int intensityLevel = 5, bool isPersonalTraining = false)
    {
        MemberId = memberId;
        WorkoutDate = workoutDate;
        StartTime = startTime;
        EndTime = endTime;
        DurationMinutes = (int)(endTime - startTime).TotalMinutes;
        WorkoutType = workoutType;
        Exercises = exercises;
        Notes = notes;
        CaloriesBurned = caloriesBurned;
        EquipmentUsed = equipmentUsed;
        FocusAreas = focusAreas;
        IntensityLevel = intensityLevel;
        IsPersonalTraining = isPersonalTraining;
    }

    public void UpdateWorkoutDetails(TimeSpan startTime, TimeSpan endTime, string exercises,
        string notes, decimal caloriesBurned, string equipmentUsed, string focusAreas, int intensityLevel)
    {
        StartTime = startTime;
        EndTime = endTime;
        DurationMinutes = (int)(endTime - startTime).TotalMinutes;
        Exercises = exercises;
        Notes = notes;
        CaloriesBurned = caloriesBurned;
        EquipmentUsed = equipmentUsed;
        FocusAreas = focusAreas;
        IntensityLevel = intensityLevel;
        UpdateTimestamp();
    }

    public void SetTrainer(int trainerId)
    {
        TrainerId = trainerId;
        IsPersonalTraining = true;
        UpdateTimestamp();
    }

    public void RemoveTrainer()
    {
        TrainerId = null;
        IsPersonalTraining = false;
        UpdateTimestamp();
    }

    public TimeSpan GetDuration()
    {
        return EndTime - StartTime;
    }

    public DateTime GetFullStartTime()
    {
        return WorkoutDate.Date + StartTime;
    }

    public DateTime GetFullEndTime()
    {
        return WorkoutDate.Date + EndTime;
    }

    public decimal GetCaloriesPerMinute()
    {
        return DurationMinutes > 0 ? CaloriesBurned / DurationMinutes : 0;
    }

    public string GetIntensityDisplay()
    {
        return IntensityLevel switch
        {
            <= 3 => "Low",
            <= 6 => "Moderate",
            <= 8 => "High",
            _ => "Very High"
        };
    }

    public bool IsToday()
    {
        return WorkoutDate.Date == DateTime.UtcNow.Date;
    }

    public bool IsThisWeek()
    {
        var today = DateTime.UtcNow.Date;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
        var endOfWeek = startOfWeek.AddDays(7);
        return WorkoutDate >= startOfWeek && WorkoutDate < endOfWeek;
    }

    public bool IsThisMonth()
    {
        return WorkoutDate.Year == DateTime.UtcNow.Year && WorkoutDate.Month == DateTime.UtcNow.Month;
    }
}

public enum WorkoutType
{
    Cardio,
    Strength,
    Flexibility,
    HIIT,
    Yoga,
    Pilates,
    CrossFit,
    Swimming,
    Boxing,
    Functional,
    Sports,
    Other
}
