using AuthService.Domain.Entities;
using AuthService.Domain.DTOs;

namespace AuthService.Services;

public interface IAuthService
{
    Task<AuthResult> LoginAsync(LoginRequest request);
    Task<AuthResult> RegisterAsync(RegisterRequest request);
    Task<AuthResult> RefreshTokenAsync(RefreshTokenRequest request);
    Task<bool> LogoutAsync(string token);
    Task<bool> LogoutAllAsync(int userId);
    Task<bool> ChangePasswordAsync(ChangePasswordRequest request);
    Task<bool> ResetPasswordAsync(ResetPasswordRequest request);
    Task<bool> VerifyEmailAsync(string token);
    Task<bool> VerifyPhoneAsync(string code);
    Task<bool> EnableTwoFactorAsync(int userId);
    Task<string> GenerateTwoFactorSecretAsync(int userId);
    Task<bool> ValidateTwoFactorAsync(int userId, string code);
    Task<User?> GetCurrentUserAsync(string token);
    Task<bool> HasPermissionAsync(int userId, string permission);
    Task<bool> HasRoleAsync(int userId, string role);
    Task<IReadOnlyList<string>> GetUserPermissionsAsync(int userId);
    Task<IReadOnlyList<string>> GetUserRolesAsync(int userId);
    Task<UserSession?> GetSessionAsync(string token);
    Task<UserSession> CreateSessionAsync(int userId, string ipAddress, string userAgent);
    Task<bool> RevokeSessionAsync(string token);
    Task<bool> RevokeAllUserSessionsAsync(int userId);
    Task<IReadOnlyList<UserSession>> GetUserSessionsAsync(int userId);
    Task<LoginHistoryResult> RecordLoginAttemptAsync(LoginAttemptRequest request);
}
