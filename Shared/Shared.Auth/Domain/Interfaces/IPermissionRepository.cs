using Shared.Auth.Domain.Entities;

namespace Shared.Auth.Domain.Interfaces;

public interface IPermissionRepository
{
    Task<Permission?> GetByIdAsync(int id);
    Task<Permission?> GetByNameAsync(string name);
    Task<IReadOnlyList<Permission>> GetAllAsync();
    Task<IReadOnlyList<Permission>> GetActiveAsync();
    Task<IReadOnlyList<Permission>> GetByModuleAsync(string module);
    Task<IReadOnlyList<Permission>> GetByActionAsync(string action);
    Task<IReadOnlyList<Permission>> GetByLevelAsync(int level);
    Task<IReadOnlyList<Permission>> SearchAsync(string searchTerm);
    Task<Permission> AddAsync(Permission permission);
    Task<Permission> UpdateAsync(Permission permission);
    Task<bool> DeleteAsync(int id);
    Task<bool> NameExistsAsync(string name, int? excludeId = null);
    Task<bool> ExistsAsync(int id);
    Task<int> GetTotalPermissionsCountAsync();
    Task<IReadOnlyList<Permission>> GetPermissionsByRoleAsync(int roleId);
    Task<IReadOnlyList<Permission>> GetPermissionsByUserAsync(int userId);
    Task<bool> GrantPermissionToRoleAsync(int roleId, int permissionId, string grantedBy = "");
    Task<bool> GrantPermissionToUserAsync(int userId, int permissionId, string grantedBy = "");
    Task<bool> RevokePermissionFromRoleAsync(int roleId, int permissionId);
    Task<bool> RevokePermissionFromUserAsync(int userId, int permissionId);
}
