using Microsoft.AspNetCore.Mvc;
using Shared.Auth.Services;
using Shared.Auth.Domain.DTOs;
using Shared.Auth.Domain.Interfaces;
using Shared.Auth.Middleware;

namespace DoEcommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SharedAuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IJwtService _jwtService;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<SharedAuthController> _logger;

    public SharedAuthController(
        IAuthService authService,
        IJwtService jwtService,
        IUserRepository userRepository,
        ILogger<SharedAuthController> logger)
    {
        _authService = authService;
        _jwtService = jwtService;
        _userRepository = userRepository;
        _logger = logger;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var result = await _authService.LoginAsync(request);
            
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(new { Message = result.Message });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for user: {Username}", request.UsernameOrEmail);
            return StatusCode(500, new { Message = "An error occurred during login" });
        }
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            // Set project type for DoEcommerce
            request.ProjectType = "DoEcommerce";
            
            var result = await _authService.RegisterAsync(request);
            
            if (result.Success)
            {
                return CreatedAtAction(nameof(Login), new { }, result);
            }
            else
            {
                return BadRequest(new { Message = result.Message });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration for user: {Username}", request.Username);
            return StatusCode(500, new { Message = "An error occurred during registration" });
        }
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var result = await _authService.RefreshTokenAsync(request);
            
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(new { Message = result.Message });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during token refresh");
            return StatusCode(500, new { Message = "An error occurred during token refresh" });
        }
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] LogoutRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var token = request.Token ?? Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var result = await _authService.LogoutAsync(token);
            
            if (result)
            {
                return Ok(new { Message = "Logged out successfully" });
            }
            else
            {
                return BadRequest(new { Message = "Logout failed" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during logout");
            return StatusCode(500, new { Message = "An error occurred during logout" });
        }
    }

    [HttpPost("logout-all")]
    public async Task<IActionResult> LogoutAll()
    {
        try
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var result = await _authService.LogoutAllAsync(userId.Value);
            
            if (result)
            {
                return Ok(new { Message = "Logged out from all devices successfully" });
            }
            else
            {
                return BadRequest(new { Message = "Logout failed" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during logout all devices");
            return StatusCode(500, new { Message = "An error occurred during logout" });
        }
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var result = await _authService.ChangePasswordAsync(request);
            
            if (result)
            {
                return Ok(new { Message = "Password changed successfully" });
            }
            else
            {
                return BadRequest(new { Message = "Password change failed" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during password change");
            return StatusCode(500, new { Message = "An error occurred during password change" });
        }
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var result = await _authService.ResetPasswordAsync(request);
            
            if (result)
            {
                return Ok(new { Message = "Password reset successfully" });
            }
            else
            {
                return BadRequest(new { Message = "Password reset failed" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during password reset");
            return StatusCode(500, new { Message = "An error occurred during password reset" });
        }
    }

    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        try
        {
            var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var user = await _authService.GetCurrentUserAsync(token);
            
            if (user == null)
                return Unauthorized();

            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user profile");
            return StatusCode(500, new { Message = "An error occurred while getting profile" });
        }
    }

    [HttpGet("permissions")]
    public async Task<IActionResult> GetUserPermissions()
    {
        try
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var permissions = await _authService.GetUserPermissionsAsync(userId.Value);
            return Ok(permissions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user permissions");
            return StatusCode(500, new { Message = "An error occurred while getting permissions" });
        }
    }

    [HttpGet("roles")]
    public async Task<IActionResult> GetUserRoles()
    {
        try
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var roles = await _authService.GetUserRolesAsync(userId.Value);
            return Ok(roles);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user roles");
            return StatusCode(500, new { Message = "An error occurred while getting roles" });
        }
    }

    [HttpGet("sessions")]
    public async Task<IActionResult> GetUserSessions()
    {
        try
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var sessions = await _authService.GetUserSessionsAsync(userId.Value);
            return Ok(sessions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user sessions");
            return StatusCode(500, new { Message = "An error occurred while getting sessions" });
        }
    }

    [HttpPost("revoke-session/{sessionToken}")]
    public async Task<IActionResult> RevokeSession(string sessionToken)
    {
        try
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var result = await _authService.RevokeSessionAsync(sessionToken);
            
            if (result)
            {
                return Ok(new { Message = "Session revoked successfully" });
            }
            else
            {
                return BadRequest(new { Message = "Session revocation failed" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error revoking session");
            return StatusCode(500, new { Message = "An error occurred while revoking session" });
        }
    }

    [HttpPost("verify-email/{token}")]
    public async Task<IActionResult> VerifyEmail(string token)
    {
        try
        {
            var result = await _authService.VerifyEmailAsync(token);
            
            if (result)
            {
                return Ok(new { Message = "Email verified successfully" });
            }
            else
            {
                return BadRequest(new { Message = "Email verification failed" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during email verification");
            return StatusCode(500, new { Message = "An error occurred during email verification" });
        }
    }

    [HttpPost("verify-phone")]
    public async Task<IActionResult> VerifyPhone([FromBody] VerifyPhoneRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var result = await _authService.VerifyPhoneAsync(request.Code);
            
            if (result)
            {
                return Ok(new { Message = "Phone verified successfully" });
            }
            else
            {
                return BadRequest(new { Message = "Phone verification failed" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during phone verification");
            return StatusCode(500, new { Message = "An error occurred during phone verification" });
        }
    }

    private int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        return userIdClaim != null ? int.Parse(userIdClaim.Value) : null;
    }
}

// Additional DTOs for DoEcommerce
public class LogoutRequest
{
    public string Token { get; set; } = string.Empty;
}

public class VerifyPhoneRequest
{
    public string Code { get; set; } = string.Empty;
}
