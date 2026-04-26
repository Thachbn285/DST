using Microsoft.EntityFrameworkCore;
using DoGym.Domain.Entities;
using DoGym.Domain.Interfaces;

namespace DoGym.Infrastructure.Repositories;

public class EfClassBookingRepository : IClassBookingRepository
{
    private readonly DoGymDbContext _context;

    public EfClassBookingRepository(DoGymDbContext context)
    {
        _context = context;
    }

    public async Task<ClassBooking?> GetByIdAsync(int id)
    {
        return await _context.ClassBookings
            .Include(cb => cb.Member)
            .Include(cb => cb.GymClass)
                .ThenInclude(gc => gc.Trainer)
            .FirstOrDefaultAsync(cb => cb.Id == id);
    }

    public async Task<IReadOnlyList<ClassBooking>> GetAllAsync()
    {
        return await _context.ClassBookings
            .Include(cb => cb.Member)
            .Include(cb => cb.GymClass)
                .ThenInclude(gc => gc.Trainer)
            .OrderByDescending(cb => cb.BookingDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<ClassBooking>> GetByMemberAsync(int memberId)
    {
        return await _context.ClassBookings
            .Where(cb => cb.MemberId == memberId)
            .Include(cb => cb.Member)
            .Include(cb => cb.GymClass)
                .ThenInclude(gc => gc.Trainer)
            .OrderByDescending(cb => cb.ClassDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<ClassBooking>> GetByGymClassAsync(int gymClassId)
    {
        return await _context.ClassBookings
            .Where(cb => cb.GymClassId == gymClassId)
            .Include(cb => cb.Member)
            .Include(cb => cb.GymClass)
                .ThenInclude(gc => gc.Trainer)
            .OrderBy(cb => cb.ClassDate)
            .ThenBy(cb => cb.BookingDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<ClassBooking>> GetByStatusAsync(BookingStatus status)
    {
        return await _context.ClassBookings
            .Where(cb => cb.Status == status)
            .Include(cb => cb.Member)
            .Include(cb => cb.GymClass)
                .ThenInclude(gc => gc.Trainer)
            .OrderByDescending(cb => cb.BookingDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<ClassBooking>> GetUpcomingBookingsAsync()
    {
        var now = DateTime.UtcNow;
        return await _context.ClassBookings
            .Where(cb => cb.ClassDate >= now && cb.Status == BookingStatus.Confirmed)
            .Include(cb => cb.Member)
            .Include(cb => cb.GymClass)
                .ThenInclude(gc => gc.Trainer)
            .OrderBy(cb => cb.ClassDate)
            .ThenBy(cb => cb.GymClass.StartTime.TimeOfDay)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<ClassBooking>> GetPastBookingsAsync()
    {
        var now = DateTime.UtcNow;
        return await _context.ClassBookings
            .Where(cb => cb.ClassDate < now)
            .Include(cb => cb.Member)
            .Include(cb => cb.GymClass)
                .ThenInclude(gc => gc.Trainer)
            .OrderByDescending(cb => cb.ClassDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<ClassBooking>> GetTodayBookingsAsync()
    {
        var today = DateTime.UtcNow.Date;
        return await _context.ClassBookings
            .Where(cb => cb.ClassDate.Date == today)
            .Include(cb => cb.Member)
            .Include(cb => cb.GymClass)
                .ThenInclude(gc => gc.Trainer)
            .OrderBy(cb => cb.ClassDate)
            .ThenBy(cb => cb.GymClass.StartTime.TimeOfDay)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<ClassBooking>> GetThisWeekBookingsAsync()
    {
        var today = DateTime.UtcNow.Date;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
        var endOfWeek = startOfWeek.AddDays(7);

        return await _context.ClassBookings
            .Where(cb => cb.ClassDate >= startOfWeek && cb.ClassDate < endOfWeek)
            .Include(cb => cb.Member)
            .Include(cb => cb.GymClass)
                .ThenInclude(gc => gc.Trainer)
            .OrderBy(cb => cb.ClassDate)
            .ThenBy(cb => cb.GymClass.StartTime.TimeOfDay)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<ClassBooking>> GetCancelledBookingsAsync()
    {
        return await _context.ClassBookings
            .Where(cb => cb.Status == BookingStatus.Cancelled)
            .Include(cb => cb.Member)
            .Include(cb => cb.GymClass)
                .ThenInclude(gc => gc.Trainer)
            .OrderByDescending(cb => cb.CancellationDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<ClassBooking>> GetNoShowBookingsAsync()
    {
        return await _context.ClassBookings
            .Where(cb => cb.Status == BookingStatus.NoShow)
            .Include(cb => cb.Member)
            .Include(cb => cb.GymClass)
                .ThenInclude(gc => gc.Trainer)
            .OrderByDescending(cb => cb.ClassDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<ClassBooking>> GetWaitingListAsync()
    {
        return await _context.ClassBookings
            .Where(cb => cb.Status == BookingStatus.WaitingList)
            .Include(cb => cb.Member)
            .Include(cb => cb.GymClass)
                .ThenInclude(gc => gc.Trainer)
            .OrderBy(cb => cb.BookingDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<ClassBooking>> GetUnpaidBookingsAsync()
    {
        return await _context.ClassBookings
            .Where(cb => !cb.IsPaid && cb.Status == BookingStatus.Confirmed)
            .Include(cb => cb.Member)
            .Include(cb => cb.GymClass)
                .ThenInclude(gc => gc.Trainer)
            .OrderBy(cb => cb.ClassDate)
            .ThenBy(cb => cb.BookingDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<ClassBooking>> GetBookingsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.ClassBookings
            .Where(cb => cb.ClassDate >= startDate && cb.ClassDate <= endDate)
            .Include(cb => cb.Member)
            .Include(cb => cb.GymClass)
                .ThenInclude(gc => gc.Trainer)
            .OrderBy(cb => cb.ClassDate)
            .ThenBy(cb => cb.GymClass.StartTime.TimeOfDay)
            .ToListAsync();
    }

    public async Task<ClassBooking> AddAsync(ClassBooking booking)
    {
        await _context.ClassBookings.AddAsync(booking);
        await _context.SaveChangesAsync();
        return booking;
    }

    public async Task<ClassBooking> UpdateAsync(ClassBooking booking)
    {
        _context.ClassBookings.Update(booking);
        await _context.SaveChangesAsync();
        return booking;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var booking = await _context.ClassBookings.FindAsync(id);
        if (booking == null) return false;

        _context.ClassBookings.Remove(booking);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.ClassBookings.AnyAsync(cb => cb.Id == id);
    }

    public async Task<int> GetTotalBookingsCountAsync()
    {
        return await _context.ClassBookings.CountAsync();
    }

    public async Task<int> GetUpcomingBookingsCountAsync()
    {
        var now = DateTime.UtcNow;
        return await _context.ClassBookings
            .CountAsync(cb => cb.ClassDate >= now && cb.Status == BookingStatus.Confirmed);
    }

    public async Task<decimal> GetTotalRevenueAsync()
    {
        return await _context.ClassBookings
            .Where(cb => cb.IsPaid && cb.Status == BookingStatus.Confirmed)
            .SumAsync(cb => cb.AmountPaid);
    }

    public async Task<decimal> GetRevenueByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.ClassBookings
            .Where(cb => cb.IsPaid && cb.Status == BookingStatus.Confirmed &&
                       cb.ClassDate >= startDate && cb.ClassDate <= endDate)
            .SumAsync(cb => cb.AmountPaid);
    }

    public async Task<IReadOnlyList<ClassBooking>> GetMostRecentBookingsAsync(int count = 10)
    {
        return await _context.ClassBookings
            .OrderByDescending(cb => cb.BookingDate)
            .Take(count)
            .Include(cb => cb.Member)
            .Include(cb => cb.GymClass)
                .ThenInclude(gc => gc.Trainer)
            .ToListAsync();
    }

    public async Task<bool> IsMemberBookedForClassAsync(int memberId, int gymClassId, DateTime classDate)
    {
        return await _context.ClassBookings
            .AnyAsync(cb => cb.MemberId == memberId && 
                           cb.GymClassId == gymClassId && 
                           cb.ClassDate.Date == classDate.Date &&
                           cb.Status != BookingStatus.Cancelled);
    }
}
