using Microsoft.EntityFrameworkCore;
using DoGym.Domain.Entities;
using DoGym.Domain.Interfaces;

namespace DoGym.Infrastructure.Repositories;

public class EfPersonalTrainingSessionRepository : IPersonalTrainingSessionRepository
{
    private readonly DoGymDbContext _context;

    public EfPersonalTrainingSessionRepository(DoGymDbContext context)
    {
        _context = context;
    }

    public async Task<PersonalTrainingSession?> GetByIdAsync(int id)
    {
        return await _context.PersonalTrainingSessions
            .Include(pts => pts.Member)
            .Include(pts => pts.Trainer)
            .FirstOrDefaultAsync(pts => pts.Id == id);
    }

    public async Task<IReadOnlyList<PersonalTrainingSession>> GetAllAsync()
    {
        return await _context.PersonalTrainingSessions
            .Include(pts => pts.Member)
            .Include(pts => pts.Trainer)
            .OrderByDescending(pts => pts.ScheduledDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PersonalTrainingSession>> GetByMemberAsync(int memberId)
    {
        return await _context.PersonalTrainingSessions
            .Where(pts => pts.MemberId == memberId)
            .Include(pts => pts.Member)
            .Include(pts => pts.Trainer)
            .OrderByDescending(pts => pts.ScheduledDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PersonalTrainingSession>> GetByTrainerAsync(int trainerId)
    {
        return await _context.PersonalTrainingSessions
            .Where(pts => pts.TrainerId == trainerId)
            .Include(pts => pts.Member)
            .Include(pts => pts.Trainer)
            .OrderByDescending(pts => pts.ScheduledDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PersonalTrainingSession>> GetByStatusAsync(SessionStatus status)
    {
        return await _context.PersonalTrainingSessions
            .Where(pts => pts.Status == status)
            .Include(pts => pts.Member)
            .Include(pts => pts.Trainer)
            .OrderByDescending(pts => pts.ScheduledDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PersonalTrainingSession>> GetUpcomingSessionsAsync()
    {
        var now = DateTime.UtcNow;
        return await _context.PersonalTrainingSessions
            .Where(pts => pts.ScheduledDate >= now && pts.Status == SessionStatus.Scheduled)
            .Include(pts => pts.Member)
            .Include(pts => pts.Trainer)
            .OrderBy(pts => pts.ScheduledDate)
            .ThenBy(pts => pts.StartTime)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PersonalTrainingSession>> GetPastSessionsAsync()
    {
        var now = DateTime.UtcNow;
        return await _context.PersonalTrainingSessions
            .Where(pts => pts.ScheduledDate < now)
            .Include(pts => pts.Member)
            .Include(pts => pts.Trainer)
            .OrderByDescending(pts => pts.ScheduledDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PersonalTrainingSession>> GetTodaySessionsAsync()
    {
        var today = DateTime.UtcNow.Date;
        return await _context.PersonalTrainingSessions
            .Where(pts => pts.ScheduledDate.Date == today)
            .Include(pts => pts.Member)
            .Include(pts => pts.Trainer)
            .OrderBy(pts => pts.StartTime)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PersonalTrainingSession>> GetThisWeekSessionsAsync()
    {
        var today = DateTime.UtcNow.Date;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
        var endOfWeek = startOfWeek.AddDays(7);

        return await _context.PersonalTrainingSessions
            .Where(pts => pts.ScheduledDate >= startOfWeek && pts.ScheduledDate < endOfWeek)
            .Include(pts => pts.Member)
            .Include(pts => pts.Trainer)
            .OrderBy(pts => pts.ScheduledDate)
            .ThenBy(pts => pts.StartTime)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PersonalTrainingSession>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.PersonalTrainingSessions
            .Where(pts => pts.ScheduledDate >= startDate && pts.ScheduledDate <= endDate)
            .Include(pts => pts.Member)
            .Include(pts => pts.Trainer)
            .OrderBy(pts => pts.ScheduledDate)
            .ThenBy(pts => pts.StartTime)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PersonalTrainingSession>> GetCancelledSessionsAsync()
    {
        return await _context.PersonalTrainingSessions
            .Where(pts => pts.Status == SessionStatus.Cancelled)
            .Include(pts => pts.Member)
            .Include(pts => pts.Trainer)
            .OrderByDescending(pts => pts.CancellationDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PersonalTrainingSession>> GetNoShowSessionsAsync()
    {
        return await _context.PersonalTrainingSessions
            .Where(pts => pts.Status == SessionStatus.NoShow)
            .Include(pts => pts.Member)
            .Include(pts => pts.Trainer)
            .OrderByDescending(pts => pts.ScheduledDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PersonalTrainingSession>> GetUnpaidSessionsAsync()
    {
        return await _context.PersonalTrainingSessions
            .Where(pts => !pts.IsPaid && pts.Status == SessionStatus.Scheduled)
            .Include(pts => pts.Member)
            .Include(pts => pts.Trainer)
            .OrderBy(pts => pts.ScheduledDate)
            .ThenBy(pts => pts.StartTime)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PersonalTrainingSession>> GetCompletedSessionsAsync()
    {
        return await _context.PersonalTrainingSessions
            .Where(pts => pts.Status == SessionStatus.Completed)
            .Include(pts => pts.Member)
            .Include(pts => pts.Trainer)
            .OrderByDescending(pts => pts.ScheduledDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PersonalTrainingSession>> GetSessionsByTimeSlotAsync(DateTime startTime, DateTime endTime)
    {
        return await _context.PersonalTrainingSessions
            .Where(pts => pts.ScheduledDate >= startTime.Date && 
                        pts.ScheduledDate <= endTime.Date &&
                        pts.StartTime >= startTime.TimeOfDay && 
                        pts.EndTime <= endTime.TimeOfDay)
            .Include(pts => pts.Member)
            .Include(pts => pts.Trainer)
            .OrderBy(pts => pts.ScheduledDate)
            .ThenBy(pts => pts.StartTime)
            .ToListAsync();
    }

    public async Task<PersonalTrainingSession> AddAsync(PersonalTrainingSession session)
    {
        await _context.PersonalTrainingSessions.AddAsync(session);
        await _context.SaveChangesAsync();
        return session;
    }

    public async Task<PersonalTrainingSession> UpdateAsync(PersonalTrainingSession session)
    {
        _context.PersonalTrainingSessions.Update(session);
        await _context.SaveChangesAsync();
        return session;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var session = await _context.PersonalTrainingSessions.FindAsync(id);
        if (session == null) return false;

        _context.PersonalTrainingSessions.Remove(session);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.PersonalTrainingSessions.AnyAsync(pts => pts.Id == id);
    }

    public async Task<int> GetTotalSessionsCountAsync()
    {
        return await _context.PersonalTrainingSessions.CountAsync();
    }

    public async Task<int> GetUpcomingSessionsCountAsync()
    {
        var now = DateTime.UtcNow;
        return await _context.PersonalTrainingSessions
            .CountAsync(pts => pts.ScheduledDate >= now && pts.Status == SessionStatus.Scheduled);
    }

    public async Task<decimal> GetTotalRevenueAsync()
    {
        return await _context.PersonalTrainingSessions
            .Where(pts => pts.IsPaid && pts.Status == SessionStatus.Completed)
            .SumAsync(pts => pts.Price);
    }

    public async Task<decimal> GetRevenueByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.PersonalTrainingSessions
            .Where(pts => pts.IsPaid && 
                        pts.Status == SessionStatus.Completed &&
                        pts.ScheduledDate >= startDate && 
                        pts.ScheduledDate <= endDate)
            .SumAsync(pts => pts.Price);
    }

    public async Task<IReadOnlyList<PersonalTrainingSession>> GetMostRecentSessionsAsync(int count = 10)
    {
        return await _context.PersonalTrainingSessions
            .OrderByDescending(pts => pts.ScheduledDate)
            .Take(count)
            .Include(pts => pts.Member)
            .Include(pts => pts.Trainer)
            .ToListAsync();
    }

    public async Task<bool> HasTrainerConflictAsync(int trainerId, DateTime startTime, DateTime endTime, int? excludeSessionId = null)
    {
        var query = _context.PersonalTrainingSessions
            .Where(pts => pts.TrainerId == trainerId &&
                        pts.Status == SessionStatus.Scheduled &&
                        pts.ScheduledDate.Date == startTime.Date &&
                        ((pts.StartTime <= startTime.TimeOfDay && pts.EndTime > startTime.TimeOfDay) ||
                         (pts.StartTime < endTime.TimeOfDay && pts.EndTime >= endTime.TimeOfDay) ||
                         (pts.StartTime >= startTime.TimeOfDay && pts.EndTime <= endTime.TimeOfDay)));

        if (excludeSessionId.HasValue)
            query = query.Where(pts => pts.Id != excludeSessionId.Value);

        return await query.AnyAsync();
    }

    public async Task<IReadOnlyList<PersonalTrainingSession>> GetTrainerSessionsByDateAsync(int trainerId, DateTime date)
    {
        return await _context.PersonalTrainingSessions
            .Where(pts => pts.TrainerId == trainerId && pts.ScheduledDate.Date == date)
            .Include(pts => pts.Member)
            .Include(pts => pts.Trainer)
            .OrderBy(pts => pts.StartTime)
            .ToListAsync();
    }
}
