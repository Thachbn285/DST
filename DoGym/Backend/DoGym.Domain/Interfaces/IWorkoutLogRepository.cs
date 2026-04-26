using DoGym.Domain.Entities;

namespace DoGym.Domain.Interfaces;

public interface IWorkoutLogRepository
{
    Task<WorkoutLog?> GetByIdAsync(int id);
    Task<IReadOnlyList<WorkoutLog>> GetAllAsync();
    Task<IReadOnlyList<WorkoutLog>> GetByMemberAsync(int memberId);
    Task<IReadOnlyList<WorkoutLog>> GetByTrainerAsync(int trainerId);
    Task<IReadOnlyList<WorkoutLog>> GetByWorkoutTypeAsync(WorkoutType workoutType);
    Task<IReadOnlyList<WorkoutLog>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<IReadOnlyList<WorkoutLog>> GetTodayWorkoutsAsync();
    Task<IReadOnlyList<WorkoutLog>> GetThisWeekWorkoutsAsync();
    Task<IReadOnlyList<WorkoutLog>> GetThisMonthWorkoutsAsync();
    Task<IReadOnlyList<WorkoutLog>> GetPersonalTrainingWorkoutsAsync();
    Task<IReadOnlyList<WorkoutLog>> GetRecentWorkoutsAsync(int count = 10);
    Task<IReadOnlyList<WorkoutLog>> GetWorkoutsByIntensityAsync(int intensityLevel);
    Task<IReadOnlyList<WorkoutLog>> GetWorkoutsByDurationRangeAsync(int minMinutes, int maxMinutes);
    Task<IReadOnlyList<WorkoutLog>> GetWorkoutsByCaloriesRangeAsync(decimal minCalories, decimal maxCalories);
    Task<WorkoutLog> AddAsync(WorkoutLog workoutLog);
    Task<WorkoutLog> UpdateAsync(WorkoutLog workoutLog);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<int> GetTotalWorkoutsCountAsync();
    Task<int> GetTodayWorkoutsCountAsync();
    Task<decimal> GetTotalCaloriesBurnedAsync();
    Task<decimal> GetCaloriesBurnedByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<TimeSpan> GetTotalWorkoutTimeAsync();
    Task<TimeSpan> GetWorkoutTimeByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<decimal> GetAverageWorkoutDurationAsync();
    Task<decimal> GetAverageCaloriesPerWorkoutAsync();
    Task<IReadOnlyList<WorkoutLog>> GetMemberWorkoutHistoryAsync(int memberId, int count = 20);
}
