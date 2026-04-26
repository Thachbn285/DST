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
                    ExpiresIn = 15 * 60
                },
                User = MapToUserInfo(user)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during login: {ex.Message}");
            return new Models.AuthResponse
            {
                Success = false,
                Message = "An error occurred during login"
            };
        }
    }

    public async Task<Models.AuthResponse> RegisterAsync(Models.LoginRequest request, string email, string role = "User")
    {
        try
        {
            _logger.LogInformation($"Registration attempt for user: {request.Username}");

            if (_users.Values.Any(u => u.Username == request.Username))
            {
                _logger.LogWarning($"Registration failed: Username already exists - {request.Username}");
                return new Models.AuthResponse
                {
                    Success = false,
                    Message = "Username already exists"
                };
            }

            if (_users.Values.Any(u => u.Email == email))
            {
                _logger.LogWarning($"Registration failed: Email already exists - {email}");
                return new Models.AuthResponse
                {
                    Success = false,
                    Message = "Email already exists"
                };
            }

            var newUser = new Models.User
            {
                Id = _users.Keys.Max() + 1,
                Username = request.Username,
                Email = email,
                PasswordHash = HashPassword(request.Password),
                Role = role,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _users.Add(newUser.Id, newUser);

            var (accessToken, refreshToken) = _jwtService.GenerateTokenPair(newUser);
            newUser.RefreshToken = refreshToken;
            newUser.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);

            _logger.LogInformation($"Registration successful for user: {request.Username}");

            return new Models.AuthResponse
            {
                Success = true,
                Message = "Registration successful",
                Token = new Models.TokenResponse
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(15),
                    ExpiresIn = 15 * 60
                },
                User = MapToUserInfo(newUser)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during registration: {ex.Message}");
            return new Models.AuthResponse
            {
                Success = false,
                Message = "An error occurred during registration"
            };
        }
    }

    public async Task<Models.AuthResponse> RefreshTokenAsync(string refreshToken)
    {
        try
        {
            _logger.LogInformation("Refresh token attempt");

            var user = _users.Values.FirstOrDefault(u => u.RefreshToken == refreshToken);
            if (user == null || user.RefreshTokenExpiry < DateTime.UtcNow)
            {
                _logger.LogWarning("Refresh token invalid or expired");
                return new Models.AuthResponse
                {
                    Success = false,
                    Message = "Invalid or expired refresh token"
                };
            }

            var (newAccessToken, newRefreshToken) = _jwtService.GenerateTokenPair(user);
            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);

            _logger.LogInformation($"Token refreshed successfully for user: {user.Username}");

            return new Models.AuthResponse
            {
                Success = true,
                Message = "Token refreshed successfully",
                Token = new Models.TokenResponse
                {
                    AccessToken = newAccessToken,
                    RefreshToken = newRefreshToken,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(15),
                    ExpiresIn = 15 * 60
                },
                User = MapToUserInfo(user)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error refreshing token: {ex.Message}");
            return new Models.AuthResponse
            {
                Success = false,
                Message = "An error occurred during token refresh"
            };
        }
    }

    public async Task<Models.AuthResponse> LogoutAsync(int userId)
    {
        try
        {
            _logger.LogInformation($"Logout attempt for user ID: {userId}");

            if (_users.TryGetValue(userId, out var user))
            {
                user.RefreshToken = null;
                user.RefreshTokenExpiry = null;
                _logger.LogInformation($"Logout successful for user: {user.Username}");
                return new Models.AuthResponse
                {
                    Success = true,
                    Message = "Logout successful"
                };
            }

            return new Models.AuthResponse
            {
                Success = false,
                Message = "User not found"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during logout: {ex.Message}");
            return new Models.AuthResponse
            {
                Success = false,
                Message = "An error occurred during logout"
            };
        }
    }

    public async Task<bool> ValidateUserAsync(int userId)
    {
        return _users.ContainsKey(userId) && _users[userId].IsActive;
    }

    public async Task<Models.UserInfo?> GetUserInfoAsync(int userId)
    {
        if (_users.TryGetValue(userId, out var user))
        {
            return MapToUserInfo(user);
        }
        return null;
    }

    private Models.UserInfo MapToUserInfo(Models.User user)
    {
        return new Models.UserInfo
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        };
    }

    private string HashPassword(string password)
    {
        using (var sha256 = SHA256.Create())
        {
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }

    private bool VerifyPassword(string password, string hash)
    {
        var hashOfInput = Convert.ToBase64String(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(password)));
        return hashOfInput == hash;
    }

    /// <summary>
    /// Lấy thông tin người dùng theo username
    /// </summary>
    public async Task<Models.UserInfo?> GetUserByUsernameAsync(string username)
    {
        var user = _users.Values.FirstOrDefault(u => u.Username == username);
        return user != null ? MapToUserInfo(user) : null;
    }

    /// <summary>
    /// Kiểm tra xem username đã tồn tại chưa
    /// </summary>
    public async Task<bool> UsernameExistsAsync(string username)
    {
        return _users.Values.Any(u => u.Username == username);
    }

    /// <summary>
    /// Kiểm tra xem email đã tồn tại chưa
    /// </summary>
    public async Task<bool> EmailExistsAsync(string email)
    {
        return _users.Values.Any(u => u.Email == email);
    }

    /// <summary>
    /// Cập nhật thông tin người dùng
    /// </summary>
    public async Task<Models.AuthResponse> UpdateUserProfileAsync(int userId, Models.UpdateUserRequest request)
    {
        try
        {
            if (!_users.TryGetValue(userId, out var user))
            {
                return new Models.AuthResponse
                {
                    Success = false,
                    Message = "User not found"
                };
            }

            // Kiểm tra email không bị trùng
            if (!string.IsNullOrEmpty(request.Email) && request.Email != user.Email)
            {
                if (_users.Values.Any(u => u.Email == request.Email && u.Id != userId))
                {
                    return new Models.AuthResponse
                    {
                        Success = false,
                        Message = "Email already exists"
                    };
                }
                user.Email = request.Email;
            }

            // Đổi password nếu có
            if (!string.IsNullOrEmpty(request.NewPassword))
            {
                user.PasswordHash = HashPassword(request.NewPassword);
            }

            _logger.LogInformation($"User profile updated: {user.Username}");
            return new Models.AuthResponse
            {
                Success = true,
                Message = "Profile updated successfully",
                User = MapToUserInfo(user)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating user profile: {ex.Message}");
            return new Models.AuthResponse
            {
                Success = false,
                Message = "An error occurred while updating profile"
            };
        }
    }

    /// <summary>
    /// Đổi mật khẩu
    /// </summary>
    public async Task<Models.AuthResponse> ChangePasswordAsync(int userId, Models.ChangePasswordRequest request)
    {
        try
        {
            if (!_users.TryGetValue(userId, out var user))
            {
                return new Models.AuthResponse
                {
                    Success = false,
                    Message = "User not found"
                };
            }

            // Kiểm tra mật khẩu cũ
            if (!VerifyPassword(request.OldPassword, user.PasswordHash))
            {
                _logger.LogWarning($"Old password incorrect for user: {user.Username}");
                return new Models.AuthResponse
                {
                    Success = false,
                    Message = "Old password is incorrect"
                };
            }

            // Cập nhật mật khẩu mới
            user.PasswordHash = HashPassword(request.NewPassword);
            _logger.LogInformation($"Password changed for user: {user.Username}");

            return new Models.AuthResponse
            {
                Success = true,
                Message = "Password changed successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error changing password: {ex.Message}");
            return new Models.AuthResponse
            {
                Success = false,
                Message = "An error occurred while changing password"
            };
        }
    }

    /// <summary>
    /// Cấp quyền Admin cho người dùng
    /// </summary>
    public async Task<Models.AuthResponse> PromoteUserToAdminAsync(int userId)
    {
        try
        {
            if (!_users.TryGetValue(userId, out var user))
            {
                return new Models.AuthResponse
                {
                    Success = false,
                    Message = "User not found"
                };
            }

            if (user.Role == Models.UserRole.Admin)
            {
                return new Models.AuthResponse
                {
                    Success = false,
                    Message = "User is already an admin"
                };
            }

            user.Role = Models.UserRole.Admin;
            _logger.LogInformation($"User promoted to admin: {user.Username}");

            return new Models.AuthResponse
            {
                Success = true,
                Message = "User promoted to admin successfully",
                User = MapToUserInfo(user)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error promoting user to admin: {ex.Message}");
            return new Models.AuthResponse
            {
                Success = false,
                Message = "An error occurred while promoting user"
            };
        }
    }

    /// <summary>
    /// Xóa người dùng
    /// </summary>
    public async Task<Models.AuthResponse> DeleteUserAsync(int userId)
    {
        try
        {
            if (!_users.TryGetValue(userId, out var user))
            {
                return new Models.AuthResponse
                {
                    Success = false,
                    Message = "User not found"
                };
            }

            _users.Remove(userId);
            _logger.LogInformation($"User deleted: {user.Username}");

            return new Models.AuthResponse
            {
                Success = true,
                Message = "User deleted successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error deleting user: {ex.Message}");
            return new Models.AuthResponse
            {
                Success = false,
                Message = "An error occurred while deleting user"
            };
        }
    }

    /// <summary>
    /// Lấy tất cả người dùng
    /// </summary>
    public async Task<List<Models.UserInfo>> GetAllUsersAsync()
    {
        try
        {
            return _users.Values.Select(MapToUserInfo).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting all users: {ex.Message}");
            return new List<Models.UserInfo>();
        }
    }
}

