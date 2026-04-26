using DoGym.Domain.Entities;
using DoGym.Domain.Interfaces;
using DoGym.Application.DTOs;
using DoGym.Application.Interfaces;
using AutoMapper;

namespace DoGym.Application.Services;

public class TrainerService : ITrainerService
{
    private readonly ITrainerRepository _trainerRepository;
    private readonly IGymClassRepository _classRepository;
    private readonly IPersonalTrainingSessionRepository _sessionRepository;
    private readonly IMapper _mapper;

    public TrainerService(
        ITrainerRepository trainerRepository,
        IGymClassRepository classRepository,
        IPersonalTrainingSessionRepository sessionRepository,
        IMapper mapper)
    {
        _trainerRepository = trainerRepository;
        _classRepository = classRepository;
        _sessionRepository = sessionRepository;
        _mapper = mapper;
    }

    public async Task<TrainerDTO?> GetTrainerByIdAsync(int id)
    {
        var trainer = await _trainerRepository.GetByIdAsync(id);
        if (trainer == null) return null;

        var dto = _mapper.Map<TrainerDTO>(trainer);
        await PopulateTrainerStatsAsync(dto, trainer);
        return dto;
    }

    public async Task<IReadOnlyList<TrainerDTO>> GetAllTrainersAsync()
    {
        var trainers = await _trainerRepository.GetAllAsync();
        var dtos = _mapper.Map<IReadOnlyList<TrainerDTO>>(trainers);
        
        foreach (var dto in dtos)
        {
            var trainer = trainers.First(t => t.Id == dto.Id);
            await PopulateTrainerStatsAsync(dto, trainer);
        }
        
        return dtos;
    }

    public async Task<IReadOnlyList<TrainerDTO>> GetActiveTrainersAsync()
    {
        var trainers = await _trainerRepository.GetActiveAsync();
        var dtos = _mapper.Map<IReadOnlyList<TrainerDTO>>(trainers);
        
        foreach (var dto in dtos)
        {
            var trainer = trainers.First(t => t.Id == dto.Id);
            await PopulateTrainerStatsAsync(dto, trainer);
        }
        
        return dtos;
    }

    public async Task<IReadOnlyList<TrainerDTO>> GetAvailableTrainersAsync()
    {
        var trainers = await _trainerRepository.GetAvailableAsync();
        var dtos = _mapper.Map<IReadOnlyList<TrainerDTO>>(trainers);
        
        foreach (var dto in dtos)
        {
            var trainer = trainers.First(t => t.Id == dto.Id);
            await PopulateTrainerStatsAsync(dto, trainer);
        }
        
        return dtos;
    }

    public async Task<IReadOnlyList<TrainerDTO>> GetTrainersBySpecializationAsync(string specialization)
    {
        var trainers = await _trainerRepository.GetBySpecializationAsync(specialization);
        var dtos = _mapper.Map<IReadOnlyList<TrainerDTO>>(trainers);
        
        foreach (var dto in dtos)
        {
            var trainer = trainers.First(t => t.Id == dto.Id);
            await PopulateTrainerStatsAsync(dto, trainer);
        }
        
        return dtos;
    }

    public async Task<IReadOnlyList<TrainerDTO>> GetTrainersByExperienceRangeAsync(int minYears, int maxYears)
    {
        var trainers = await _trainerRepository.GetByExperienceRangeAsync(minYears, maxYears);
        var dtos = _mapper.Map<IReadOnlyList<TrainerDTO>>(trainers);
        
        foreach (var dto in dtos)
        {
            var trainer = trainers.First(t => t.Id == dto.Id);
            await PopulateTrainerStatsAsync(dto, trainer);
        }
        
        return dtos;
    }

    public async Task<IReadOnlyList<TrainerDTO>> SearchTrainersAsync(string searchTerm)
    {
        var trainers = await _trainerRepository.SearchAsync(searchTerm);
        var dtos = _mapper.Map<IReadOnlyList<TrainerDTO>>(trainers);
        
        foreach (var dto in dtos)
        {
            var trainer = trainers.First(t => t.Id == dto.Id);
            await PopulateTrainerStatsAsync(dto, trainer);
        }
        
        return dtos;
    }

