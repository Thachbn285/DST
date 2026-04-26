using Microsoft.EntityFrameworkCore;
using Shared.Auth.Domain.Entities;
using Shared.Auth.Domain.Interfaces;
using Shared.Auth.Infrastructure.Data;

namespace Shared.Auth.Infrastructure.Repositories;

public class EfPermissionRepository : IPermissionRepository
{
    private readonly SharedAuthDbContext _context;

    public EfPermissionRepository(SharedAuthDbContext context)
    {
        _context = context;
    }

    public async Task<Permission?> GetByIdAsync(int id)
    {
        return await _context.Permissions
            .Include(p => p.RolePermissions)
                .ThenInclude(rp => rp.Role)
            .Include(p => p.UserPermissions)
                .ThenInclude(up => up.User)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Permission?> GetByNameAsync(string name)
    {
        return await _context.Permissions
            .Include(p => p.RolePermissions)
                .ThenInclude(rp => rp.Role)
            .Include(p => p.UserPermissions)
                .ThenInclude(up => up.User)
            .FirstOrDefaultAsync(p => p.Name == name);
    }

    public async Task<IReadOnlyList<Permission>> GetAllAsync()
    {
        return await _context.Permissions
            .Include(p => p.RolePermissions)
                .ThenInclude(rp => rp.Role)
            .Include(p => p.UserPermissions)
                .ThenInclude(up => up.User)
            .OrderBy(p => p.Module)
            .ThenBy(p => p.Action)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Permission>> GetActiveAsync()
    {
        return await _context.Permissions
            .Where(p => p.IsActive)
            .Include(p => p.RolePermissions)
                .ThenInclude(rp => rp.Role)
            .Include(p => p.UserPermissions)
                .ThenInclude(up => up.User)
            .OrderBy(p => p.Module)
            .ThenBy(p => p.Action)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Permission>> GetByModuleAsync(string module)
    {
        return await _context.Permissions
            .Where(p => p.Module == module)
            .Include(p => p.RolePermissions)
                .ThenInclude(rp => rp.Role)
            .Include(p => p.UserPermissions)
                .ThenInclude(up => up.User)
            .OrderBy(p => p.Action)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Permission>> GetByActionAsync(string action)
    {
        return await _context.Permissions
            .Where(p => p.Action == action)
            .Include(p => p.RolePermissions)
                .ThenInclude(rp => rp.Role)
            .Include(p => p.UserPermissions)
                .ThenInclude(up => up.User)
            .OrderBy(p => p.Module)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Permission>> GetByLevelAsync(int level)
    {
        return await _context.Permissions
            .Where(p => p.Level == level)
            .Include(p => p.RolePermissions)
                .ThenInclude(rp => rp.Role)
            .Include(p => p.UserPermissions)
                .ThenInclude(up => up.User)
            .OrderBy(p => p.Module)
            .ThenBy(p => p.Action)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Permission>> SearchAsync(string searchTerm)
    {
        return await _context.Permissions
            .Where(p => p.Name.Contains(searchTerm) ||
                       p.Description.Contains(searchTerm) ||
                       p.Module.Contains(searchTerm) ||
                       p.Action.Contains(searchTerm))
            .Include(p => p.RolePermissions)
                .ThenInclude(rp => rp.Role)
            .Include(p => p.UserPermissions)
                .ThenInclude(up => up.User)
            .OrderBy(p => p.Module)
            .ThenBy(p => p.Action)
            .ToListAsync();
    }

    public async Task<Permission> AddAsync(Permission permission)
    {
        await _context.Permissions.AddAsync(permission);
        await _context.SaveChangesAsync();
        return permission;
    }

    public async Task<Permission> UpdateAsync(Permission permission)
    {
        _context.Permissions.Update(permission);
        await _context.SaveChangesAsync();
        return permission;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var permission = await _context.Permissions.FindAsync(id);
        if (permission == null) return false;

        _context.Permissions.Remove(permission);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> NameExistsAsync(string name, int? excludeId = null)
    {
        var query = _context.Permissions.Where(p => p.Name == name);
        if (excludeId.HasValue)
            query = query.Where(p => p.Id != excludeId.Value);

        return await query.AnyAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Permissions.AnyAsync(p => p.Id == id);
    }

    public async Task<int> GetTotalPermissionsCountAsync()
    {
        return await _context.Permissions.CountAsync();
    }

    public async Task<IReadOnlyList<Permission>> GetPermissionsByRoleAsync(int roleId)
    {
        return await _context.RolePermissions
            .Where(rp => rp.RoleId == roleId && rp.IsValid())
            .Select(rp => rp.Permission)
            .Include(p => p.RolePermissions)
                .ThenInclude(rp => rp.Role)
            .Include(p => p.UserPermissions)
                .ThenInclude(up => up.User)
            .OrderBy(p => p.Module)
            .ThenBy(p => p.Action)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Permission>> GetPermissionsByUserAsync(int userId)
    {
        // Get permissions directly assigned to user
        var directPermissions = await _context.UserPermissions
            .Where(up => up.UserId == userId && up.IsValid())
            .Select(up => up.Permission)
            .ToListAsync();

        // Get permissions from user's roles
        var rolePermissions = await _context.UserRoles
            .Where(ur => ur.UserId == userId && ur.IsValid())
            .SelectMany(ur => ur.Role.RolePermissions
                .Where(rp => rp.IsValid())
                .Select(rp => rp.Permission))
            .ToListAsync();

        // Combine and deduplicate
        var allPermissions = directPermissions
            .Union(rolePermissions)
            .Distinct()
            .OrderBy(p => p.Module)
            .ThenBy(p => p.Action)
            .ToList();

        return allPermissions;
    }

    public async Task<bool> GrantPermissionToRoleAsync(int roleId, int permissionId, string grantedBy = "")
    {
        // Check if assignment already exists
        var existingAssignment = await _context.RolePermissions
            .FirstOrDefaultAsync(rp => rp.RoleId == roleId && rp.PermissionId == permissionId);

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

        var rolePermission = new RolePermission(roleId, permissionId, grantedBy);
        await _context.RolePermissions.AddAsync(rolePermission);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> GrantPermissionToUserAsync(int userId, int permissionId, string grantedBy = "")
    {
        // Check if assignment already exists
        var existingAssignment = await _context.UserPermissions
            .FirstOrDefaultAsync(up => up.UserId == userId && up.PermissionId == permissionId);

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

        var userPermission = new UserPermission(userId, permissionId, grantedBy);
        await _context.UserPermissions.AddAsync(userPermission);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RevokePermissionFromRoleAsync(int roleId, int permissionId)
    {
        var rolePermission = await _context.RolePermissions
            .FirstOrDefaultAsync(rp => rp.RoleId == roleId && rp.PermissionId == permissionId);

        if (rolePermission == null) return false;

        rolePermission.Deactivate();
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RevokePermissionFromUserAsync(int userId, int permissionId)
    {
        var userPermission = await _context.UserPermissions
            .FirstOrDefaultAsync(up => up.UserId == userId && up.PermissionId == permissionId);

        if (userPermission == null) return false;

        userPermission.Deactivate();
        await _context.SaveChangesAsync();
        return true;
    }
}
