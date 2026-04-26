using AutoMapper;
using DoGym.Domain.Entities;
using DoGym.Application.DTOs;

namespace DoGym.Application.AutoMapper;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // Member mappings
        CreateMap<Member, MemberDTO>()
            .ForMember(dest => dest.Age, opt => opt.MapFrom(src => src.GetAge()))
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.GetFullName()))
            .ForMember(dest => dest.IsMembershipValid, opt => opt.MapFrom(src => src.IsMembershipValid()))
            .ForMember(dest => dest.DaysUntilExpiry, opt => opt.MapFrom(src => src.GetDaysUntilExpiry()));

        CreateMap<CreateMemberCommand, Member>()
            .ConstructUsing(src => new Member(
                src.FirstName,
                src.LastName,
                src.Email,
                src.PhoneNumber,
                src.DateOfBirth,
                src.Address,
                src.EmergencyContactName,
                src.EmergencyContactPhone,
                src.MembershipType,
                src.MembershipStartDate,
                src.MembershipEndDate,
                src.MedicalConditions,
                src.FitnessGoals));

        CreateMap<UpdateMemberCommand, Member>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // Trainer mappings
        CreateMap<Trainer, TrainerDTO>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.GetFullName()))
            .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => src.GetAverageRating()))
            .ForMember(dest => dest.TotalRatings, opt => opt.MapFrom(src => src.GetTotalRatings()));

        CreateMap<CreateTrainerCommand, Trainer>()
            .ConstructUsing(src => new Trainer(
                src.FirstName,
                src.LastName,
                src.Email,
                src.PhoneNumber,
                src.Specialization,
                src.Bio,
                src.HireDate,
                src.HourlyRate,
                src.Certifications,
                src.YearsOfExperience,
                src.Education,
                src.Languages));

        CreateMap<UpdateTrainerCommand, Trainer>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // GymClass mappings
        CreateMap<GymClass, GymClassDTO>()
            .ForMember(dest => dest.Duration, opt => opt.MapFrom(src => src.GetDuration()))
            .ForMember(dest => dest.Revenue, opt => opt.MapFrom(src => src.GetRevenue()))
            .ForMember(dest => dest.IsFullyBooked, opt => opt.MapFrom(src => src.IsFullyBooked()))
            .ForMember(dest => dest.AvailableSpots, opt => opt.MapFrom(src => src.GetAvailableSpots()))
            .ForMember(dest => dest.StatusDisplay, opt => opt.MapFrom(src => src.IsActive ? "Active" : "Inactive"));

        // ClassBooking mappings
        CreateMap<ClassBooking, ClassBookingDTO>()
            .ForMember(dest => dest.StatusDisplay, opt => opt.MapFrom(src => src.GetStatusDisplay()));

        // PersonalTrainingSession mappings
        CreateMap<PersonalTrainingSession, PersonalTrainingSessionDTO>()
            .ForMember(dest => dest.Duration, opt => opt.MapFrom(src => src.GetDuration()))
            .ForMember(dest => dest.StatusDisplay, opt => opt.MapFrom(src => src.GetStatusDisplay()));

        // WorkoutLog mappings
        CreateMap<WorkoutLog, WorkoutLogDTO>()
            .ForMember(dest => dest.Duration, opt => opt.MapFrom(src => src.GetDuration()))
            .ForMember(dest => dest.IntensityDisplay, opt => opt.MapFrom(src => src.GetIntensityDisplay()))
            .ForMember(dest => dest.WorkoutTypeDisplay, opt => opt.MapFrom(src => src.WorkoutType.ToString()));

        // TrainerRating mappings
        CreateMap<TrainerRating, TrainerRatingDTO>()
            .ForMember(dest => dest.RatingStars, opt => opt.MapFrom(src => new string('★', src.Rating) + new string('☆', 5 - src.Rating)))
            .ForMember(dest => dest.RatingDisplay, opt => opt.MapFrom(src => $"{src.Rating}/5"))
            .ForMember(dest => dest.IsRecent, opt => opt.MapFrom(src => src.IsRecent()))
            .ForMember(dest => dest.HasResponse, opt => opt.MapFrom(src => src.HasResponse()));

        // TrainerAvailability mappings
        CreateMap<TrainerAvailability, TrainerAvailabilityDTO>()
            .ForMember(dest => dest.Duration, opt => opt.MapFrom(src => src.GetDuration()))
            .ForMember(dest => dest.DayDisplay, opt => opt.MapFrom(src => src.DayOfWeek.ToString()))
            .ForMember(dest => dest.AvailabilityTypeDisplay, opt => opt.MapFrom(src => src.AvailabilityType.ToString()))
            .ForMember(dest => dest.NextOccurrence, opt => opt.MapFrom(src => src.GetNextOccurrence()));
    }
}
