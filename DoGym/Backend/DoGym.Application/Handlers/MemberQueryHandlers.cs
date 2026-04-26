using MediatR;
using DoGym.Application.Queries;
using DoGym.Application.DTOs;
using DoGym.Application.Interfaces;
using DoGym.Domain.Entities;

namespace DoGym.Application.Handlers;

public class GetMemberByIdQueryHandler : IRequestHandler<GetMemberByIdQuery, MemberDTO?>
{
    private readonly IMemberService _memberService;

    public GetMemberByIdQueryHandler(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public async Task<MemberDTO?> Handle(GetMemberByIdQuery request, CancellationToken cancellationToken)
    {
        return await _memberService.GetMemberByIdAsync(request.Id);
    }
}

public class GetAllMembersQueryHandler : IRequestHandler<GetAllMembersQuery, IReadOnlyList<MemberDTO>>
{
    private readonly IMemberService _memberService;

    public GetAllMembersQueryHandler(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public async Task<IReadOnlyList<MemberDTO>> Handle(GetAllMembersQuery request, CancellationToken cancellationToken)
    {
        if (request.ActiveOnly)
        {
            return await _memberService.GetActiveMembersAsync();
        }

        if (request.MembershipType.HasValue)
        {
            return await _memberService.GetMembersByMembershipTypeAsync(request.MembershipType.Value);
        }

        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            return await _memberService.SearchMembersAsync(request.SearchTerm);
        }

        if (request.MinAge.HasValue && request.MaxAge.HasValue)
        {
            return await _memberService.GetMembersByAgeRangeAsync(request.MinAge.Value, request.MaxAge.Value);
        }

        if (request.ExpiringInDays.HasValue)
        {
            return await _memberService.GetMembersExpiringSoonAsync(request.ExpiringInDays.Value);
        }

        return await _memberService.GetAllMembersAsync();
    }
}

public class GetMemberProfileQueryHandler : IRequestHandler<GetMemberProfileQuery, MemberDTO?>
{
    private readonly IMemberService _memberService;

    public GetMemberProfileQueryHandler(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public async Task<MemberDTO?> Handle(GetMemberProfileQuery request, CancellationToken cancellationToken)
    {
        return await _memberService.GetMemberProfileAsync(request.Id);
    }
}

public class GetMemberBookingsQueryHandler : IRequestHandler<GetMemberBookingsQuery, IReadOnlyList<ClassBookingDTO>>
{
    private readonly IMemberService _memberService;

    public GetMemberBookingsQueryHandler(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public async Task<IReadOnlyList<ClassBookingDTO>> Handle(GetMemberBookingsQuery request, CancellationToken cancellationToken)
    {
        return await _memberService.GetMemberBookingsAsync(request.MemberId);
    }
}

public class GetMemberSessionsQueryHandler : IRequestHandler<GetMemberSessionsQuery, IReadOnlyList<PersonalTrainingSessionDTO>>
{
    private readonly IMemberService _memberService;

    public GetMemberSessionsQueryHandler(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public async Task<IReadOnlyList<PersonalTrainingSessionDTO>> Handle(GetMemberSessionsQuery request, CancellationToken cancellationToken)
    {
        return await _memberService.GetMemberSessionsAsync(request.MemberId);
    }
}

public class GetMemberWorkoutLogsQueryHandler : IRequestHandler<GetMemberWorkoutLogsQuery, IReadOnlyList<WorkoutLogDTO>>
{
    private readonly IMemberService _memberService;

    public GetMemberWorkoutLogsQueryHandler(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public async Task<IReadOnlyList<WorkoutLogDTO>> Handle(GetMemberWorkoutLogsQuery request, CancellationToken cancellationToken)
    {
        return await _memberService.GetMemberWorkoutLogsAsync(request.MemberId);
    }
}

public class GetMemberStatsQueryHandler : IRequestHandler<GetMemberStatsQuery, MemberStatsDTO>
{
    private readonly IMemberService _memberService;

    public GetMemberStatsQueryHandler(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public async Task<MemberStatsDTO> Handle(GetMemberStatsQuery request, CancellationToken cancellationToken)
    {
        var stats = new MemberStatsDTO
        {
            TotalMembers = await _memberService.GetTotalMembersCountAsync(),
            ActiveMembers = await _memberService.GetActiveMembersCountAsync(),
            MonthlyRevenue = await _memberService.GetMonthlyRevenueAsync()
        };

        // Get expired members
        var expiredMembers = await _memberService.GetExpiredMembersAsync();
        stats.ExpiredMembers = expiredMembers.Count;

        // Get members expiring soon
        var expiringSoon = await _memberService.GetMembersExpiringSoonAsync(30);
        stats.MembersExpiringSoon = expiringSoon.Count;

        // Get membership distribution
        var allMembers = await _memberService.GetAllMembersAsync();
        stats.MembershipDistribution = allMembers
            .GroupBy(m => m.MembershipType)
            .ToDictionary(g => g.Key, g => g.Count());

        // Get age distribution
        stats.AgeDistribution = allMembers
            .GroupBy(m => m.Age / 10 * 10) // Group by decade (20s, 30s, etc.)
            .ToDictionary(g => g.Key, g => g.Count());

        return stats;
    }
}

public class GetGymStatsQueryHandler : IRequestHandler<GetGymStatsQuery, GymStatsDTO>
{
    private readonly IMemberService _memberService;

    public GetGymStatsQueryHandler(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public async Task<GymStatsDTO> Handle(GetGymStatsQuery request, CancellationToken cancellationToken)
    {
        var stats = new GymStatsDTO
        {
            TotalMembers = await _memberService.GetTotalMembersCountAsync(),
            ActiveMembers = await _memberService.GetActiveMembersCountAsync(),
            MonthlyRevenue = await _memberService.GetMonthlyRevenueAsync()
        };

        // TODO: Add other statistics from other services when implemented
        // For now, we'll return what we have from member service
        
        return stats;
    }
}
