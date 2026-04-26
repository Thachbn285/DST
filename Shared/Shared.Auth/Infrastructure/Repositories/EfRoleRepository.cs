using Microsoft.EntityFrameworkCore;
using Shared.Auth.Domain.Entities;
using Shared.Auth.Domain.Interfaces;
using Shared.Auth.Infrastructure.Data;

namespace Shared.Auth.Infrastructure.Repositories;

public class EfRoleRepository : IRoleRepository
{
    private readonly SharedAuthDbContext _context;

    public EfRoleRepository(SharedAuthDbContext context)
    {
        _context = context;
    }

    public async Task<Role?> GetByIdAsync(int id)
    {
        return await _context.Roles
            .Include(r => r.UserRoles)
                .ThenInclude(ur => ur.User)
            .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Role?> GetByNameAsync(string name)
    {
        return await _context.Roles
            .Include(r => r.UserRoles)
                .ThenInclude(ur => ur.User)
            .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(r => r.Name == name);
    }

    public async Task<IReadOnlyList<Role>> GetAllAsync()
    {
        return await _context.Roles
            .Include(r => r.UserRoles)
                .ThenInclude(ur => ur.User)
            .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
            .OrderBy(r => r.Level)
            .ThenBy(r => r.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Role>> GetActiveAsync()
    {
        return await _context.Roles
            .Where(r => r.IsActive)
            .Include(r => r.UserRoles)
                .ThenInclude(ur => ur.User)
            .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
            .OrderBy(r => r.Level)
            .ThenBy(r => r.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Role>> GetByLevelAsync(int level)
    {
        return await _context.Roles
            .Where(r => r.Level == level)
            .Include(r => r.UserRoles)
                .ThenInclude(ur => ur.User)
            .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
            .OrderBy(r => r.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Role>> SearchAsync(string searchTerm)
    {
        return await _context.Roles
            .Where(r => r.Name.Contains(searchTerm) ||
                       r.Description.Contains(searchTerm))
            .Include(r => r.UserRoles)
                .ThenInclude(ur => ur.User)
            .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
            .OrderBy(r => r.Level)
            .ThenBy(r => r.Name)
            .ToListAsync();
    }

    public async Task<Role> AddAsync(Role role)
    {
        await _context.Roles.AddAsync(role);
        await _context.SaveChangesAsync();
        return role;
    }

    public async Task<Role> UpdateAsync(Role role)
    {
        _context.Roles.Update(role);
        await _context.SaveChangesAsync();
        return role;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var role = await _context.Roles.FindAsync(id);
        if (role == null) return false;

        _context.Roles.Remove(role);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> NameExistsAsync(string name, int? excludeId = null)
    {
        var query = _context.Roles.Where(r => r.Name == name);
        if (excludeId.HasValue)
            query = query.Where(r => r.Id != excludeId.Value);

        return await query.AnyAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Roles.AnyAsync(r => r.Id == id);
    }

    public async Task<int> GetTotalRolesCountAsync()
    {
        return await _context.Roles.CountAsync();
    }

    public async Task<IReadOnlyList<User>> GetUsersByRoleAsync(string roleName)
    {
        return await _context.UserRoles
            .Where(ur => ur.Role.Name == roleName && ur.IsValid())
            .Select(ur => ur.User)
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Include(u => u.UserPermissions)
                .ThenInclude(up => up.Permission)
            .OrderBy(u => u.LastName)
            .ThenBy(u => u.FirstName)
            .ToListAsync();
    }

    public async Task<bool> AssignRoleToUserAsync(int userId, int roleId, string assignedBy = "")
    {
        // Check if assignment already exists
        var existingAssignment = await _context.UserRoles
            .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId);

        if (existingAssignment != null)
        {
            if (!existingAssignment.IsActive)
            {
                existingAssignment.Activate();
                await _context.SaveChangesAsync();
                return true;
            }
            return false; // Already exists and active
        }

        var userRole = new UserRole(userId, roleId, assignedBy);
        await _context.UserRoles.AddAsync(userRole);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveRoleFromUserAsync(int userId, int roleId)
    {
        var userRole = await _context.UserRoles
            .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId);

        if (userRole == null) return false;

        userRole.Deactivate();
        await _context.SaveChangesAsync();
        return true;
    }
}
