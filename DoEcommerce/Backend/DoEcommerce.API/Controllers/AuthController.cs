using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using DoEcommerce.Domain.Interfaces;
using DoEcommerce.Domain.Entities;
using DoEcommerce.API.Services;

namespace DoEcommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IJwtService _jwtService;
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;

    public AuthController(
        IJwtService jwtService,
        IUserRepository userRepository,
        IPasswordHasher<User> passwordHasher)
    {
        _jwtService = jwtService;
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Find user by username or email
        var user = await _userRepository.GetByUsernameAsync(request.UsernameOrEmail);
        if (user == null)
        {
            user = await _userRepository.GetByEmailAsync(request.UsernameOrEmail);
        }

        if (user == null || !user.IsActive)
        {
            return Unauthorized(new { Message = "Invalid credentials or account is inactive" });
        }

        // Verify password
        var passwordResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (passwordResult == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { Message = "Invalid credentials" });
        }

        // Update last login
        user.UpdateLastLogin();
        await _userRepository.UpdateAsync(user);

        // Generate JWT token
        var token = _jwtService.GenerateToken(user.Id, user.Username, user.Email, user.Role.ToString());
        var refreshToken = _jwtService.GenerateRefreshToken();

        return Ok(new LoginResponse
        {
            Token = token,
            RefreshToken = refreshToken,
            ExpiresIn = 60, // minutes
            User = new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = user.Role.ToString(),
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                IsActive = user.IsActive
            }
        });
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Check if user already exists
        var existingUser = await _userRepository.GetByUsernameAsync(request.Username);
        if (existingUser != null)
        {
            return BadRequest(new { Message = "Username already exists" });
        }

        var existingEmail = await _userRepository.GetByEmailAsync(request.Email);
        if (existingEmail != null)
        {
            return BadRequest(new { Message = "Email already exists" });
        }

        // Create new user
        var hashedPassword = _passwordHasher.HashPassword(null!, request.Password);
        var user = new User(
            request.Username,
            request.Email,
            hashedPassword,
            request.FirstName,
            request.LastName
        );

        user.UpdateProfile(request.FirstName, request.LastName, request.PhoneNumber, request.Address);

        var createdUser = await _userRepository.AddAsync(user);

        // Generate JWT token
        var token = _jwtService.GenerateToken(createdUser.Id, createdUser.Username, createdUser.Email, createdUser.Role.ToString());
        var refreshToken = _jwtService.GenerateRefreshToken();

        return CreatedAtAction(
            nameof(Login),
            new LoginResponse
            {
                Token = token,
                RefreshToken = refreshToken,
                ExpiresIn = 60,
                User = new UserDto
                {
                    Id = createdUser.Id,
                    Username = createdUser.Username,
                    Email = createdUser.Email,
                    FirstName = createdUser.FirstName,
                    LastName = createdUser.LastName,
                    Role = createdUser.Role.ToString(),
                    PhoneNumber = createdUser.PhoneNumber,
                    Address = createdUser.Address,
                    IsActive = createdUser.IsActive
                }
            }
        );
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var principal = _jwtService.GetPrincipalFromExpiredToken(request.Token);
        if (principal == null)
        {
            return BadRequest(new { Message = "Invalid token" });
        }

        var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
        {
            return BadRequest(new { Message = "Invalid token" });
        }

        var userId = int.Parse(userIdClaim.Value);
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null || !user.IsActive)
        {
            return BadRequest(new { Message = "User not found or inactive" });
        }

        // Generate new token
        var newToken = _jwtService.GenerateToken(user.Id, user.Username, user.Email, user.Role.ToString());
        var newRefreshToken = _jwtService.GenerateRefreshToken();

        return Ok(new RefreshTokenResponse
        {
            Token = newToken,
            RefreshToken = newRefreshToken,
            ExpiresIn = 60
        });
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized();
        }

        var user = await _userRepository.GetByIdAsync(userId.Value);
        if (user == null || !user.IsActive)
        {
            return BadRequest(new { Message = "User not found or inactive" });
        }

        // Verify current password
        var passwordResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword);
        if (passwordResult == PasswordVerificationResult.Failed)
        {
            return BadRequest(new { Message = "Current password is incorrect" });
        }

        // Hash new password
        var hashedNewPassword = _passwordHasher.HashPassword(user, request.NewPassword);
        user.ChangePassword(hashedNewPassword);

        await _userRepository.UpdateAsync(user);

        return Ok(new { Message = "Password changed successfully" });
    }

    [HttpPost("update-profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized();
        }

        var user = await _userRepository.GetByIdAsync(userId.Value);
        if (user == null || !user.IsActive)
        {
            return BadRequest(new { Message = "User not found or inactive" });
        }

        user.UpdateProfile(request.FirstName, request.LastName, request.PhoneNumber, request.Address);
        await _userRepository.UpdateAsync(user);

        return Ok(new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role.ToString(),
            PhoneNumber = user.PhoneNumber,
            Address = user.Address,
            IsActive = user.IsActive
        });
    }

    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized();
        }

        var user = await _userRepository.GetByIdAsync(userId.Value);
        if (user == null || !user.IsActive)
        {
            return BadRequest(new { Message = "User not found or inactive" });
        }

        return Ok(new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role.ToString(),
            PhoneNumber = user.PhoneNumber,
            Address = user.Address,
            IsActive = user.IsActive
        });
    }

    private int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        return userIdClaim != null ? int.Parse(userIdClaim.Value) : null;
    }
}

// DTOs
public class LoginRequest
{
    public string UsernameOrEmail { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RegisterRequest
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}

public class ChangePasswordRequest
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string ConfirmNewPassword { get; set; } = string.Empty;
}

public class UpdateProfileRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}

public class RefreshTokenRequest
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public int ExpiresIn { get; set; }
    public UserDto User { get; set; } = null!;
}

public class RefreshTokenResponse
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public int ExpiresIn { get; set; }
}

public class UserDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
