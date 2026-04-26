namespace Shared.Auth.Domain.Entities;

public class User : BaseEntity
{
    public string Username { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string ProfilePicture { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTime? LastLogin { get; private set; }
    public DateTime? EmailVerifiedAt { get; private set; }
    public DateTime? PhoneVerifiedAt { get; private set; }
    public string TwoFactorSecret { get; private set; } = string.Empty;
    public bool TwoFactorEnabled { get; private set; }
    public string RefreshToken { get; private set; } = string.Empty;
    public DateTime? RefreshTokenExpiry { get; private set; }
    public int FailedLoginAttempts { get; private set; }
    public DateTime? LockoutEnd { get; private set; }
    public string SecurityStamp { get; private set; } = string.Empty;

    // Project-specific data
    public string ProjectData { get; private set; } = string.Empty; // JSON data for project-specific info

    // Navigation properties
    public virtual ICollection<UserRole> UserRoles { get; private set; } = new List<UserRole>();
    public virtual ICollection<UserPermission> UserPermissions { get; private set; } = new List<UserPermission>();
    public virtual ICollection<UserSession> UserSessions { get; private set; } = new List<UserSession>();
    public virtual ICollection<UserLoginHistory> LoginHistory { get; private set; } = new List<UserLoginHistory>();

    private User() { } // EF Core constructor

    public User(string username, string email, string passwordHash, string firstName, string lastName, string phoneNumber = "", string address = "")
    {
        Username = username;
        Email = email;
        PasswordHash = passwordHash;
        FirstName = firstName;
        LastName = lastName;
        PhoneNumber = phoneNumber;
        Address = address;
        IsActive = true;
        SecurityStamp = Guid.NewGuid().ToString();
        FailedLoginAttempts = 0;
    }

    public void UpdateProfile(string firstName, string lastName, string phoneNumber, string address)
    {
        FirstName = firstName;
        LastName = lastName;
        PhoneNumber = phoneNumber;
        Address = address;
        UpdateTimestamp();
    }

    public void ChangePassword(string newPasswordHash)
    {
        PasswordHash = newPasswordHash;
        SecurityStamp = Guid.NewGuid().ToString();
        UpdateTimestamp();
    }

    public void UpdateLastLogin()
    {
        LastLogin = DateTime.UtcNow;
        FailedLoginAttempts = 0;
        UpdateTimestamp();
    }

    public void Activate()
    {
        IsActive = true;
        UpdateTimestamp();
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdateTimestamp();
    }

    public void VerifyEmail()
    {
        EmailVerifiedAt = DateTime.UtcNow;
        UpdateTimestamp();
    }

    public void VerifyPhone()
    {
        PhoneVerifiedAt = DateTime.UtcNow;
        UpdateTimestamp();
    }

    public void EnableTwoFactor(string secret)
    {
        TwoFactorSecret = secret;
        TwoFactorEnabled = true;
        UpdateTimestamp();
    }

    public void DisableTwoFactor()
    {
        TwoFactorSecret = string.Empty;
        TwoFactorEnabled = false;
        UpdateTimestamp();
    }

    public void UpdateRefreshToken(string refreshToken, DateTime expiry)
    {
        RefreshToken = refreshToken;
        RefreshTokenExpiry = expiry;
        UpdateTimestamp();
    }

    public void ClearRefreshToken()
    {
        RefreshToken = string.Empty;
        RefreshTokenExpiry = null;
        UpdateTimestamp();
    }

    public void IncrementFailedLoginAttempts()
    {
        FailedLoginAttempts++;
        if (FailedLoginAttempts >= 5)
        {
            LockoutEnd = DateTime.UtcNow.AddMinutes(30);
        }
        UpdateTimestamp();
    }

    public void ResetFailedLoginAttempts()
    {
        FailedLoginAttempts = 0;
        LockoutEnd = null;
        UpdateTimestamp();
    }

    public bool IsLockedOut()
    {
        return LockoutEnd.HasValue && LockoutEnd.Value > DateTime.UtcNow;
    }

    public bool CanLogin()
    {
        return IsActive && !IsLockedOut();
    }

    public bool IsEmailVerified()
    {
        return EmailVerifiedAt.HasValue;
    }

    public bool IsPhoneVerified()
    {
        return PhoneVerifiedAt.HasValue;
    }

    public string GetFullName()
    {
        return $"{FirstName} {LastName}";
    }

    public void UpdateProjectData(string projectData)
    {
        ProjectData = projectData;
        UpdateTimestamp();
    }

    public T GetProjectData<T>()
    {
        if (string.IsNullOrEmpty(ProjectData))
            return default(T);

        try
        {
            return System.Text.Json.JsonSerializer.Deserialize<T>(ProjectData);
        }
        catch
        {
            return default(T);
        }
    }

    public void SetProjectData<T>(T data)
    {
        try
        {
            ProjectData = System.Text.Json.JsonSerializer.Serialize(data);
            UpdateTimestamp();
        }
        catch
        {
            // Handle serialization error
        }
    }
}

public enum UserStatus
{
    Active,
    Inactive,
    Suspended,
    Deleted
}
