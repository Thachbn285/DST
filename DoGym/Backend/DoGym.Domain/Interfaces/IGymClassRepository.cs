using DoGym.Domain.Entities;

namespace DoGym.Domain.Interfaces;

public interface IGymClassRepository
{
    Task<GymClass?> GetByIdAsync(int id);
    Task<IReadOnlyList<GymClass>> GetAllAsync();
    Task<IReadOnlyList<GymClass>> GetActiveAsync();
    Task<IReadOnlyList<GymClass>> GetByTypeAsync(ClassType classType);
    Task<IReadOnlyList<GymClass>> GetByTrainerAsync(int trainerId);
    Task<IReadOnlyList<GymClass>> GetByDayOfWeekAsync(DayOfWeek dayOfWeek);
    Task<IReadOnlyList<GymClass>> GetUpcomingClassesAsync();
    Task<IReadOnlyList<GymClass>> GetClassesTodayAsync();
    Task<IReadOnlyList<GymClass>> GetClassesThisWeekAsync();
    Task<IReadOnlyList<GymClass>> GetAvailableClassesAsync();
    Task<IReadOnlyList<GymClass>> GetFullyBookedClassesAsync();
    Task<IReadOnlyList<GymClass>> SearchAsync(string searchTerm);
    Task<IReadOnlyList<GymClass>> GetClassesByPriceRangeAsync(decimal minPrice, decimal maxPrice);
    Task<IReadOnlyList<GymClass>> GetClassesByTimeRangeAsync(TimeSpan startTime, TimeSpan endTime);
    Task<GymClass> AddAsync(GymClass gymClass);
    Task<GymClass> UpdateAsync(GymClass gymClass);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<int> GetTotalClassesCountAsync();
    Task<int> GetActiveClassesCountAsync();
    Task<decimal> GetTotalRevenueAsync();
    Task<IReadOnlyList<GymClass>> GetMostPopularClassesAsync(int count = 10);
    Task<IReadOnlyList<GymClass>> GetClassesWithHighestRevenueAsync(int count = 10);
}
