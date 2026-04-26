using Microsoft.EntityFrameworkCore;
using DoGym.Domain.Entities;
using DoGym.Domain.Interfaces;

namespace DoGym.Infrastructure.Repositories;

public class EfWorkoutLogRepository : IWorkoutLogRepository
{
    private readonly DoGymDbContext _context;

    public EfWorkoutLogRepository(DoGymDbContext context)
    {
        _context = context;
    }

    public async Task<WorkoutLog?> GetByIdAsync(int id)
    {
        return await _context.WorkoutLogs
            .Include(wl => wl.Member)
            .Include(wl => wl.Trainer)
            .FirstOrDefaultAsync(wl => wl.Id == id);
    }

    public async Task<IReadOnlyList<WorkoutLog>> GetAllAsync()
    {
        return await _context.WorkoutLogs
            .Include(wl => wl.Member)
            .Include(wl => wl.Trainer)
            .OrderByDescending(wl => wl.WorkoutDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<WorkoutLog>> GetByMemberAsync(int memberId)
    {
        return await _context.WorkoutLogs
            .Where(wl => wl.MemberId == memberId)
            .Include(wl => wl.Member)
            .Include(wl => wl.Trainer)
            .OrderByDescending(wl => wl.WorkoutDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<WorkoutLog>> GetByTrainerAsync(int trainerId)
    {
        return await _context.WorkoutLogs
            .Where(wl => wl.TrainerId == trainerId)
            .Include(wl => wl.Member)
            .Include(wl => wl.Trainer)
            .OrderByDescending(wl => wl.WorkoutDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<WorkoutLog>> GetByWorkoutTypeAsync(WorkoutType workoutType)
    {
        return await _context.WorkoutLogs
            .Where(wl => wl.WorkoutType == workoutType)
            .Include(wl => wl.Member)
            .Include(wl => wl.Trainer)
            .OrderByDescending(wl => wl.WorkoutDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<WorkoutLog>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.WorkoutLogs
            .Where(wl => wl.WorkoutDate >= startDate && wl.WorkoutDate <= endDate)
            .Include(wl => wl.Member)
            .Include(wl => wl.Trainer)
            .OrderByDescending(wl => wl.WorkoutDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<WorkoutLog>> GetTodayWorkoutsAsync()
    {
        var today = DateTime.UtcNow.Date;
        return await _context.WorkoutLogs
            .Where(wl => wl.WorkoutDate.Date == today)
            .Include(wl => wl.Member)
            .Include(wl => wl.Trainer)
            .OrderByDescending(wl => wl.WorkoutDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<WorkoutLog>> GetThisWeekWorkoutsAsync()
    {
        var today = DateTime.UtcNow.Date;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
        var endOfWeek = startOfWeek.AddDays(7);

        return await _context.WorkoutLogs
            .Where(wl => wl.WorkoutDate >= startOfWeek && wl.WorkoutDate < endOfWeek)
            .Include(wl => wl.Member)
            .Include(wl => wl.Trainer)
            .OrderByDescending(wl => wl.WorkoutDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<WorkoutLog>> GetThisMonthWorkoutsAsync()
    {
        var today = DateTime.UtcNow.Date;
        var startOfMonth = new DateTime(today.Year, today.Month, 1);
        var endOfMonth = startOfMonth.AddMonths(1);

        return await _context.WorkoutLogs
            .Where(wl => wl.WorkoutDate >= startOfMonth && wl.WorkoutDate < endOfMonth)
            .Include(wl => wl.Member)
            .Include(wl => wl.Trainer)
            .OrderByDescending(wl => wl.WorkoutDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<WorkoutLog>> GetPersonalTrainingWorkoutsAsync()
    {
        return await _context.WorkoutLogs
            .Where(wl => wl.IsPersonalTraining)
            .Include(wl => wl.Member)
            .Include(wl => wl.Trainer)
            .OrderByDescending(wl => wl.WorkoutDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<WorkoutLog>> GetRecentWorkoutsAsync(int count = 10)
    {
        return await _context.WorkoutLogs
            .OrderByDescending(wl => wl.WorkoutDate)
            .Take(count)
            .Include(wl => wl.Member)
            .Include(wl => wl.Trainer)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<WorkoutLog>> GetWorkoutsByIntensityAsync(int intensityLevel)
    {
        return await _context.WorkoutLogs
            .Where(wl => wl.IntensityLevel == intensityLevel)
            .Include(wl => wl.Member)
            .Include(wl => wl.Trainer)
            .OrderByDescending(wl => wl.WorkoutDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<WorkoutLog>> GetWorkoutsByDurationRangeAsync(int minMinutes, int maxMinutes)
    {
        return await _context.WorkoutLogs
            .Where(wl => wl.DurationMinutes >= minMinutes && wl.DurationMinutes <= maxMinutes)
            .Include(wl => wl.Member)
            .Include(wl => wl.Trainer)
            .OrderByDescending(wl => wl.WorkoutDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<WorkoutLog>> GetWorkoutsByCaloriesRangeAsync(decimal minCalories, decimal maxCalories)
    {
        return await _context.WorkoutLogs
            .Where(wl => wl.CaloriesBurned >= minCalories && wl.CaloriesBurned <= maxCalories)
            .Include(wl => wl.Member)
            .Include(wl => wl.Trainer)
            .OrderByDescending(wl => wl.WorkoutDate)
            .ToListAsync();
    }

    public async Task<WorkoutLog> AddAsync(WorkoutLog workoutLog)
    {
        await _context.WorkoutLogs.AddAsync(workoutLog);
        await _context.SaveChangesAsync();
        return workoutLog;
    }

    public async Task<WorkoutLog> UpdateAsync(WorkoutLog workoutLog)
    {
        _context.WorkoutLogs.Update(workoutLog);
        await _context.SaveChangesAsync();
        return workoutLog;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var workoutLog = await _context.WorkoutLogs.FindAsync(id);
        if (workoutLog == null) return false;

        _context.WorkoutLogs.Remove(workoutLog);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.WorkoutLogs.AnyAsync(wl => wl.Id == id);
    }

    public async Task<int> GetTotalWorkoutsCountAsync()
    {
        return await _context.WorkoutLogs.CountAsync();
    }

    public async Task<int> GetTodayWorkoutsCountAsync()
    {
        var today = DateTime.UtcNow.Date;
        return await _context.WorkoutLogs
            .CountAsync(wl => wl.WorkoutDate.Date == today);
    }

    public async Task<decimal> GetTotalCaloriesBurnedAsync()
    {
        return await _context.WorkoutLogs.SumAsync(wl => wl.CaloriesBurned);
    }

    public async Task<decimal> GetCaloriesBurnedByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.WorkoutLogs
            .Where(wl => wl.WorkoutDate >= startDate && wl.WorkoutDate <= endDate)
            .SumAsync(wl => wl.CaloriesBurned);
    }

    public async Task<TimeSpan> GetTotalWorkoutTimeAsync()
    {
        var totalMinutes = await _context.WorkoutLogs.SumAsync(wl => wl.DurationMinutes);
        return TimeSpan.FromMinutes(totalMinutes);
    }

    public async Task<TimeSpan> GetWorkoutTimeByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var totalMinutes = await _context.WorkoutLogs
            .Where(wl => wl.WorkoutDate >= startDate && wl.WorkoutDate <= endDate)
            .SumAsync(wl => wl.DurationMinutes);
        return TimeSpan.FromMinutes(totalMinutes);
    }

    public async Task<decimal> GetAverageWorkoutDurationAsync()
    {
        return await _context.WorkoutLogs.AverageAsync(wl => wl.DurationMinutes);
    }

    public async Task<decimal> GetAverageCaloriesPerWorkoutAsync()
    {
        return await _context.WorkoutLogs.AverageAsync(wl => wl.CaloriesBurned);
    }

    public async Task<IReadOnlyList<WorkoutLog>> GetMemberWorkoutHistoryAsync(int memberId, int count = 20)
    {
        return await _context.WorkoutLogs
            .Where(wl => wl.MemberId == memberId)
            .OrderByDescending(wl => wl.WorkoutDate)
            .Take(count)
            .Include(wl => wl.Member)
            .Include(wl => wl.Trainer)
            .ToListAsync();
    }
}