    public async Task<IReadOnlyList<TrainerDTO>> GetTopRatedTrainersAsync(int count = 10)
    {
        var trainers = await _trainerRepository.GetTopRatedTrainersAsync(count);
        var dtos = _mapper.Map<IReadOnlyList<TrainerDTO>>(trainers);
        
        foreach (var dto in dtos)
        {
            var trainer = trainers.First(t => t.Id == dto.Id);
            await PopulateTrainerStatsAsync(dto, trainer);
        }
        
        return dtos;
    }

    public async Task<IReadOnlyList<TrainerDTO>> GetTrainersByRatingAsync(decimal minRating)
    {
        var trainers = await _trainerRepository.GetTrainersByRatingAsync(minRating);
        var dtos = _mapper.Map<IReadOnlyList<TrainerDTO>>(trainers);
        
        foreach (var dto in dtos)
        {
            var trainer = trainers.First(t => t.Id == dto.Id);
            await PopulateTrainerStatsAsync(dto, trainer);
        }
        
        return dtos;
    }

    public async Task<TrainerDTO> CreateTrainerAsync(CreateTrainerCommand command)
    {
        var trainer = new Trainer(
            command.FirstName,
            command.LastName,
            command.Email,
            command.PhoneNumber,
            command.Specialization,
            command.Bio,
            command.HireDate,
            command.HourlyRate,
            command.Certifications,
            command.YearsOfExperience,
            command.Education,
            command.Languages
        );

        var createdTrainer = await _trainerRepository.AddAsync(trainer);
        var dto = _mapper.Map<TrainerDTO>(createdTrainer);
        await PopulateTrainerStatsAsync(dto, createdTrainer);
        
        return dto;
    }

    public async Task<TrainerDTO?> UpdateTrainerAsync(int id, UpdateTrainerCommand command)
    {
        var trainer = await _trainerRepository.GetByIdAsync(id);
        if (trainer == null) return null;

        trainer.UpdatePersonalInfo(
            command.FirstName,
            command.LastName,
            command.PhoneNumber
        );

        trainer.UpdateProfessionalInfo(
            command.Specialization,
            command.Bio,
            command.HourlyRate,
            command.Certifications,
            command.YearsOfExperience,
            command.Education,
            command.Languages
        );

        if (!string.IsNullOrEmpty(command.ProfilePicture))
        {
            trainer.UpdateProfilePicture(command.ProfilePicture);
        }

        var updatedTrainer = await _trainerRepository.UpdateAsync(trainer);
        var dto = _mapper.Map<TrainerDTO>(updatedTrainer);
        await PopulateTrainerStatsAsync(dto, updatedTrainer);
        
        return dto;
    }

    public async Task<bool> DeleteTrainerAsync(int id)
    {
        return await _trainerRepository.DeleteAsync(id);
    }

    public async Task<bool> ActivateTrainerAsync(int id)
    {
        var trainer = await _trainerRepository.GetByIdAsync(id);
        if (trainer == null) return false;

        trainer.SetAvailable();
        await _trainerRepository.UpdateAsync(trainer);
        return true;
    }

    public async Task<bool> DeactivateTrainerAsync(int id)
    {
        var trainer = await _trainerRepository.GetByIdAsync(id);
        if (trainer == null) return false;

        trainer.SetUnavailable();
        await _trainerRepository.UpdateAsync(trainer);
        return true;
    }

    public async Task<decimal> GetAverageHourlyRateAsync()
    {
        return await _trainerRepository.GetAverageHourlyRateAsync();
    }

    public async Task<int> GetTotalTrainersCountAsync()
    {
        return await _trainerRepository.GetTotalTrainersCountAsync();
    }

    public async Task<int> GetActiveTrainersCountAsync()
    {
        return await _trainerRepository.GetActiveTrainersCountAsync();
    }

