using DoGym.Domain.Entities;
using DoGym.Domain.Interfaces;
using DoGym.Application.DTOs;
using DoGym.Application.Interfaces;
using AutoMapper;

namespace DoGym.Application.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;
    private readonly IClassBookingRepository _classBookingRepository;
    private readonly IPersonalTrainingSessionRepository _sessionRepository;
    private readonly IWorkoutLogRepository _workoutLogRepository;
    private readonly IMapper _mapper;

    public MemberService(
        IMemberRepository memberRepository,
        IClassBookingRepository classBookingRepository,
        IPersonalTrainingSessionRepository sessionRepository,
        IWorkoutLogRepository workoutLogRepository,
        IMapper mapper)
    {
        _memberRepository = memberRepository;
        _classBookingRepository = classBookingRepository;
        _sessionRepository = sessionRepository;
        _workoutLogRepository = workoutLogRepository;
        _mapper = mapper;
    }

    public async Task<MemberDTO?> GetMemberByIdAsync(int id)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        if (member == null) return null;

        var dto = _mapper.Map<MemberDTO>(member);
        await PopulateMemberStatsAsync(dto, member);
        return dto;
    }

    public async Task<IReadOnlyList<MemberDTO>> GetAllMembersAsync()
    {
        var members = await _memberRepository.GetAllAsync();
        var dtos = _mapper.Map<IReadOnlyList<MemberDTO>>(members);
        
        foreach (var dto in dtos)
        {
            var member = members.First(m => m.Id == dto.Id);
            await PopulateMemberStatsAsync(dto, member);
        }
        
        return dtos;
    }

    public async Task<IReadOnlyList<MemberDTO>> GetActiveMembersAsync()
    {
        var members = await _memberRepository.GetActiveAsync();
        var dtos = _mapper.Map<IReadOnlyList<MemberDTO>>(members);
        
        foreach (var dto in dtos)
        {
            var member = members.First(m => m.Id == dto.Id);
            await PopulateMemberStatsAsync(dto, member);
        }
        
        return dtos;
    }

    public async Task<IReadOnlyList<MemberDTO>> GetMembersByMembershipTypeAsync(MembershipType membershipType)
    {
        var members = await _memberRepository.GetByMembershipTypeAsync(membershipType);
        var dtos = _mapper.Map<IReadOnlyList<MemberDTO>>(members);
        
        foreach (var dto in dtos)
        {
            var member = members.First(m => m.Id == dto.Id);
            await PopulateMemberStatsAsync(dto, member);
        }
        
        return dtos;
    }

    public async Task<IReadOnlyList<MemberDTO>> GetExpiredMembersAsync()
    {
        var members = await _memberRepository.GetExpiredMembersAsync();
        var dtos = _mapper.Map<IReadOnlyList<MemberDTO>>(members);
        
        foreach (var dto in dtos)
        {
            var member = members.First(m => m.Id == dto.Id);
            await PopulateMemberStatsAsync(dto, member);
        }
        
        return dtos;
    }

    public async Task<IReadOnlyList<MemberDTO>> GetMembersExpiringSoonAsync(int days = 30)
    {
        var members = await _memberRepository.GetMembersExpiringSoonAsync(days);
        var dtos = _mapper.Map<IReadOnlyList<MemberDTO>>(members);
        
        foreach (var dto in dtos)
        {
            var member = members.First(m => m.Id == dto.Id);
            await PopulateMemberStatsAsync(dto, member);
        }
        
        return dtos;
    }

    public async Task<IReadOnlyList<MemberDTO>> SearchMembersAsync(string searchTerm)
    {
        var members = await _memberRepository.SearchAsync(searchTerm);
        var dtos = _mapper.Map<IReadOnlyList<MemberDTO>>(members);
        
        foreach (var dto in dtos)
        {
            var member = members.First(m => m.Id == dto.Id);
            await PopulateMemberStatsAsync(dto, member);
        }
        
        return dtos;
    }

    public async Task<IReadOnlyList<MemberDTO>> GetMembersByAgeRangeAsync(int minAge, int maxAge)
    {
        var members = await _memberRepository.GetByAgeRangeAsync(minAge, maxAge);
        var dtos = _mapper.Map<IReadOnlyList<MemberDTO>>(members);
        
        foreach (var dto in dtos)
        {
            var member = members.First(m => m.Id == dto.Id);
            await PopulateMemberStatsAsync(dto, member);
        }
        
        return dtos;
    }

    public async Task<IReadOnlyList<MemberDTO>> GetMembersWithExpiringMembershipAsync(int days)
    {
        var members = await _memberRepository.GetMembersWithExpiringMembershipAsync(days);
        var dtos = _mapper.Map<IReadOnlyList<MemberDTO>>(members);
        
        foreach (var dto in dtos)
        {
            var member = members.First(m => m.Id == dto.Id);
            await PopulateMemberStatsAsync(dto, member);
        }
        
        return dtos;
    }

    public async Task<MemberDTO> CreateMemberAsync(CreateMemberCommand command)
    {
        var member = new Member(
            command.FirstName,
            command.LastName,
            command.Email,
            command.PhoneNumber,
            command.DateOfBirth,
            command.Address,
            command.EmergencyContactName,
            command.EmergencyContactPhone,
            command.MembershipType,
            command.MembershipStartDate,
            command.MembershipEndDate,
            command.MedicalConditions,
            command.FitnessGoals
        );

        var createdMember = await _memberRepository.AddAsync(member);
        var dto = _mapper.Map<MemberDTO>(createdMember);
        await PopulateMemberStatsAsync(dto, createdMember);
        
        return dto;
    }

    public async Task<MemberDTO?> UpdateMemberAsync(int id, UpdateMemberCommand command)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        if (member == null) return null;

        member.UpdatePersonalInfo(
            command.FirstName,
            command.LastName,
            command.PhoneNumber,
            command.Address,
            command.EmergencyContactName,
            command.EmergencyContactPhone
        );

        member.UpdateMedicalConditions(command.MedicalConditions);
        member.UpdateFitnessGoals(command.FitnessGoals);
        
        if (!string.IsNullOrEmpty(command.ProfilePicture))
        {
            member.UpdateProfilePicture(command.ProfilePicture);
        }

        var updatedMember = await _memberRepository.UpdateAsync(member);
        var dto = _mapper.Map<MemberDTO>(updatedMember);
        await PopulateMemberStatsAsync(dto, updatedMember);
        
        return dto;
    }

    public async Task<bool> DeleteMemberAsync(int id)
    {
        return await _memberRepository.DeleteAsync(id);
    }

    public async Task<bool> ActivateMemberAsync(int id)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        if (member == null) return false;

        member.Activate();
        await _memberRepository.UpdateAsync(member);
        return true;
    }

    public async Task<bool> DeactivateMemberAsync(int id)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        if (member == null) return false;

        member.Deactivate();
        await _memberRepository.UpdateAsync(member);
        return true;
    }

    public async Task<bool> UpdateMembershipAsync(int id, UpdateMembershipCommand command)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        if (member == null) return false;

        member.UpdateMembership(command.MembershipType, command.StartDate, command.EndDate);
        await _memberRepository.UpdateAsync(member);
        return true;
    }

    public async Task<bool> UpdateLastVisitAsync(int id)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        if (member == null) return false;

        member.UpdateLastVisit();
        await _memberRepository.UpdateAsync(member);
        return true;
    }

    public async Task<decimal> GetMonthlyRevenueAsync()
    {
        return await _memberRepository.GetMonthlyRevenueAsync();
    }

    public async Task<int> GetTotalMembersCountAsync()
    {
        return await _memberRepository.GetTotalMembersCountAsync();
    }

    public async Task<int> GetActiveMembersCountAsync()
    {
        return await _memberRepository.GetActiveMembersCountAsync();
    }

    public async Task<MemberDTO> GetMemberProfileAsync(int id)
    {
        return await GetMemberByIdAsync(id);
    }

    public async Task<IReadOnlyList<ClassBookingDTO>> GetMemberBookingsAsync(int memberId)
    {
        var bookings = await _classBookingRepository.GetByMemberAsync(memberId);
        return _mapper.Map<IReadOnlyList<ClassBookingDTO>>(bookings);
    }

    public async Task<IReadOnlyList<PersonalTrainingSessionDTO>> GetMemberSessionsAsync(int memberId)
    {
        var sessions = await _sessionRepository.GetByMemberAsync(memberId);
        return _mapper.Map<IReadOnlyList<PersonalTrainingSessionDTO>>(sessions);
    }

    public async Task<IReadOnlyList<WorkoutLogDTO>> GetMemberWorkoutLogsAsync(int memberId)
    {
        var logs = await _workoutLogRepository.GetByMemberAsync(memberId);
        return _mapper.Map<IReadOnlyList<WorkoutLogDTO>>(logs);
    }

    private async Task PopulateMemberStatsAsync(MemberDTO dto, Member member)
    {
        dto.Age = member.GetAge();
        dto.FullName = member.GetFullName();
        dto.IsMembershipValid = member.IsMembershipValid();
        dto.DaysUntilExpiry = member.GetDaysUntilExpiry();

        // Get statistics in parallel for better performance
        var bookingsTask = _classBookingRepository.GetByMemberAsync(member.Id);
        var sessionsTask = _sessionRepository.GetByMemberAsync(member.Id);
        var logsTask = _workoutLogRepository.GetByMemberAsync(member.Id);

        await Task.WhenAll(bookingsTask, sessionsTask, logsTask);

        dto.TotalBookings = bookingsTask.Result.Count;
        dto.TotalSessions = sessionsTask.Result.Count;
        dto.TotalWorkouts = logsTask.Result.Count;
    }
}
