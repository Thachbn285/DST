using DoGym.Domain.Entities;
using DoGym.Application.DTOs;

namespace DoGym.Application.Interfaces;

public interface ITrainerService
{
    Task<TrainerDTO?> GetTrainerByIdAsync(int id);
    Task<IReadOnlyList<TrainerDTO>> GetAllTrainersAsync();
    Task<IReadOnlyList<TrainerDTO>> GetActiveTrainersAsync();
    Task<IReadOnlyList<TrainerDTO>> GetAvailableTrainersAsync();
    Task<IReadOnlyList<TrainerDTO>> GetTrainersBySpecializationAsync(string specialization);
    Task<IReadOnlyList<TrainerDTO>> GetTrainersByExperienceRangeAsync(int minYears, int maxYears);
    Task<IReadOnlyList<TrainerDTO>> SearchTrainersAsync(string searchTerm);
    Task<IReadOnlyList<TrainerDTO>> GetTopRatedTrainersAsync(int count = 10);
    Task<IReadOnlyList<TrainerDTO>> GetTrainersByRatingAsync(decimal minRating);
    Task<TrainerDTO> CreateTrainerAsync(CreateTrainerCommand command);
    Task<TrainerDTO?> UpdateTrainerAsync(int id, UpdateTrainerCommand command);
    Task<bool> DeleteTrainerAsync(int id);
    Task<bool> ActivateTrainerAsync(int id);
    Task<bool> DeactivateTrainerAsync(int id);
    Task<decimal> GetAverageHourlyRateAsync();
    Task<int> GetTotalTrainersCountAsync();
    Task<int> GetActiveTrainersCountAsync();
    Task<IReadOnlyList<TrainerDTO>> GetTrainersWithMostSessionsAsync(int count = 5);
    Task<IReadOnlyList<GymClassDTO>> GetTrainerClassesAsync(int trainerId);
    Task<IReadOnlyList<PersonalTrainingSessionDTO>> GetTrainerSessionsAsync(int trainerId);
    Task<IReadOnlyList<TrainerRatingDTO>> GetTrainerRatingsAsync(int trainerId);
    Task<bool> IsTrainerAvailableAsync(int trainerId, DateTime startTime, DateTime endTime);
    Task<IReadOnlyList<TrainerDTO>> GetTrainersAvailableForTimeSlotAsync(DateTime startTime, DateTime endTime);
}
