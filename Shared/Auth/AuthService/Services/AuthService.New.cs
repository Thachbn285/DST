using System.Security.Cryptography;
using System.Text;
using AuthService.Domain.Entities;
using AuthService.Domain.DTOs;

namespace AuthService.Services;

public class AuthService : IAuthService
{
    private readonly IJwtService _jwtService;
    private readonly ILogger<AuthService> _logger;
    private readonly Dictionary<int, User> _users; // In-memory storage for demo
    private readonly Dictionary<string, UserSession> _sessions; // In-memory sessions
    private readonly Dictionary<int, UserLoginHistory> _loginHistory; // In-memory login history

    public AuthService(IJwtService jwtService, ILogger<AuthService> logger)
    {
        _jwtService = jwtService;
        _logger = logger;
        
        // Initialize with sample users
        _users = new Dictionary<int, User>
        {
            {
                1,
                new User("admin", "admin@example.com", HashPassword("admin123"), "Admin", "User")
                {
                    Id = 1
                }
            },
            {
                2,
                new User("user", "user@example.com", HashPassword("user123"), "Regular", "User")
                {
                    Id = 2
                }
            }
        };
        
        _sessions = new Dictionary<string, UserSession>();
        _loginHistory = new Dictionary<int, UserLoginHistory>();
    }

    public async Task<AuthResult> LoginAsync(LoginRequest request)
    {
        try
        {
            _logger.LogInformation($"Login attempt for user: {request.UsernameOrEmail}");

            var user = _users.Values.FirstOrDefault(u => 
                u.Username.Equals(request.UsernameOrEmail, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Equals(request.UsernameOrEmail, StringComparison.OrdinalIgnoreCase));

            if (user == null || !VerifyPassword(request.Password, user.PasswordHash))
            {
                await RecordLoginAttemptAsync(new LoginAttemptRequest
                {
                    UsernameOrEmail = request.UsernameOrEmail,
                    IpAddress = request.IpAddress,
                    UserAgent = request.UserAgent,
                    Status = LoginStatus.Failed,
                    FailureReason = "Invalid credentials"
                });

                _logger.LogWarning($"Login failed for user: {request.UsernameOrEmail}");
                return new AuthResult
                {
                    Success = false,
                    Message = "Invalid username or password"
                };
            }

            if (!user.CanLogin())
            {
                var status = user.IsLockedOut() ? LoginStatus.LockedOut : LoginStatus.AccountDisabled;
                await RecordLoginAttemptAsync(new LoginAttemptRequest
                {
                    UsernameOrEmail = request.UsernameOrEmail,
                    IpAddress = request.IpAddress,
                    UserAgent = request.UserAgent,
                    Status = status,
                    FailureReason = user.IsLockedOut() ? "Account locked out" : "Account disabled",
                    UserId = user.Id
                });

                _logger.LogWarning($"Login attempted for inactive/locked user: {request.UsernameOrEmail}");
                return new AuthResult
                {
                    Success = false,
                    Message = user.IsLockedOut() ? "Account is locked out" : "User account is inactive"
                };
            }

            // Handle Two Factor Authentication
            if (user.TwoFactorEnabled && string.IsNullOrEmpty(request.TwoFactorCode))
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Two-factor authentication required",
                    RequiresTwoFactor = true,
                    TwoFactorSecret = user.TwoFactorSecret
                };
            }

            if (user.TwoFactorEnabled && !ValidateTwoFactorAsync(user.Id, request.TwoFactorCode).Result)
            {
                await RecordLoginAttemptAsync(new LoginAttemptRequest
                {
                    UsernameOrEmail = request.UsernameOrEmail,
                    IpAddress = request.IpAddress,
                    UserAgent = request.UserAgent,
                    Status = LoginStatus.Failed,
                    FailureReason = "Invalid two-factor code",
                    UserId = user.Id
                });

                return new AuthResult
                {
                    Success = false,
                    Message = "Invalid two-factor authentication code"
                };
            }

            var (accessToken, refreshToken) = _jwtService.GenerateTokenPair(user);
            user.UpdateRefreshToken(refreshToken, DateTime.UtcNow.AddDays(7));
            user.UpdateLastLogin();

            // Create session
            var session = CreateSessionAsync(user.Id, request.IpAddress, request.UserAgent).Result;
            
            // Record successful login
            await RecordLoginAttemptAsync(new LoginAttemptRequest
            {
                UsernameOrEmail = request.UsernameOrEmail,
                IpAddress = request.IpAddress,
                UserAgent = request.UserAgent,
                Status = LoginStatus.Success,
                UserId = user.Id
            });

            _logger.LogInformation($"Login successful for user: {request.UsernameOrEmail}");

            return new AuthResult
            {
                Success = true,
                Message = "Login successful",
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                User = MapToUserDTO(user),
                RequiresTwoFactor = false
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error during login for user: {request.UsernameOrEmail}");
            return new AuthResult
            {
                Success = false,
                Message = "An error occurred during login"
            };
        }
    }

