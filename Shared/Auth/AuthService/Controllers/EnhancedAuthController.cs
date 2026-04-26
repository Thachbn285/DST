using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AuthService.Models;
using AuthService.Services;
using System.Security.Claims;

namespace AuthService.Controllers;

/// <summary>
/// Audit Controller - Quản lý audit logs (Chỉ Admin)
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
[Produces("application/json")]
public class AuditController : ControllerBase
{
    private readonly IAuditService _auditService;
    private readonly ILogger<AuditController> _logger;

    public AuditController(IAuditService auditService, ILogger<AuditController> logger)
    {
        _auditService = auditService;
        _logger = logger;
    }

    /// <summary>
    /// Lấy lịch sử hoạt động của người dùng
    /// </summary>
    /// <param name="userId">ID của người dùng</param>
    /// <returns>Danh sách audit logs</returns>
    [HttpGet("logs/{userId}")]
    [ProducesResponseType(typeof(List<AuditLog>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<AuditLog>>> GetUserAuditLogs(int userId, [FromQuery] int take = 50)
    {
        try
        {
            _logger.LogInformation($"Admin requested audit logs for user {userId}");
            var logs = await _auditService.GetUserAuditLogsAsync(userId, take);
            return Ok(logs);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting audit logs: {ex.Message}");
            return BadRequest(new { message = "Error retrieving audit logs" });
        }
    }
}

/// <summary>
/// Enhanced Auth Controller với Validation và Audit Logging
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EnhancedAuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IValidationService _validationService;
    private readonly IAuditService _auditService;
    private readonly IPermissionService _permissionService;
    private readonly ILogger<EnhancedAuthController> _logger;

    public EnhancedAuthController(
        IAuthService authService,
        IValidationService validationService,
        IAuditService auditService,
        IPermissionService permissionService,
        ILogger<EnhancedAuthController> logger)
    {
        _authService = authService;
        _validationService = validationService;
        _auditService = auditService;
        _permissionService = permissionService;
        _logger = logger;
    }

    /// <summary>
    /// Đăng nhập với validation
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new ErrorResponse
            {
                Code = "INVALID_REQUEST",
                Message = "Invalid login request"
            });
        }

        try
        {
            var response = await _authService.LoginAsync(request);

            // Log the attempt
            await _auditService.LogAuthenticationAsync(
                response.Token?.AccessToken != null ? 1 : 0,
                "LOGIN",
                response.Success ? null : response.Message,
                HttpContext);

            if (response.Success)
            {
                return Ok(response);
            }

            return BadRequest(new ErrorResponse
            {
                Code = "LOGIN_FAILED",
                Message = response.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Login error: {ex.Message}");
            return BadRequest(new ErrorResponse
            {
                Code = "LOGIN_ERROR",
                Message = "An error occurred during login"
            });
        }
    }

    /// <summary>
    /// Đăng ký với validation mạnh mẽ
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
    {
        try
        {
            // Validate fields
            var usernameValidation = _validationService.ValidateUsername(request.Username);
            if (!usernameValidation.IsValid)
            {
                return BadRequest(new ErrorResponse
                {
                    Code = "INVALID_USERNAME",
                    Message = "Username validation failed",
                    Errors = new Dictionary<string, string[]>
                    {
                        { "username", usernameValidation.Errors.ToArray() }
                    }
                });
            }

            var emailValidation = _validationService.ValidateEmail(request.Email);
            if (!emailValidation.IsValid)
            {
                return BadRequest(new ErrorResponse
                {
                    Code = "INVALID_EMAIL",
                    Message = "Email validation failed",
                    Errors = new Dictionary<string, string[]>
                    {
                        { "email", emailValidation.Errors.ToArray() }
                    }
                });
            }

            var passwordValidation = _validationService.ValidatePassword(request.Password);
            if (!passwordValidation.IsValid)
            {
                return BadRequest(new ErrorResponse
                {
                    Code = "WEAK_PASSWORD",
                    Message = "Password does not meet requirements",
                    Errors = new Dictionary<string, string[]>
                    {
                        { "password", passwordValidation.Errors.ToArray() }
                    }
                });
            }

            if (request.Password != request.ConfirmPassword)
            {
                return BadRequest(new ErrorResponse
                {
                    Code = "PASSWORD_MISMATCH",
                    Message = "Passwords do not match"
                });
            }

            // Register user
            var loginRequest = new LoginRequest
            {
                Username = request.Username,
                Password = request.Password
            };

            var response = await _authService.RegisterAsync(loginRequest, request.Email, UserRole.User);

            if (response.Success)
            {
                _logger.LogInformation($"New user registered: {request.Username}");
                return Ok(response);
            }

            return BadRequest(new ErrorResponse
            {
                Code = "REGISTRATION_FAILED",
                Message = response.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Registration error: {ex.Message}");
            return BadRequest(new ErrorResponse
            {
                Code = "REGISTRATION_ERROR",
                Message = "An error occurred during registration"
            });
        }
    }

    /// <summary>
    /// Refresh token với validation
    /// </summary>
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        if (string.IsNullOrEmpty(request.RefreshToken))
        {
            return BadRequest(new ErrorResponse
            {
                Code = "MISSING_TOKEN",
                Message = "Refresh token is required"
            });
        }

        var response = await _authService.RefreshTokenAsync(request.RefreshToken);
        if (response.Success)
        {
            return Ok(response);
        }

        return Unauthorized(new ErrorResponse
        {
            Code = "INVALID_TOKEN",
            Message = response.Message
        });
    }

    /// <summary>
    /// Đăng xuất
    /// </summary>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> Logout()
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized(new ErrorResponse
                {
                    Code = "INVALID_TOKEN",
                    Message = "Invalid token"
                });
            }

            var response = await _authService.LogoutAsync(userId);
            await _auditService.LogAuthenticationAsync(userId, "LOGOUT", null, HttpContext);

            return Ok(new { message = response.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Logout error: {ex.Message}");
            return BadRequest(new ErrorResponse
            {
                Code = "LOGOUT_ERROR",
                Message = "An error occurred during logout"
            });
        }
    }

    /// <summary>
    /// Verify token status
    /// </summary>
    [HttpPost("verify")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<object> VerifyToken([FromBody] string token)
    {
        if (string.IsNullOrEmpty(token))
        {
            return BadRequest(new { isValid = false, message = "Token is required" });
        }

        // Extract token from "Bearer {token}" format if needed
        if (token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            token = token[7..];
        }

        // This would typically use IJwtService to validate
        return Ok(new { isValid = User.Identity?.IsAuthenticated ?? false });
    }
}
