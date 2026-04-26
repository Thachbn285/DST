using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Shared.Auth.Domain.Entities;
using Shared.Auth.Domain.DTOs;
using Shared.Auth.Domain.Interfaces;
using Shared.Auth.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;

namespace Shared.Auth.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IPermissionRepository _permissionRepository;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly ILogger<AuthService> _logger;
    private readonly SharedAuthDbContext _context;

    public AuthService(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IPermissionRepository permissionRepository,
        IJwtService jwtService,
        IPasswordHasher<User> passwordHasher,
        ILogger<AuthService> logger,
        SharedAuthDbContext context)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _permissionRepository = permissionRepository;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
        _logger = logger;
        _context = context;
    }

    public async Task<AuthResult> LoginAsync(LoginRequest request)
    {
        try
        {
            // Find user by username or email
            var user = await _userRepository.GetByUsernameAsync(request.UsernameOrEmail) ??
                     await _userRepository.GetByEmailAsync(request.UsernameOrEmail);

            if (user == null)
            {
                await RecordFailedLoginAttempt(request.UsernameOrEmail, request.IpAddress, request.UserAgent, LoginStatus.InvalidCredentials);
                return new AuthResult { Success = false, Message = "Invalid credentials" };
            }

            // Check if user can login
            if (!user.CanLogin())
            {
                var message = user.IsLockedOut() ? "Account is locked out" : "Account is not active";
                await RecordFailedLoginAttempt(request.UsernameOrEmail, request.IpAddress, request.UserAgent,
                    user.IsLockedOut() ? LoginStatus.LockedOut : LoginStatus.AccountDisabled, user.Id);
                return new AuthResult { Success = false, Message = message, IsLockedOut = user.IsLockedOut(), LockoutEnd = user.LockoutEnd };
            }

            // Verify password
            var passwordResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
            if (passwordResult != PasswordVerificationResult.Success)
            {
                user.IncrementFailedLoginAttempts();
                await _userRepository.UpdateAsync(user);

                await RecordFailedLoginAttempt(request.UsernameOrEmail, request.IpAddress, request.UserAgent,
                    LoginStatus.InvalidCredentials, user.Id);

                return new AuthResult { Success = false, Message = "Invalid credentials", IsLockedOut = user.IsLockedOut(), LockoutEnd = user.LockoutEnd };
            }

            // Check 2FA if enabled
            if (user.TwoFactorEnabled && string.IsNullOrEmpty(request.TwoFactorCode))
            {
                return new AuthResult { Success = false, Message = "Two-factor authentication required", RequiresTwoFactor = true };
            }

            if (user.TwoFactorEnabled && !ValidateTwoFactorCode(user.TwoFactorSecret, request.TwoFactorCode))
            {
                await RecordFailedLoginAttempt(request.UsernameOrEmail, request.IpAddress, request.UserAgent,
                    LoginStatus.InvalidCredentials, user.Id);
                return new AuthResult { Success = false, Message = "Invalid two-factor code" };
            }

            // Update last login
            user.UpdateLastLogin();
            await _userRepository.UpdateAsync(user);

            // Get user roles and permissions
            var roles = await GetUserRolesAsync(user.Id);
            var permissions = await GetUserPermissionsAsync(user.Id);

            // Generate tokens
            var accessToken = _jwtService.GenerateAccessToken(user.Id, user.Username, user.Email, roles, permissions);
            var refreshToken = _jwtService.GenerateRefreshToken();

            // Update refresh token
            user.UpdateRefreshToken(refreshToken, DateTime.UtcNow.AddDays(7));
            await _userRepository.UpdateAsync(user);

            // Create session
            var session = await CreateSessionAsync(user.Id, request.IpAddress, request.UserAgent);

            // Record successful login
            await RecordLoginAttempt(request.UsernameOrEmail, request.IpAddress, request.UserAgent,
                LoginStatus.Success, user.Id);

            var userDto = MapToUserDTO(user, roles, permissions);

            return new AuthResult
            {
                Success = true,
                Message = "Login successful",
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                User = userDto
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for user: {Username}", request.UsernameOrEmail);
            return new AuthResult { Success = false, Message = "An error occurred during login" };
        }
    }

    public async Task<AuthResult> RegisterAsync(RegisterRequest request)
    {
        try
        {
            // Validate passwords match
            if (request.Password != request.ConfirmPassword)
            {
                return new AuthResult { Success = false, Message = "Passwords do not match" };
            }

            // Check if username or email already exists
            if (await _userRepository.UsernameExistsAsync(request.Username))
            {
                return new AuthResult { Success = false, Message = "Username already exists" };
            }

            if (await _userRepository.EmailExistsAsync(request.Email))
            {
                return new AuthResult { Success = false, Message = "Email already exists" };
            }

            // Hash password
            var passwordHash = _passwordHasher.HashPassword(null!, request.Password);

            // Create user
            var user = new User(request.Username, request.Email, passwordHash, request.FirstName, request.LastName, request.PhoneNumber, request.Address);

            // Set project-specific data
            user.SetProjectData(new { ProjectType = request.ProjectType, Data = request.ProjectData });

            // Add default role (Member)
            var memberRole = await _roleRepository.GetByNameAsync(DefaultRoles.Member);
            if (memberRole != null)
            {
                await _roleRepository.AssignRoleToUserAsync(user.Id, memberRole.Id, "System");
            }

            // Save user
            await _userRepository.AddAsync(user);

            // Get user roles and permissions
            var roles = await GetUserRolesAsync(user.Id);
            var permissions = await GetUserPermissionsAsync(user.Id);

            // Generate tokens
            var accessToken = _jwtService.GenerateAccessToken(user.Id, user.Username, user.Email, roles, permissions);
            var refreshToken = _jwtService.GenerateRefreshToken();

            // Update refresh token
            user.UpdateRefreshToken(refreshToken, DateTime.UtcNow.AddDays(7));
            await _userRepository.UpdateAsync(user);

            var userDto = MapToUserDTO(user, roles, permissions);

            return new AuthResult
            {
                Success = true,
                Message = "Registration successful",
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                User = userDto
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration for user: {Username}", request.Username);
            return new AuthResult { Success = false, Message = "An error occurred during registration" };
        }
    }

    public async Task<AuthResult> RefreshTokenAsync(RefreshTokenRequest request)
    {
        try
        {
            // Get user by refresh token
            var user = await _userRepository.GetByRefreshTokenAsync(request.RefreshToken);
            if (user == null)
            {
                return new AuthResult { Success = false, Message = "Invalid refresh token" };
            }

            // Validate access token
            var principal = _jwtService.GetPrincipalFromExpiredToken(request.AccessToken);
            if (principal == null)
            {
                return new AuthResult { Success = false, Message = "Invalid access token" };
            }

            // Get user ID from token
            var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || int.Parse(userIdClaim.Value) != user.Id)
            {
                return new AuthResult { Success = false, Message = "Token mismatch" };
            }

            // Check if user can login
            if (!user.CanLogin())
            {
                return new AuthResult { Success = false, Message = "Account is not active" };
            }

            // Get user roles and permissions
            var roles = await GetUserRolesAsync(user.Id);
            var permissions = await GetUserPermissionsAsync(user.Id);

            // Generate new tokens
            var accessToken = _jwtService.GenerateAccessToken(user.Id, user.Username, user.Email, roles, permissions);
            var refreshToken = _jwtService.GenerateRefreshToken();

            // Update refresh token
            user.UpdateRefreshToken(refreshToken, DateTime.UtcNow.AddDays(7));
            await _userRepository.UpdateAsync(user);

            var userDto = MapToUserDTO(user, roles, permissions);

            return new AuthResult
            {
                Success = true,
                Message = "Token refreshed successfully",
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                User = userDto
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during token refresh");
            return new AuthResult { Success = false, Message = "An error occurred during token refresh" };
        }
    }

    public async Task<bool> LogoutAsync(string token)
    {
        try
        {
            var session = await GetSessionAsync(token);
            if (session != null)
            {
                return await RevokeSessionAsync(token);
            }

            // If no session found, try to get user from token and clear refresh token
            var userId = _jwtService.GetUserIdFromToken(token);
            if (!string.IsNullOrEmpty(userId) && int.TryParse(userId, out var userIdInt))
            {
                var user = await _userRepository.GetByIdAsync(userIdInt);
                if (user != null)
                {
                    user.ClearRefreshToken();
                    await _userRepository.UpdateAsync(user);
                    return true;
                }
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during logout");
            return false;
        }
    }

    public async Task<bool> LogoutAllAsync(int userId)
    {
        try
        {
            return await _userRepository.RevokeAllSessionsAsync(userId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during logout all devices for user: {UserId}", userId);
            return false;
        }
    }

    public async Task<bool> ChangePasswordAsync(ChangePasswordRequest request)
    {
        try
        {
            // Get current user from token (you'll need to implement this)
            // For now, we'll need the user ID from somewhere else
            // This would typically be called from a controller with the current user context

            // This is a placeholder - you'll need to implement getting the current user
            throw new NotImplementedException("ChangePasswordAsync needs current user context");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during password change");
            return false;
        }
    }

    public async Task<bool> ResetPasswordAsync(ResetPasswordRequest request)
    {
        try
        {
            // Find user by email
            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null)
            {
                return false; // Don't reveal that email doesn't exist
            }

            // Validate reset token (you'll need to implement token validation)
            // For now, assume token is valid

            // Hash new password
            var newPasswordHash = _passwordHasher.HashPassword(null!, request.NewPassword);

            // Update password
            user.ChangePassword(newPasswordHash);
            user.ResetFailedLoginAttempts();
            await _userRepository.UpdateAsync(user);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during password reset");
            return false;
        }
    }

    public async Task<bool> VerifyEmailAsync(string token)
    {
        try
        {
            // Find user by email verification token (you'll need to add this field to User entity)
            // For now, this is a placeholder
            throw new NotImplementedException("VerifyEmailAsync needs token storage implementation");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during email verification");
            return false;
        }
    }

    public async Task<bool> VerifyPhoneAsync(string code)
    {
        try
        {
            // Implement phone verification logic
            throw new NotImplementedException("VerifyPhoneAsync needs implementation");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during phone verification");
            return false;
        }
    }

    public async Task<bool> EnableTwoFactorAsync(int userId)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return false;

            var secret = GenerateTwoFactorSecret();
            user.EnableTwoFactor(secret);
            await _userRepository.UpdateAsync(user);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error enabling 2FA for user: {UserId}", userId);
            return false;
        }
    }

    public async Task<string> GenerateTwoFactorSecretAsync(int userId)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return string.Empty;

            return GenerateTwoFactorSecret();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating 2FA secret for user: {UserId}", userId);
            return string.Empty;
        }
    }

    public async Task<bool> ValidateTwoFactorAsync(int userId, string code)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || !user.TwoFactorEnabled) return false;

            return ValidateTwoFactorCode(user.TwoFactorSecret, code);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating 2FA for user: {UserId}", userId);
            return false;
        }
    }

    public async Task<User?> GetCurrentUserAsync(string token)
    {
        try
        {
            var userId = _jwtService.GetUserIdFromToken(token);
            if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out var userIdInt))
                return null;

            return await _userRepository.GetByIdAsync(userIdInt);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting current user from token");
            return null;
        }
    }

    public async Task<bool> HasPermissionAsync(int userId, string permission)
    {
        try
        {
            var permissions = await GetUserPermissionsAsync(userId);
            return permissions.Contains(permission);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking permission for user: {UserId}", userId);
            return false;
        }
    }

    public async Task<bool> HasRoleAsync(int userId, string role)
    {
        try
        {
            var roles = await GetUserRolesAsync(userId);
            return roles.Contains(role);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking role for user: {UserId}", userId);
            return false;
        }
    }

    public async Task<IReadOnlyList<string>> GetUserPermissionsAsync(int userId)
    {
        try
        {
            var permissions = await _permissionRepository.GetPermissionsByUserAsync(userId);
            return permissions.Select(p => p.Name).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting permissions for user: {UserId}", userId);
            return new List<string>();
        }
    }

    public async Task<IReadOnlyList<string>> GetUserRolesAsync(int userId)
    {
        try
        {
            var userRoles = await _context.UserRoles
                .Where(ur => ur.UserId == userId && ur.IsValid())
                .Select(ur => ur.Role.Name)
                .ToListAsync();

            return userRoles;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting roles for user: {UserId}", userId);
            return new List<string>();
        }
    }

    public async Task<UserSession?> GetSessionAsync(string token)
    {
        try
        {
            var sessionToken = _jwtService.GetUserIdFromToken(token);
            if (string.IsNullOrEmpty(sessionToken)) return null;

            return await _context.UserSessions
                .FirstOrDefaultAsync(s => s.SessionToken == token && s.IsValid());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting session from token");
            return null;
        }
    }

    public async Task<UserSession> CreateSessionAsync(int userId, string ipAddress, string userAgent)
    {
        try
        {
            var sessionToken = Guid.NewGuid().ToString();
            var refreshToken = _jwtService.GenerateRefreshToken();

            var session = new UserSession(userId, sessionToken, refreshToken, ipAddress, userAgent);
            await _context.UserSessions.AddAsync(session);
            await _context.SaveChangesAsync();

            return session;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating session for user: {UserId}", userId);
            throw;
        }
    }

    public async Task<bool> RevokeSessionAsync(string token)
    {
        try
        {
            var session = await GetSessionAsync(token);
            if (session == null) return false;

            session.Revoke();
            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error revoking session");
            return false;
        }
    }

    public async Task<bool> RevokeAllUserSessionsAsync(int userId)
    {
        try
        {
            return await _userRepository.RevokeAllSessionsAsync(userId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error revoking all sessions for user: {UserId}", userId);
            return false;
        }
    }

    public async Task<IReadOnlyList<UserSession>> GetUserSessionsAsync(int userId)
    {
        try
        {
            return await _userRepository.GetActiveSessionsAsync(userId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting sessions for user: {UserId}", userId);
            return new List<UserSession>();
        }
    }

    public async Task<LoginHistoryResult> RecordLoginAttemptAsync(LoginAttemptRequest request)
    {
        try
        {
            var userId = request.UserId ?? 0;
            var loginHistory = new UserLoginHistory(userId, request.IpAddress,
                request.UserAgent, request.Status, request.FailureReason);

            await _context.UserLoginHistories.AddAsync(loginHistory);
            await _context.SaveChangesAsync();

            // Check if user is locked out
            if (userId > 0)
            {
                var user = await _userRepository.GetByIdAsync(userId);
                if (user != null)
                {
                    return new LoginHistoryResult
                    {
                        Success = true,
                        IsLockedOut = user.IsLockedOut(),
                        LockoutEnd = user.LockoutEnd
                    };
                }
            }

            return new LoginHistoryResult { Success = true };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error recording login attempt");
            return new LoginHistoryResult { Success = false, Message = "Error recording login attempt" };
        }
    }

    private async Task RecordFailedLoginAttempt(string usernameOrEmail, string ipAddress, string userAgent,
        LoginStatus status, int? userId = null)
    {
        try
        {
            var loginHistory = new UserLoginHistory(userId ?? 0, ipAddress, userAgent, status, $"Username/Email: {usernameOrEmail}");
            await _context.UserLoginHistories.AddAsync(loginHistory);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error recording failed login attempt");
        }
    }

    private async Task RecordLoginAttempt(string usernameOrEmail, string ipAddress, string userAgent,
        LoginStatus status, int userId)
    {
        try
        {
            var loginHistory = new UserLoginHistory(userId, ipAddress, userAgent, status);
            await _context.UserLoginHistories.AddAsync(loginHistory);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error recording login attempt");
        }
    }

    private UserDTO MapToUserDTO(User user, IEnumerable<string> roles, IEnumerable<string> permissions)
    {
        var projectData = user.GetProjectData<object>();

        return new UserDTO
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber,
            Address = user.Address,
            ProfilePicture = user.ProfilePicture,
            IsActive = user.IsActive,
            LastLogin = user.LastLogin,
            EmailVerified = user.IsEmailVerified(),
            PhoneVerified = user.IsPhoneVerified(),
            TwoFactorEnabled = user.TwoFactorEnabled,
            Roles = roles.ToList(),
            Permissions = permissions.ToList(),
            ProjectType = projectData?.GetType().GetProperty("ProjectType")?.GetValue(projectData)?.ToString() ?? "",
            ProjectData = projectData
        };
    }

    private string GenerateTwoFactorSecret()
    {
        return Guid.NewGuid().ToString("N")[..16]; // Simple implementation
    }

    private bool ValidateTwoFactorCode(string secret, string code)
    {
        // Simple validation - in production, use proper TOTP library
        return code == "123456"; // Placeholder
    }
}
