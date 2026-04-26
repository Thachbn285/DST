using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AuthService.Models;
using AuthService.Services;
using System.Security.Claims;

namespace AuthService.Controllers;

/// <summary>
/// Authentication Controller - Xử lý login, register, refresh token, logout
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Đăng nhập người dùng
    /// </summary>
    /// <remarks>
    /// Tài khoản mẫu:
    /// - Username: admin, Password: admin123 (Admin)
    /// - Username: user, Password: user123 (User)
    /// </remarks>
    /// <param name="request">Thông tin đăng nhập (username, password)</param>
    /// <returns>Access token, refresh token, user info</returns>
    /// <response code="200">Đăng nhập thành công</response>
    /// <response code="400">Tên đăng nhập hoặc mật khẩu không hợp lệ</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new AuthResponse
            {
                Success = false,
                Message = "Invalid request"
            });
        }

        var response = await _authService.LoginAsync(request);
        if (response.Success)
        {
            return Ok(response);
        }
        return BadRequest(response);
    }

    /// <summary>
    /// Đăng ký người dùng mới
    /// </summary>
    /// <param name="request">Thông tin đăng ký (username, password)</param>
    /// <param name="email">Email của người dùng</param>
    /// <returns>Access token, refresh token, user info</returns>
    /// <response code="200">Đăng ký thành công</response>
    /// <response code="400">Username hoặc email đã tồn tại</response>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AuthResponse>> Register(
        [FromBody] LoginRequest request,
        [FromQuery] string email)
    {
        if (!ModelState.IsValid || string.IsNullOrEmpty(email))
        {
            return BadRequest(new AuthResponse
            {
                Success = false,
                Message = "Invalid request"
            });
        }

        var response = await _authService.RegisterAsync(request, email, UserRole.User);
        if (response.Success)
        {
            return Ok(response);
        }
        return BadRequest(response);
    }

    /// <summary>
    /// Refresh access token bằng refresh token
    /// </summary>
    /// <param name="request">Refresh token</param>
    /// <returns>Access token và refresh token mới</returns>
    /// <response code="200">Refresh token thành công</response>
    /// <response code="401">Refresh token không hợp lệ hoặc hết hạn</response>
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        if (string.IsNullOrEmpty(request.RefreshToken))
        {
            return BadRequest(new AuthResponse
            {
                Success = false,
                Message = "Refresh token is required"
            });
        }

        var response = await _authService.RefreshTokenAsync(request.RefreshToken);
        if (response.Success)
        {
            return Ok(response);
        }
        return Unauthorized(response);
    }

    /// <summary>
    /// Đăng xuất người dùng
    /// </summary>
    /// <returns>Thông báo đăng xuất thành công</returns>
    /// <response code="200">Đăng xuất thành công</response>
    /// <response code="401">Không được xác thực</response>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Logout()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
        {
            return Unauthorized(new AuthResponse
            {
                Success = false,
                Message = "Invalid token"
            });
        }

        var response = await _authService.LogoutAsync(userId);
        return Ok(response);
    }

    /// <summary>
    /// Lấy thông tin người dùng hiện tại
    /// </summary>
    /// <returns>Thông tin người dùng</returns>
    /// <response code="200">Lấy thông tin thành công</response>
    /// <response code="401">Không được xác thực</response>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserInfo), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserInfo>> GetCurrentUser()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
        {
            return Unauthorized();
        }

        var user = await _authService.GetUserInfoAsync(userId);
        if (user == null)
        {
            return Unauthorized();
        }

        return Ok(user);
    }

    /// <summary>
    /// Kiểm tra trạng thái xác thực
    /// </summary>
    /// <returns>Thông tin xác thực</returns>
    /// <response code="200">Người dùng đã xác thực</response>
    /// <response code="401">Người dùng chưa xác thực</response>
    [HttpGet("check")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult CheckAuth()
    {
        var isAuthenticated = User.Identity?.IsAuthenticated ?? false;
        
        if (!isAuthenticated)
        {
            return Unauthorized(new { isAuthenticated = false });
        }

        return Ok(new
        {
            isAuthenticated = true,
            username = User.FindFirst(ClaimTypes.Name)?.Value,
            role = User.FindFirst(ClaimTypes.Role)?.Value,
            email = User.FindFirst(ClaimTypes.Email)?.Value
        });
    }
}

