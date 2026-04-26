using DoGym.Domain.Entities;

namespace DoGym.Domain.Interfaces;

public interface IClassBookingRepository
{
    Task<ClassBooking?> GetByIdAsync(int id);
    Task<IReadOnlyList<ClassBooking>> GetAllAsync();
    Task<IReadOnlyList<ClassBooking>> GetByMemberAsync(int memberId);
    Task<IReadOnlyList<ClassBooking>> GetByGymClassAsync(int gymClassId);
    Task<IReadOnlyList<ClassBooking>> GetByStatusAsync(BookingStatus status);
    Task<IReadOnlyList<ClassBooking>> GetUpcomingBookingsAsync();
    Task<IReadOnlyList<ClassBooking>> GetPastBookingsAsync();
    Task<IReadOnlyList<ClassBooking>> GetTodayBookingsAsync();
    Task<IReadOnlyList<ClassBooking>> GetThisWeekBookingsAsync();
    Task<IReadOnlyList<ClassBooking>> GetCancelledBookingsAsync();
    Task<IReadOnlyList<ClassBooking>> GetNoShowBookingsAsync();
    Task<IReadOnlyList<ClassBooking>> GetWaitingListAsync();
    Task<IReadOnlyList<ClassBooking>> GetUnpaidBookingsAsync();
    Task<IReadOnlyList<ClassBooking>> GetBookingsByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<ClassBooking> AddAsync(ClassBooking booking);
    Task<ClassBooking> UpdateAsync(ClassBooking booking);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<int> GetTotalBookingsCountAsync();
    Task<int> GetUpcomingBookingsCountAsync();
    Task<decimal> GetTotalRevenueAsync();
    Task<decimal> GetRevenueByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<IReadOnlyList<ClassBooking>> GetMostRecentBookingsAsync(int count = 10);
    Task<bool> IsMemberBookedForClassAsync(int memberId, int gymClassId, DateTime classDate);
}
