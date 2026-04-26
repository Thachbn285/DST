using AuthService.Models;

namespace AuthService.Services;

/// <summary>
/// Authorization service để quản lý quyền và các policy
/// </summary>
public interface IPermissionService
{
    Task<bool> HasPermissionAsync(int userId, string permission);
    Task<bool> IsAdminAsync(int userId);
    Task<bool> CanAccessUserAsync(int requesterId, int targetUserId);
}

public class AuthorizationService : IPermissionService
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthorizationService> _logger;

    // Mapping giữa role và permissions
    private readonly Dictionary<string, List<string>> _rolePermissions = new()
    {
        {
            "Admin", new List<string>
            {
                "users:read",
                "users:write",
                "users:delete",
                "users:promote",
                "audit:read",
                "system:manage"
            }
        },
        {
            "User", new List<string>
            {
                "profile:read",
                "profile:write",
                "password:change"
            }
        }
    };

    public AuthorizationService(IAuthService authService, ILogger<AuthorizationService> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Kiểm tra user có quyền cụ thể không
    /// </summary>
    public async Task<bool> HasPermissionAsync(int userId, string permission)
    {
        try
        {
            var user = await _authService.GetUserInfoAsync(userId);
            if (user == null) return false;

            if (_rolePermissions.TryGetValue(user.Role, out var permissions))
            {
                return permissions.Contains(permission);
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error checking permission: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Kiểm tra user có phải Admin không
    /// </summary>
    public async Task<bool> IsAdminAsync(int userId)
    {
        var user = await _authService.GetUserInfoAsync(userId);
        return user?.Role == "Admin";
    }

    /// <summary>
    /// Kiểm tra requester có thể truy cập thông tin người dùng khác không
    /// - Admin có thể truy cập tất cả
    /// - User chỉ có thể truy cập thông tin của chính mình
    /// </summary>
    public async Task<bool> CanAccessUserAsync(int requesterId, int targetUserId)
    {
        if (requesterId == targetUserId) return true;

        var isAdmin = await IsAdminAsync(requesterId);
        return isAdmin;
    }
}
