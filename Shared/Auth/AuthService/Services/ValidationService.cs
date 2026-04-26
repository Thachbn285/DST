using AuthService.Models;

namespace AuthService.Services;

/// <summary>
/// Validation service để kiểm tra password, email, username
/// </summary>
public interface IValidationService
{
    ValidationResult ValidatePassword(string password);
    ValidationResult ValidateEmail(string email);
    ValidationResult ValidateUsername(string username);
}

public class ValidationResult
{
    public bool IsValid { get; set; }
    public List<string> Errors { get; set; } = new();
}

public class ValidationService : IValidationService
{
    private readonly ILogger<ValidationService> _logger;

    public ValidationService(ILogger<ValidationService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Kiểm tra password có đủ mạnh không
    /// - Ít nhất 8 ký tự
    /// - Chứa chữ cái, số, ký tự đặc biệt
    /// </summary>
    public ValidationResult ValidatePassword(string password)
    {
        var result = new ValidationResult { IsValid = true };

        if (string.IsNullOrWhiteSpace(password))
        {
            result.IsValid = false;
            result.Errors.Add("Password is required");
            return result;
        }

        if (password.Length < 8)
        {
            result.IsValid = false;
            result.Errors.Add("Password must be at least 8 characters long");
        }

        if (!password.Any(char.IsUpper))
        {
            result.IsValid = false;
            result.Errors.Add("Password must contain at least one uppercase letter");
        }

        if (!password.Any(char.IsLower))
        {
            result.IsValid = false;
            result.Errors.Add("Password must contain at least one lowercase letter");
        }

        if (!password.Any(char.IsDigit))
        {
            result.IsValid = false;
            result.Errors.Add("Password must contain at least one digit");
        }

        if (!password.Any(c => !char.IsLetterOrDigit(c)))
        {
            result.IsValid = false;
            result.Errors.Add("Password must contain at least one special character");
        }

        return result;
    }

    /// <summary>
    /// Kiểm tra email có hợp lệ không
    /// </summary>
    public ValidationResult ValidateEmail(string email)
    {
        var result = new ValidationResult { IsValid = true };

        if (string.IsNullOrWhiteSpace(email))
        {
            result.IsValid = false;
            result.Errors.Add("Email is required");
            return result;
        }

        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            if (addr.Address != email)
            {
                result.IsValid = false;
                result.Errors.Add("Email format is invalid");
            }
        }
        catch
        {
            result.IsValid = false;
            result.Errors.Add("Email format is invalid");
        }

        return result;
    }

    /// <summary>
    /// Kiểm tra username có hợp lệ không
    /// - Từ 3-20 ký tự
    /// - Chỉ chứa chữ, số, dấu gạch dưới
    /// </summary>
    public ValidationResult ValidateUsername(string username)
    {
        var result = new ValidationResult { IsValid = true };

        if (string.IsNullOrWhiteSpace(username))
        {
            result.IsValid = false;
            result.Errors.Add("Username is required");
            return result;
        }

        if (username.Length < 3 || username.Length > 20)
        {
            result.IsValid = false;
            result.Errors.Add("Username must be between 3 and 20 characters long");
        }

        if (!System.Text.RegularExpressions.Regex.IsMatch(username, @"^[a-zA-Z0-9_]+$"))
        {
            result.IsValid = false;
            result.Errors.Add("Username can only contain letters, numbers, and underscores");
        }

        return result;
    }
}
