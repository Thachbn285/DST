namespace AuthService.Domain.Entities;

public class UserLoginHistory : BaseEntity
{
    public int UserId { get; private set; }
    public string IpAddress { get; private set; } = string.Empty;
    public string UserAgent { get; private set; } = string.Empty;
    public DateTime LoginTime { get; private set; }
    public LoginStatus Status { get; private set; }
    public string FailureReason { get; private set; } = string.Empty;
    public string Location { get; private set; } = string.Empty;
    public string DeviceInfo { get; private set; } = string.Empty;
    public bool IsMobile { get; private set; }
    public string Browser { get; private set; } = string.Empty;
    public string Platform { get; private set; } = string.Empty;

    // Navigation properties
    public virtual User User { get; private set; } = null!;

    private UserLoginHistory() { } // EF Core constructor

    public UserLoginHistory(int userId, string ipAddress, string userAgent, LoginStatus status, string failureReason = "")
    {
        UserId = userId;
        IpAddress = ipAddress;
        UserAgent = userAgent;
        LoginTime = DateTime.UtcNow;
        Status = status;
        FailureReason = failureReason;
        
        // Parse device info
        ParseDeviceInfo(userAgent);
    }

    private void ParseDeviceInfo(string userAgent)
    {
        // Simple parsing - in production, you'd use a proper UserAgent parser library
        if (userAgent.Contains("Mobile") || userAgent.Contains("Android") || userAgent.Contains("iPhone"))
        {
            IsMobile = true;
        }

        if (userAgent.Contains("Chrome"))
            Browser = "Chrome";
        else if (userAgent.Contains("Firefox"))
            Browser = "Firefox";
        else if (userAgent.Contains("Safari"))
            Browser = "Safari";
        else if (userAgent.Contains("Edge"))
            Browser = "Edge";
        else
            Browser = "Unknown";

        if (userAgent.Contains("Windows"))
            Platform = "Windows";
        else if (userAgent.Contains("Mac"))
            Platform = "macOS";
        else if (userAgent.Contains("Linux"))
            Platform = "Linux";
        else if (userAgent.Contains("Android"))
            Platform = "Android";
        else if (userAgent.Contains("iOS"))
            Platform = "iOS";
        else
            Platform = "Unknown";
    }

    public void SetLocation(string location)
    {
        Location = location;
        UpdateTimestamp();
    }

    public void SetDeviceInfo(string deviceInfo)
    {
        DeviceInfo = deviceInfo;
        UpdateTimestamp();
    }
}

public enum LoginStatus
{
    Success,
    Failed,
    LockedOut,
    AccountDisabled,
    InvalidCredentials,
    TwoFactorRequired,
    SuspiciousActivity
}
