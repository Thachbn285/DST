using MediatR;
using DoGym.Application.DTOs;

namespace DoGym.Application.Queries;

public class GetMemberByIdQuery : IRequest<MemberDTO?>
{
    public int Id { get; set; }
}

public class GetAllMembersQuery : IRequest<IReadOnlyList<MemberDTO>>
{
    public bool ActiveOnly { get; set; } = false;
    public MembershipType? MembershipType { get; set; }
    public string? SearchTerm { get; set; }
    public int? MinAge { get; set; }
    public int? MaxAge { get; set; }
    public int? ExpiringInDays { get; set; }
}

public class GetMemberProfileQuery : IRequest<MemberDTO?>
{
    public int Id { get; set; }
}

public class GetMemberBookingsQuery : IRequest<IReadOnlyList<ClassBookingDTO>>
{
    public int MemberId { get; set; }
}

public class GetMemberSessionsQuery : IRequest<IReadOnlyList<PersonalTrainingSessionDTO>>
{
    public int MemberId { get; set; }
}

public class GetMemberWorkoutLogsQuery : IRequest<IReadOnlyList<WorkoutLogDTO>>
{
    public int MemberId { get; set; }
}

public class GetMemberStatsQuery : IRequest<MemberStatsDTO>
{
    public int MemberId { get; set; }
}

public class GetGymStatsQuery : IRequest<GymStatsDTO>
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}

public class MemberStatsDTO
{
    public int TotalMembers { get; set; }
    public int ActiveMembers { get; set; }
    public int ExpiredMembers { get; set; }
    public decimal MonthlyRevenue { get; set; }
    public int NewMembersThisMonth { get; set; }
    public int MembersExpiringSoon { get; set; }
    public Dictionary<MembershipType, int> MembershipDistribution { get; set; } = new();
    public Dictionary<int, int> AgeDistribution { get; set; } = new();
}

public class GymStatsDTO
{
    public int TotalMembers { get; set; }
    public int ActiveMembers { get; set; }
    public int TotalTrainers { get; set; }
    public int ActiveTrainers { get; set; }
    public int TotalClasses { get; set; }
    public int ActiveClasses { get; set; }
    public int TotalEquipment { get; set; }
    public int AvailableEquipment { get; set; }
    public decimal MonthlyRevenue { get; set; }
    public int TotalBookings { get; set; }
    public int TotalSessions { get; set; }
    public int TotalWorkouts { get; set; }
    public decimal EquipmentValue { get; set; }
    public decimal MaintenanceCost { get; set; }
    public int EquipmentNeedingMaintenance { get; set; }
}
