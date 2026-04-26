using DoGym.Domain.Entities;
using DoGym.Application.DTOs;

namespace DoGym.Application.Interfaces;

public interface IMemberService
{
    Task<MemberDTO?> GetMemberByIdAsync(int id);
    Task<IReadOnlyList<MemberDTO>> GetAllMembersAsync();
    Task<IReadOnlyList<MemberDTO>> GetActiveMembersAsync();
    Task<IReadOnlyList<MemberDTO>> GetMembersByMembershipTypeAsync(MembershipType membershipType);
    Task<IReadOnlyList<MemberDTO>> GetExpiredMembersAsync();
    Task<IReadOnlyList<MemberDTO>> GetMembersExpiringSoonAsync(int days = 30);
    Task<IReadOnlyList<MemberDTO>> SearchMembersAsync(string searchTerm);
    Task<IReadOnlyList<MemberDTO>> GetMembersByAgeRangeAsync(int minAge, int maxAge);
    Task<IReadOnlyList<MemberDTO>> GetMembersWithExpiringMembershipAsync(int days);
    Task<MemberDTO> CreateMemberAsync(CreateMemberCommand command);
    Task<MemberDTO?> UpdateMemberAsync(int id, UpdateMemberCommand command);
    Task<bool> DeleteMemberAsync(int id);
    Task<bool> ActivateMemberAsync(int id);
    Task<bool> DeactivateMemberAsync(int id);
    Task<bool> UpdateMembershipAsync(int id, UpdateMembershipCommand command);
    Task<bool> UpdateLastVisitAsync(int id);
    Task<decimal> GetMonthlyRevenueAsync();
    Task<int> GetTotalMembersCountAsync();
    Task<int> GetActiveMembersCountAsync();
    Task<MemberDTO> GetMemberProfileAsync(int id);
    Task<IReadOnlyList<ClassBookingDTO>> GetMemberBookingsAsync(int memberId);
    Task<IReadOnlyList<PersonalTrainingSessionDTO>> GetMemberSessionsAsync(int memberId);
    Task<IReadOnlyList<WorkoutLogDTO>> GetMemberWorkoutLogsAsync(int memberId);
}