/// <summary>
/// Admin Controller - Chỉ Admin mới có thể truy cập
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
[Produces("application/json")]
public class AdminController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AdminController> _logger;

    public AdminController(IAuthService authService, ILogger<AdminController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Lấy tất cả người dùng (Chỉ Admin)
    /// </summary>
    /// <returns>Danh sách người dùng</returns>
    /// <response code="200">Lấy danh sách thành công</response>
    /// <response code="403">Không có quyền truy cập</response>
    [HttpGet("users")]
    [ProducesResponseType(typeof(List<UserInfo>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<UserInfo>>> GetAllUsers()
    {
        _logger.LogInformation("Admin accessed users list");
        var users = await _authService.GetAllUsersAsync();
        return Ok(users);
    }

    /// <summary>
    /// Lấy thông tin chi tiết người dùng (Chỉ Admin)
    /// </summary>
    /// <param name="userId">ID của người dùng</param>
    /// <returns>Thông tin người dùng</returns>
    /// <response code="200">Lấy thông tin thành công</response>
    /// <response code="404">Không tìm thấy người dùng</response>
    [HttpGet("users/{userId}")]
    [ProducesResponseType(typeof(UserInfo), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserInfo>> GetUserById(int userId)
    {
        _logger.LogInformation($"Admin accessed user info for ID: {userId}");
        var user = await _authService.GetUserInfoAsync(userId);
        
        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        return Ok(user);
    }

    /// <summary>
    /// Xóa người dùng (Chỉ Admin)
    /// </summary>
    /// <param name="userId">ID của người dùng</param>
    /// <returns>Thông báo xóa thành công</returns>
    /// <response code="200">Xóa thành công</response>
    /// <response code="404">Không tìm thấy người dùng</response>
    [HttpDelete("users/{userId}")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteUser(int userId)
    {
        _logger.LogInformation($"Admin deleted user with ID: {userId}");
        var response = await _authService.DeleteUserAsync(userId);
        
        if (!response.Success)
        {
            return NotFound(response);
        }

        return Ok(new { message = response.Message });
    }

    /// <summary>
    /// Cấp quyền Admin cho người dùng
    /// </summary>
    /// <param name="userId">ID của người dùng</param>
    /// <returns>Thông báo cấp quyền thành công</returns>
    [HttpPost("users/{userId}/make-admin")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> MakeUserAdmin(int userId)
    {
        _logger.LogInformation($"Admin promoted user {userId} to admin");
        var response = await _authService.PromoteUserToAdminAsync(userId);
        
        if (!response.Success)
        {
            return BadRequest(response);
        }

        return Ok(new { message = response.Message });
    }
}

/// <summary>
/// User Controller - Người dùng (cả User và Admin)
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class UserController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<UserController> _logger;

    public UserController(IAuthService authService, ILogger<UserController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Cập nhật thông tin người dùng
    /// </summary>
    /// <param name="request">Thông tin cập nhật</param>
    /// <returns>Thông báo cập nhật thành công</returns>
    [HttpPut("profile")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> UpdateProfile([FromBody] UpdateUserRequest request)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
        {
            return Unauthorized(new { message = "Invalid token" });
        }

        _logger.LogInformation($"User {userId} updated profile");
        var response = await _authService.UpdateUserProfileAsync(userId, request);

        if (!response.Success)
        {
            return BadRequest(response);
        }

        return Ok(new { message = response.Message, user = response.User });
    }

    /// <summary>
    /// Đổi mật khẩu
    /// </summary>
    /// <param name="request">Mật khẩu cũ và mới</param>
    /// <returns>Thông báo đổi mật khẩu thành công</returns>
    [HttpPost("change-password")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
        {
            return Unauthorized(new { message = "Invalid token" });
        }

        _logger.LogInformation($"User {userId} changed password");
        var response = await _authService.ChangePasswordAsync(userId, request);

        if (!response.Success)
        {
            return BadRequest(response);
        }

        return Ok(new { message = response.Message });
    }

    /// <summary>
    /// Lấy dashboard người dùng
    /// </summary>
    /// <returns>Dữ liệu dashboard</returns>
    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public ActionResult GetDashboard()
    {
        var username = User.FindFirst(ClaimTypes.Name)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return Ok(new
        {
            message = $"Welcome {username}",
            role = role,
            userId = userIdClaim,
            timestamp = DateTime.UtcNow
        });
    }
}

