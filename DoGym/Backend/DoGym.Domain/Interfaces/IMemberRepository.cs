using DoGym.Domain.Entities;

namespace DoGym.Domain.Interfaces;

public interface IMemberRepository
{
    Task<Member?> GetByIdAsync(int id);
    Task<Member?> GetByEmailAsync(string email);
    Task<Member?> GetByPhoneNumberAsync(string phoneNumber);
    Task<IReadOnlyList<Member>> GetAllAsync();
    Task<IReadOnlyList<Member>> GetActiveAsync();
    Task<IReadOnlyList<Member>> GetByMembershipTypeAsync(MembershipType membershipType);
    Task<IReadOnlyList<Member>> GetExpiredMembersAsync();
    Task<IReadOnlyList<Member>> GetMembersExpiringSoonAsync(int days = 30);
    Task<IReadOnlyList<Member>> SearchAsync(string searchTerm);
    Task<IReadOnlyList<Member>> GetByAgeRangeAsync(int minAge, int maxAge);
    Task<IReadOnlyList<Member>> GetMembersByJoinDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<Member> AddAsync(Member member);
    Task<Member> UpdateAsync(Member member);
    Task<bool> DeleteAsync(int id);
    Task<bool> EmailExistsAsync(string email, int? excludeId = null);
    Task<bool> PhoneNumberExistsAsync(string phoneNumber, int? excludeId = null);
    Task<bool> ExistsAsync(int id);
    Task<int> GetTotalMembersCountAsync();
    Task<int> GetActiveMembersCountAsync();
    Task<decimal> GetMonthlyRevenueAsync();
    Task<IReadOnlyList<Member>> GetMembersWithExpiringMembershipAsync(int days);
}
