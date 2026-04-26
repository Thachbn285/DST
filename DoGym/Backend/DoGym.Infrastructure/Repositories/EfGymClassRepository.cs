using Microsoft.EntityFrameworkCore;
using DoGym.Domain.Entities;
using DoGym.Domain.Interfaces;

namespace DoGym.Infrastructure.Repositories;

public class EfGymClassRepository : IGymClassRepository
{
    private readonly DoGymDbContext _context;

    public EfGymClassRepository(DoGymDbContext context)
    {
        _context = context;
    }

    public async Task<GymClass?> GetByIdAsync(int id)
    {
        return await _context.GymClasses
            .Include(gc => gc.Trainer)
            .Include(gc => gc.Bookings)
            .FirstOrDefaultAsync(gc => gc.Id == id);
    }

    public async Task<IReadOnlyList<GymClass>> GetAllAsync()
    {
        return await _context.GymClasses
            .Include(gc => gc.Trainer)
            .Include(gc => gc.Bookings)
            .OrderBy(gc => gc.StartTime)
            .ThenBy(gc => gc.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<GymClass>> GetActiveAsync()
    {
        return await _context.GymClasses
            .Where(gc => gc.IsActive)
            .Include(gc => gc.Trainer)
            .Include(gc => gc.Bookings)
            .OrderBy(gc => gc.StartTime)
            .ThenBy(gc => gc.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<GymClass>> GetByTypeAsync(ClassType classType)
    {
        return await _context.GymClasses
            .Where(gc => gc.ClassType == classType && gc.IsActive)
            .Include(gc => gc.Trainer)
            .Include(gc => gc.Bookings)
            .OrderBy(gc => gc.StartTime)
            .ThenBy(gc => gc.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<GymClass>> GetByTrainerAsync(int trainerId)
    {
        return await _context.GymClasses
            .Where(gc => gc.TrainerId == trainerId && gc.IsActive)
            .Include(gc => gc.Trainer)
            .Include(gc => gc.Bookings)
            .OrderBy(gc => gc.StartTime)
            .ThenBy(gc => gc.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<GymClass>> GetByDayOfWeekAsync(DayOfWeek dayOfWeek)
    {
        return await _context.GymClasses
            .Where(gc => gc.DayOfWeek == dayOfWeek && gc.IsActive)
            .Include(gc => gc.Trainer)
            .Include(gc => gc.Bookings)
            .OrderBy(gc => gc.StartTime)
            .ThenBy(gc => gc.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<GymClass>> GetUpcomingClassesAsync()
    {
        var now = DateTime.UtcNow;
        var today = now.Date;
        var currentTime = now.TimeOfDay;

        return await _context.GymClasses
            .Where(gc => gc.IsActive && 
                       gc.StartTime > today ||
                       (gc.StartTime.Date == today && gc.StartTime.TimeOfDay > currentTime))
            .Include(gc => gc.Trainer)
            .Include(gc => gc.Bookings)
            .OrderBy(gc => gc.StartTime)
            .ThenBy(gc => gc.StartTime.TimeOfDay)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<GymClass>> GetClassesTodayAsync()
    {
        var today = DateTime.UtcNow.Date;

        return await _context.GymClasses
            .Where(gc => gc.IsActive && gc.StartTime.Date == today)
            .Include(gc => gc.Trainer)
            .Include(gc => gc.Bookings)
            .OrderBy(gc => gc.StartTime)
            .ThenBy(gc => gc.StartTime.TimeOfDay)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<GymClass>> GetClassesThisWeekAsync()
    {
        var today = DateTime.UtcNow.Date;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
        var endOfWeek = startOfWeek.AddDays(7);

        return await _context.GymClasses
            .Where(gc => gc.IsActive && gc.StartTime >= startOfWeek && gc.StartTime < endOfWeek)
            .Include(gc => gc.Trainer)
            .Include(gc => gc.Bookings)
            .OrderBy(gc => gc.StartTime)
            .ThenBy(gc => gc.StartTime.TimeOfDay)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<GymClass>> GetAvailableClassesAsync()
    {
        return await _context.GymClasses
            .Where(gc => gc.IsActive && gc.HasAvailableSpots())
            .Include(gc => gc.Trainer)
            .Include(gc => gc.Bookings)
            .OrderBy(gc => gc.StartTime)
            .ThenBy(gc => gc.StartTime.TimeOfDay)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<GymClass>> GetFullyBookedClassesAsync()
    {
        return await _context.GymClasses
            .Where(gc => gc.IsActive && gc.IsFullyBooked())
            .Include(gc => gc.Trainer)
            .Include(gc => gc.Bookings)
            .OrderBy(gc => gc.StartTime)
            .ThenBy(gc => gc.StartTime.TimeOfDay)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<GymClass>> SearchAsync(string searchTerm)
    {
        return await _context.GymClasses
            .Where(gc => gc.Name.Contains(searchTerm) ||
                       gc.Description.Contains(searchTerm) ||
                       gc.Room.Contains(searchTerm))
            .Include(gc => gc.Trainer)
            .Include(gc => gc.Bookings)
            .OrderBy(gc => gc.StartTime)
            .ThenBy(gc => gc.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<GymClass>> GetClassesByPriceRangeAsync(decimal minPrice, decimal maxPrice)
    {
        return await _context.GymClasses
            .Where(gc => gc.Price >= minPrice && gc.Price <= maxPrice && gc.IsActive)
            .Include(gc => gc.Trainer)
            .Include(gc => gc.Bookings)
            .OrderBy(gc => gc.Price)
            .ThenBy(gc => gc.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<GymClass>> GetClassesByTimeRangeAsync(TimeSpan startTime, TimeSpan endTime)
    {
        return await _context.GymClasses
            .Where(gc => gc.StartTime.TimeOfDay >= startTime && gc.EndTime.TimeOfDay <= endTime && gc.IsActive)
            .Include(gc => gc.Trainer)
            .Include(gc => gc.Bookings)
            .OrderBy(gc => gc.StartTime.TimeOfDay)
            .ThenBy(gc => gc.Name)
            .ToListAsync();
    }

    public async Task<GymClass> AddAsync(GymClass gymClass)
    {
        await _context.GymClasses.AddAsync(gymClass);
        await _context.SaveChangesAsync();
        return gymClass;
    }

    public async Task<GymClass> UpdateAsync(GymClass gymClass)
    {
        _context.GymClasses.Update(gymClass);
        await _context.SaveChangesAsync();
        return gymClass;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var gymClass = await _context.GymClasses.FindAsync(id);
        if (gymClass == null) return false;

        _context.GymClasses.Remove(gymClass);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.GymClasses.AnyAsync(gc => gc.Id == id);
    }

    public async Task<int> GetTotalClassesCountAsync()
    {
        return await _context.GymClasses.CountAsync();
    }

    public async Task<int> GetActiveClassesCountAsync()
    {
        return await _context.GymClasses.CountAsync(gc => gc.IsActive);
    }

    public async Task<decimal> GetTotalRevenueAsync()
    {
        return await _context.GymClasses
            .Where(gc => gc.IsActive)
            .SumAsync(gc => gc.GetRevenue());
    }

    public async Task<IReadOnlyList<GymClass>> GetMostPopularClassesAsync(int count = 10)
    {
        return await _context.GymClasses
            .Where(gc => gc.IsActive)
            .OrderByDescending(gc => gc.Bookings.Count)
            .Take(count)
            .Include(gc => gc.Trainer)
            .Include(gc => gc.Bookings)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<GymClass>> GetClassesWithHighestRevenueAsync(int count = 10)
    {
        return await _context.GymClasses
            .Where(gc => gc.IsActive)
            .OrderByDescending(gc => gc.GetRevenue())
            .Take(count)
            .Include(gc => gc.Trainer)
            .Include(gc => gc.Bookings)
            .ToListAsync();
    }
}