    public async Task<IReadOnlyList<TrainerDTO>> GetTrainersWithMostSessionsAsync(int count = 5)
    {
        var trainers = await _trainerRepository.GetTrainersWithMostSessionsAsync(count);
        var dtos = _mapper.Map<IReadOnlyList<TrainerDTO>>(trainers);
        
        foreach (var dto in dtos)
        {
            var trainer = trainers.First(t => t.Id == dto.Id);
            await PopulateTrainerStatsAsync(dto, trainer);
        }
        
        return dtos;
    }

    public async Task<IReadOnlyList<GymClassDTO>> GetTrainerClassesAsync(int trainerId)
    {
        var classes = await _classRepository.GetByTrainerAsync(trainerId);
        return _mapper.Map<IReadOnlyList<GymClassDTO>>(classes);
    }

    public async Task<IReadOnlyList<PersonalTrainingSessionDTO>> GetTrainerSessionsAsync(int trainerId)
    {
        var sessions = await _sessionRepository.GetByTrainerAsync(trainerId);
        return _mapper.Map<IReadOnlyList<PersonalTrainingSessionDTO>>(sessions);
    }

    public async Task<IReadOnlyList<TrainerRatingDTO>> GetTrainerRatingsAsync(int trainerId)
    {
        var trainer = await _trainerRepository.GetByIdAsync(trainerId);
        if (trainer == null) return new List<TrainerRatingDTO>();

        var ratings = trainer.Ratings.Select(r => new TrainerRatingDTO
        {
            Id = r.Id,
            TrainerId = r.TrainerId,
            MemberId = r.MemberId,
            Rating = r.Rating,
            Review = r.Review,
            RatingDate = r.RatingDate,
            RatingType = r.RatingType,
            MemberName = r.Member?.GetFullName() ?? "Unknown",
            RatingStars = new string('★', r.Rating) + new string('☆', 5 - r.Rating),
            RatingDisplay = $"{r.Rating}/5",
            IsRecent = r.IsRecent(),
            HasResponse = r.HasResponse(),
            Response = r.Response,
            ResponseDate = r.ResponseDate
        }).ToList();

        return ratings.OrderByDescending(r => r.RatingDate).ToList();
    }

    public async Task<bool> IsTrainerAvailableAsync(int trainerId, DateTime startTime, DateTime endTime)
    {
        var trainer = await _trainerRepository.GetByIdAsync(trainerId);
        if (trainer == null) return false;

        return trainer.IsAvailableForTimeSlot(startTime, endTime) && !trainer.HasConflict(startTime, endTime);
    }

    public async Task<IReadOnlyList<TrainerDTO>> GetTrainersAvailableForTimeSlotAsync(DateTime startTime, DateTime endTime)
    {
        var trainers = await _trainerRepository.GetTrainersAvailableForTimeSlotAsync(startTime, endTime);
        var dtos = _mapper.Map<IReadOnlyList<TrainerDTO>>(trainers);
        
        foreach (var dto in dtos)
        {
            var trainer = trainers.First(t => t.Id == dto.Id);
            await PopulateTrainerStatsAsync(dto, trainer);
        }
        
        return dtos;
    }

    private async Task PopulateTrainerStatsAsync(TrainerDTO dto, Trainer trainer)
    {
        dto.FullName = trainer.GetFullName();
        dto.AverageRating = trainer.GetAverageRating();
        dto.TotalRatings = trainer.GetTotalRatings();

        // Get statistics in parallel for better performance
        var classesTask = _classRepository.GetByTrainerAsync(trainer.Id);
        var sessionsTask = _sessionRepository.GetByTrainerAsync(trainer.Id);

        await Task.WhenAll(classesTask, sessionsTask);

        dto.TotalClasses = classesTask.Result.Count;
        dto.TotalSessions = sessionsTask.Result.Count;
        
        // Calculate total revenue
        var classRevenue = classesTask.Result.Sum(c => c.GetRevenue());
        var sessionRevenue = sessionsTask.Result.Sum(s => s.Price);
        dto.TotalRevenue = classRevenue + sessionRevenue;
    }
}
