using Microsoft.EntityFrameworkCore;
using Shared.Auth.Domain.Entities;
using Shared.Auth.Domain.Interfaces;
using Shared.Auth.Infrastructure.Data;

namespace Shared.Auth.Infrastructure.Repositories;

public class EfUserRepository : Shared.Auth.Domain.Interfaces.IUserRepository
{
    private readonly SharedAuthDbContext _context;

    public EfUserRepository(SharedAuthDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Include(u => u.UserPermissions)
                .ThenInclude(up => up.Permission)
            .Include(u => u.UserSessions)
            .Include(u => u.LoginHistory)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Include(u => u.UserPermissions)
                .ThenInclude(up => up.Permission)
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Include(u => u.UserPermissions)
                .ThenInclude(up => up.Permission)
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User?> GetByRefreshTokenAsync(string refreshToken)
    {
        return await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Include(u => u.UserPermissions)
                .ThenInclude(up => up.Permission)
            .FirstOrDefaultAsync(u => u.RefreshToken == refreshToken && u.RefreshTokenExpiry > DateTime.UtcNow);
    }

    public async Task<IReadOnlyList<User>> GetAllAsync()
    {
        return await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Include(u => u.UserPermissions)
                .ThenInclude(up => up.Permission)
            .OrderBy(u => u.LastName)
            .ThenBy(u => u.FirstName)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<User>> GetActiveAsync()
    {
        return await _context.Users
            .Where(u => u.IsActive)
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Include(u => u.UserPermissions)
                .ThenInclude(up => up.Permission)
            .OrderBy(u => u.LastName)
            .ThenBy(u => u.FirstName)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<User>> GetByRoleAsync(string roleName)
    {
        return await _context.Users
            .Where(u => u.UserRoles.Any(ur => ur.Role.Name == roleName && ur.IsValid()))
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Include(u => u.UserPermissions)
                .ThenInclude(up => up.Permission)
            .OrderBy(u => u.LastName)
            .ThenBy(u => u.FirstName)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<User>> SearchAsync(string searchTerm)
    {
        return await _context.Users
            .Where(u => u.FirstName.Contains(searchTerm) ||
                       u.LastName.Contains(searchTerm) ||
                       u.Email.Contains(searchTerm) ||
                       u.Username.Contains(searchTerm))
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Include(u => u.UserPermissions)
                .ThenInclude(up => up.Permission)
            .OrderBy(u => u.LastName)
            .ThenBy(u => u.FirstName)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<User>> GetUsersCreatedInDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.Users
            .Where(u => u.CreatedAt >= startDate && u.CreatedAt <= endDate)
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Include(u => u.UserPermissions)
                .ThenInclude(up => up.Permission)
            .OrderBy(u => u.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<User>> GetRecentlyLoggedInUsersAsync(int days = 30)
    {
        var cutoffDate = DateTime.UtcNow.AddDays(-days);
        return await _context.Users
            .Where(u => u.LastLogin.HasValue && u.LastLogin.Value >= cutoffDate)
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Include(u => u.UserPermissions)
                .ThenInclude(up => up.Permission)
            .OrderByDescending(u => u.LastLogin)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<User>> GetLockedOutUsersAsync()
    {
        return await _context.Users
            .Where(u => u.IsLockedOut())
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Include(u => u.UserPermissions)
                .ThenInclude(up => up.Permission)
            .OrderBy(u => u.LockoutEnd)
            .ToListAsync();
    }

    public async Task<User> AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User> UpdateAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return false;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UsernameExistsAsync(string username, int? excludeId = null)
    {
        var query = _context.Users.Where(u => u.Username == username);
        if (excludeId.HasValue)
            query = query.Where(u => u.Id != excludeId.Value);

        return await query.AnyAsync();
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
    {
        var query = _context.Users.Where(u => u.Email == email);
        if (excludeId.HasValue)
            query = query.Where(u => u.Id != excludeId.Value);

        return await query.AnyAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Users.AnyAsync(u => u.Id == id);
    }

    public async Task<int> GetTotalUsersCountAsync()
    {
        return await _context.Users.CountAsync();
    }

    public async Task<int> GetActiveUsersCountAsync()
    {
        return await _context.Users.CountAsync(u => u.IsActive);
    }

    public async Task<int> GetTodayLoginsCountAsync()
    {
        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);
        
        return await _context.UserLoginHistories
            .Where(h => h.LoginTime >= today && h.LoginTime < tomorrow && h.Status == LoginStatus.Success)
            .CountAsync();
    }

    public async Task<IReadOnlyList<UserLoginHistory>> GetUserLoginHistoryAsync(int userId, int count = 10)
    {
        return await _context.UserLoginHistories
            .Where(h => h.UserId == userId)
            .OrderByDescending(h => h.LoginTime)
            .Take(count)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<UserSession>> GetActiveSessionsAsync(int userId)
    {
        return await _context.UserSessions
            .Where(s => s.UserId == userId && s.IsValid())
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> RevokeAllSessionsAsync(int userId)
    {
        var sessions = await _context.UserSessions
            .Where(s => s.UserId == userId && s.IsActive)
            .ToListAsync();

        foreach (var session in sessions)
        {
            session.Revoke();
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RevokeExpiredSessionsAsync()
    {
        var expiredSessions = await _context.UserSessions
            .Where(s => s.IsExpired() && s.IsActive)
            .ToListAsync();

        foreach (var session in expiredSessions)
        {
            session.Revoke();
        }

        await _context.SaveChangesAsync();
        return true;
    }
}
