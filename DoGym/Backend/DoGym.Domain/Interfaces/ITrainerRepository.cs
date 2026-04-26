using DoGym.Domain.Entities;

namespace DoGym.Domain.Interfaces;

public interface ITrainerRepository
{
    Task<Trainer?> GetByIdAsync(int id);
    Task<Trainer?> GetByEmailAsync(string email);
    Task<IReadOnlyList<Trainer>> GetAllAsync();
    Task<IReadOnlyList<Trainer>> GetActiveAsync();
    Task<IReadOnlyList<Trainer>> GetAvailableAsync();
    Task<IReadOnlyList<Trainer>> GetBySpecializationAsync(string specialization);
    Task<IReadOnlyList<Trainer>> GetByExperienceRangeAsync(int minYears, int maxYears);
    Task<IReadOnlyList<Trainer>> SearchAsync(string searchTerm);
    Task<IReadOnlyList<Trainer>> GetTrainersAvailableForTimeSlotAsync(DateTime startTime, DateTime endTime);
    Task<IReadOnlyList<Trainer>> GetTopRatedTrainersAsync(int count = 10);
    Task<IReadOnlyList<Trainer>> GetTrainersByRatingAsync(decimal minRating);
    Task<Trainer> AddAsync(Trainer trainer);
    Task<Trainer> UpdateAsync(Trainer trainer);
    Task<bool> DeleteAsync(int id);
    Task<bool> EmailExistsAsync(string email, int? excludeId = null);
    Task<bool> ExistsAsync(int id);
    Task<int> GetTotalTrainersCountAsync();
    Task<int> GetActiveTrainersCountAsync();
    Task<decimal> GetAverageHourlyRateAsync();
    Task<IReadOnlyList<Trainer>> GetTrainersWithMostSessionsAsync(int count = 5);
}
