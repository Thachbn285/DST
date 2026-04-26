namespace AuthService.Domain.Entities;

public class UserSession : BaseEntity
{
    public int UserId { get; private set; }
    public string SessionToken { get; private set; } = string.Empty;
    public string RefreshToken { get; private set; } = string.Empty;
    public string IpAddress { get; private set; } = string.Empty;
    public string UserAgent { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public DateTime? LastActivityAt { get; private set; }
    public bool IsActive { get; private set; }
    public string DeviceInfo { get; private set; } = string.Empty;
    public string Location { get; private set; } = string.Empty;

    // Navigation properties
    public virtual User User { get; private set; } = null!;

    private UserSession() { } // EF Core constructor

    public UserSession(int userId, string sessionToken, string refreshToken, string ipAddress, string userAgent)
    {
        UserId = userId;
        SessionToken = sessionToken;
        RefreshToken = refreshToken;
        IpAddress = ipAddress;
        UserAgent = userAgent;
        CreatedAt = DateTime.UtcNow;
        ExpiresAt = DateTime.UtcNow.AddHours(24); // Default 24 hour session
        LastActivityAt = DateTime.UtcNow;
        IsActive = true;
    }

    public void UpdateLastActivity()
    {
        LastActivityAt = DateTime.UtcNow;
        UpdateTimestamp();
    }

    public void ExtendSession(TimeSpan extension)
    {
        ExpiresAt = ExpiresAt.Add(extension);
        UpdateTimestamp();
    }

    public void Revoke()
    {
        IsActive = false;
        UpdateTimestamp();
    }

    public bool IsExpired()
    {
        return ExpiresAt < DateTime.UtcNow;
    }

    public bool IsValid()
    {
        return IsActive && !IsExpired();
    }

    public TimeSpan GetRemainingTime()
    {
        if (ExpiresAt < DateTime.UtcNow)
            return TimeSpan.Zero;
        return ExpiresAt - DateTime.UtcNow;
    }
}
