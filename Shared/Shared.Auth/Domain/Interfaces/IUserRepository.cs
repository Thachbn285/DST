using Shared.Auth.Domain.Entities;

namespace Shared.Auth.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByRefreshTokenAsync(string refreshToken);
    Task<IReadOnlyList<User>> GetAllAsync();
    Task<IReadOnlyList<User>> GetActiveAsync();
    Task<IReadOnlyList<User>> GetByRoleAsync(string roleName);
    Task<IReadOnlyList<User>> SearchAsync(string searchTerm);
    Task<IReadOnlyList<User>> GetUsersCreatedInDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<IReadOnlyList<User>> GetRecentlyLoggedInUsersAsync(int days = 30);
    Task<IReadOnlyList<User>> GetLockedOutUsersAsync();
    Task<User> AddAsync(User user);
    Task<User> UpdateAsync(User user);
    Task<bool> DeleteAsync(int id);
    Task<bool> UsernameExistsAsync(string username, int? excludeId = null);
    Task<bool> EmailExistsAsync(string email, int? excludeId = null);
    Task<bool> ExistsAsync(int id);
    Task<int> GetTotalUsersCountAsync();
    Task<int> GetActiveUsersCountAsync();
    Task<int> GetTodayLoginsCountAsync();
    Task<IReadOnlyList<UserLoginHistory>> GetUserLoginHistoryAsync(int userId, int count = 10);
    Task<IReadOnlyList<UserSession>> GetActiveSessionsAsync(int userId);
    Task<bool> RevokeAllSessionsAsync(int userId);
    Task<bool> RevokeExpiredSessionsAsync();
}
