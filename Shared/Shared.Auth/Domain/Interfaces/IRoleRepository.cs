using Shared.Auth.Domain.Entities;

namespace Shared.Auth.Domain.Interfaces;

public interface IRoleRepository
{
    Task<Role?> GetByIdAsync(int id);
    Task<Role?> GetByNameAsync(string name);
    Task<IReadOnlyList<Role>> GetAllAsync();
    Task<IReadOnlyList<Role>> GetActiveAsync();
    Task<IReadOnlyList<Role>> GetByLevelAsync(int level);
    Task<IReadOnlyList<Role>> SearchAsync(string searchTerm);
    Task<Role> AddAsync(Role role);
    Task<Role> UpdateAsync(Role role);
    Task<bool> DeleteAsync(int id);
    Task<bool> NameExistsAsync(string name, int? excludeId = null);
    Task<bool> ExistsAsync(int id);
    Task<int> GetTotalRolesCountAsync();
    Task<IReadOnlyList<User>> GetUsersByRoleAsync(string roleName);
    Task<bool> AssignRoleToUserAsync(int userId, int roleId, string assignedBy = "");
    Task<bool> RemoveRoleFromUserAsync(int userId, int roleId);
}