    public async Task<AuthResult> RegisterAsync(RegisterRequest request)
    {
        try
        {
            _logger.LogInformation($"Registration attempt for user: {request.Username}");

            // Validate request
            if (request.Password != request.ConfirmPassword)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Passwords do not match"
                };
            }

            // Check if user already exists
            if (_users.Values.Any(u => u.Username.Equals(request.Username, StringComparison.OrdinalIgnoreCase)))
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Username already exists"
                };
            }

            if (_users.Values.Any(u => u.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase)))
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Email already exists"
                };
            }

            // Create new user
            var user = new User(
                request.Username,
                request.Email,
                HashPassword(request.Password),
                request.FirstName,
                request.LastName
            );

            user.UpdateProfile(request.FirstName, request.LastName, request.PhoneNumber, request.Address);
            
            // Set project-specific data
            if (!string.IsNullOrEmpty(request.ProjectData))
            {
                user.UpdateProjectData(request.ProjectData);
            }

            // Assign default role
            var userId = _users.Keys.Max() + 1;
            user.GetType().GetProperty("Id")?.SetValue(user, userId);

            _users[userId] = user;

            _logger.LogInformation($"Registration successful for user: {request.Username}");

            // Auto-login after registration
            var loginRequest = new LoginRequest
            {
                UsernameOrEmail = request.Username,
                Password = request.Password,
                IpAddress = "",
                UserAgent = ""
            };

            return await LoginAsync(loginRequest);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error during registration for user: {request.Username}");
            return new AuthResult
            {
                Success = false,
                Message = "An error occurred during registration"
            };
        }
    }

    public async Task<AuthResult> RefreshTokenAsync(RefreshTokenRequest request)
    {
        try
        {
            var user = _users.Values.FirstOrDefault(u => u.RefreshToken == request.RefreshToken);
            
            if (user == null || user.RefreshTokenExpiry < DateTime.UtcNow)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Invalid or expired refresh token"
                };
            }

            var (accessToken, refreshToken) = _jwtService.GenerateTokenPair(user);
            user.UpdateRefreshToken(refreshToken, DateTime.UtcNow.AddDays(7));

            return new AuthResult
            {
                Success = true,
                Message = "Token refreshed successfully",
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                User = MapToUserDTO(user)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during token refresh");
            return new AuthResult
            {
                Success = false,
                Message = "An error occurred during token refresh"
            };
        }
    }

    public async Task<bool> LogoutAsync(string token)
    {
        try
        {
            var session = _sessions.Values.FirstOrDefault(s => s.SessionToken == token);
            if (session != null)
            {
                session.Revoke();
                _sessions.Remove(token);
            }

            var user = _users.Values.FirstOrDefault(u => u.RefreshToken == token);
            if (user != null)
            {
                user.ClearRefreshToken();
            }

            return true;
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
            var user = _users.Values.FirstOrDefault(u => u.Id == userId);
            if (user != null)
            {
                user.ClearRefreshToken();
                
                // Revoke all sessions for this user
                var userSessions = _sessions.Values.Where(s => s.UserId == userId).ToList();
                foreach (var session in userSessions)
                {
                    session.Revoke();
                    _sessions.Remove(session.SessionToken);
                }
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error during logout all for user: {userId}");
            return false;
        }
    }

    public async Task<bool> ChangePasswordAsync(ChangePasswordRequest request)
    {
        try
        {
            // Implementation would need user identification from token
            // For now, this is a placeholder
            return true;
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
            // Implementation would need email verification
            // For now, this is a placeholder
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
        // Placeholder implementation
        return true;
    }

    public async Task<bool> VerifyPhoneAsync(string code)
    {
        // Placeholder implementation
        return true;
    }

    public async Task<bool> EnableTwoFactorAsync(int userId)
    {
        try
        {
            var user = _users.Values.FirstOrDefault(u => u.Id == userId);
            if (user != null)
            {
                var secret = GenerateTwoFactorSecretAsync(userId).Result;
                user.EnableTwoFactor(secret);
                return true;
            }
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error enabling 2FA for user: {userId}");
            return false;
        }
    }

    public async Task<string> GenerateTwoFactorSecretAsync(int userId)
    {
        // Generate a simple secret - in production, use a proper 2FA library
        return Guid.NewGuid().ToString("N")[..8];
    }

    public async Task<bool> ValidateTwoFactorAsync(int userId, string code)
    {
        try
        {
            var user = _users.Values.FirstOrDefault(u => u.Id == userId);
            if (user != null && user.TwoFactorEnabled)
            {
                // Simple validation - in production, use TOTP algorithm
                return user.TwoFactorSecret == code;
            }
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error validating 2FA for user: {userId}");
            return false;
        }
    }

    public async Task<User?> GetCurrentUserAsync(string token)
    {
        try
        {
            // Simple token validation - in production, use JWT validation
            var user = _users.Values.FirstOrDefault(u => u.RefreshToken == token);
            return user;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting current user");
            return null;
        }
    }

    public async Task<bool> HasPermissionAsync(int userId, string permission)
    {
        try
        {
            var user = _users.Values.FirstOrDefault(u => u.Id == userId);
            if (user == null) return false;

            // Check user permissions
            return GetUserPermissionsAsync(userId).Result.Contains(permission);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error checking permission for user: {userId}");
            return false;
        }
    }

    public async Task<bool> HasRoleAsync(int userId, string role)
    {
        try
        {
            var user = _users.Values.FirstOrDefault(u => u.Id == userId);
            if (user == null) return false;

            return GetUserRolesAsync(userId).Result.Contains(role);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error checking role for user: {userId}");
            return false;
        }
    }

    public async Task<IReadOnlyList<string>> GetUserPermissionsAsync(int userId)
    {
        try
        {
            var user = _users.Values.FirstOrDefault(u => u.Id == userId);
            if (user == null) return new List<string>();

            // For demo, return basic permissions based on username
            if (user.Username == "admin")
            {
                return new List<string> { "user.create", "user.read", "user.update", "user.delete", "system.config" };
            }

            return new List<string> { "user.read" };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error getting permissions for user: {userId}");
            return new List<string>();
        }
    }

    public async Task<IReadOnlyList<string>> GetUserRolesAsync(int userId)
    {
        try
        {
            var user = _users.Values.FirstOrDefault(u => u.Id == userId);
            if (user == null) return new List<string>();

            // For demo, return basic roles based on username
            if (user.Username == "admin")
            {
                return new List<string> { "Admin", "User" };
            }

            return new List<string> { "User" };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error getting roles for user: {userId}");
            return new List<string>();
        }
    }

    public async Task<UserSession?> GetSessionAsync(string token)
    {
        try
        {
            return _sessions.Values.FirstOrDefault(s => s.SessionToken == token);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting session");
            return null;
        }
    }

    public async Task<UserSession> CreateSessionAsync(int userId, string ipAddress, string userAgent)
    {
        try
        {
            var sessionToken = Guid.NewGuid().ToString();
            var refreshToken = Guid.NewGuid().ToString();
            
            var session = new UserSession(userId, sessionToken, refreshToken, ipAddress, userAgent);
            
            _sessions[sessionToken] = session;
            
            return session;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error creating session for user: {userId}");
            throw;
        }
    }

    public async Task<bool> RevokeSessionAsync(string token)
    {
        try
        {
            var session = _sessions.Values.FirstOrDefault(s => s.SessionToken == token);
            if (session != null)
            {
                session.Revoke();
                _sessions.Remove(token);
                return true;
            }
            return false;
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
            var userSessions = _sessions.Values.Where(s => s.UserId == userId).ToList();
            foreach (var session in userSessions)
            {
                session.Revoke();
                _sessions.Remove(session.SessionToken);
            }
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error revoking all sessions for user: {userId}");
            return false;
        }
    }

    public async Task<IReadOnlyList<UserSession>> GetUserSessionsAsync(int userId)
    {
        try
        {
            return _sessions.Values.Where(s => s.UserId == userId && s.IsValid()).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error getting sessions for user: {userId}");
            return new List<UserSession>();
        }
    }

    public async Task<LoginHistoryResult> RecordLoginAttemptAsync(LoginAttemptRequest request)
    {
        try
        {
            var history = new UserLoginHistory(
                request.UserId ?? 0,
                request.IpAddress,
                request.UserAgent,
                request.Status,
                request.FailureReason
            );

            // Store in memory (in production, save to database)
            var historyId = _loginHistory.Keys.Count > 0 ? _loginHistory.Keys.Max() + 1 : 1;
            history.GetType().GetProperty("Id")?.SetValue(history, historyId);
            _loginHistory[historyId] = history;

            // Check if user should be locked out
            if (request.Status == LoginStatus.Failed && request.UserId.HasValue)
            {
                var user = _users.Values.FirstOrDefault(u => u.Id == request.UserId.Value);
                if (user != null)
                {
                    user.IncrementFailedLoginAttempts();
                    
                    if (user.IsLockedOut())
                    {
                        return new LoginHistoryResult
                        {
                            Success = false,
                            Message = "Account locked out due to multiple failed attempts",
                            IsLockedOut = true,
                            LockoutEnd = user.LockoutEnd
                        };
                    }
                }
            }

            return new LoginHistoryResult
            {
                Success = true,
                Message = "Login attempt recorded",
                IsLockedOut = false
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error recording login attempt");
            return new LoginHistoryResult
            {
                Success = false,
                Message = "Error recording login attempt"
            };
        }
    }

    private UserDTO MapToUserDTO(User user)
    {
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
            Roles = GetUserRolesAsync(user.Id).Result.ToList(),
            Permissions = GetUserPermissionsAsync(user.Id).Result.ToList()
        };
    }

    private static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(hashedBytes);
    }

    private static bool VerifyPassword(string password, string hash)
    {
        return HashPassword(password) == hash;
    }
}
