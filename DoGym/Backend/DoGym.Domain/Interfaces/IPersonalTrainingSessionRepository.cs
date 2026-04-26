using DoGym.Domain.Entities;

namespace DoGym.Domain.Interfaces;

public interface IPersonalTrainingSessionRepository
{
    Task<PersonalTrainingSession?> GetByIdAsync(int id);
    Task<IReadOnlyList<PersonalTrainingSession>> GetAllAsync();
    Task<IReadOnlyList<PersonalTrainingSession>> GetByMemberAsync(int memberId);
    Task<IReadOnlyList<PersonalTrainingSession>> GetByTrainerAsync(int trainerId);
    Task<IReadOnlyList<PersonalTrainingSession>> GetByStatusAsync(SessionStatus status);
    Task<IReadOnlyList<PersonalTrainingSession>> GetUpcomingSessionsAsync();
    Task<IReadOnlyList<PersonalTrainingSession>> GetPastSessionsAsync();
    Task<IReadOnlyList<PersonalTrainingSession>> GetTodaySessionsAsync();
    Task<IReadOnlyList<PersonalTrainingSession>> GetThisWeekSessionsAsync();
    Task<IReadOnlyList<PersonalTrainingSession>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<IReadOnlyList<PersonalTrainingSession>> GetCancelledSessionsAsync();
    Task<IReadOnlyList<PersonalTrainingSession>> GetNoShowSessionsAsync();
    Task<IReadOnlyList<PersonalTrainingSession>> GetUnpaidSessionsAsync();
    Task<IReadOnlyList<PersonalTrainingSession>> GetCompletedSessionsAsync();
    Task<IReadOnlyList<PersonalTrainingSession>> GetSessionsByTimeSlotAsync(DateTime startTime, DateTime endTime);
    Task<PersonalTrainingSession> AddAsync(PersonalTrainingSession session);
    Task<PersonalTrainingSession> UpdateAsync(PersonalTrainingSession session);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<int> GetTotalSessionsCountAsync();
    Task<int> GetUpcomingSessionsCountAsync();
    Task<decimal> GetTotalRevenueAsync();
    Task<decimal> GetRevenueByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<IReadOnlyList<PersonalTrainingSession>> GetMostRecentSessionsAsync(int count = 10);
    Task<bool> HasTrainerConflictAsync(int trainerId, DateTime startTime, DateTime endTime, int? excludeSessionId = null);
    Task<IReadOnlyList<PersonalTrainingSession>> GetTrainerSessionsByDateAsync(int trainerId, DateTime date);
}
