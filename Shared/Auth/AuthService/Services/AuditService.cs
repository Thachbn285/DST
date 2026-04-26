using AuthService.Models;

namespace AuthService.Services;

/// <summary>
/// Audit logging service để ghi lại các hoạt động xác thực
/// </summary>
public interface IAuditService
{
    Task LogAuthenticationAsync(int userId, string action, string? errorMessage = null, HttpContext? context = null);
    Task<List<AuditLog>> GetUserAuditLogsAsync(int userId, int take = 50);
}

public class AuditService : IAuditService
{
    private readonly ILogger<AuditService> _logger;
    private readonly Dictionary<int, List<AuditLog>> _auditLogs; // In-memory storage for demo

    public AuditService(ILogger<AuditService> logger)
    {
        _logger = logger;
        _auditLogs = new Dictionary<int, List<AuditLog>>();
    }

    /// <summary>
    /// Ghi lại hoạt động xác thực
    /// </summary>
    public async Task LogAuthenticationAsync(int userId, string action, string? errorMessage = null, HttpContext? context = null)
    {
        try
        {
            var ipAddress = context?.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            var userAgent = context?.Request.Headers["User-Agent"].ToString() ?? "Unknown";

            var auditLog = new AuditLog
            {
                Id = (_auditLogs.Values.SelectMany(x => x).MaxBy(x => x.Id)?.Id ?? 0) + 1,
                UserId = userId,
                Action = action,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                Success = string.IsNullOrEmpty(errorMessage),
                ErrorMessage = errorMessage,
                CreatedAt = DateTime.UtcNow
            };

            if (!_auditLogs.ContainsKey(userId))
            {
                _auditLogs[userId] = new List<AuditLog>();
            }

            _auditLogs[userId].Add(auditLog);
            _logger.LogInformation($"Audit log recorded: User {userId} - Action: {action}");

            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error logging audit: {ex.Message}");
        }
    }

    /// <summary>
    /// Lấy lịch sử hoạt động của người dùng
    /// </summary>
    public async Task<List<AuditLog>> GetUserAuditLogsAsync(int userId, int take = 50)
    {
        if (_auditLogs.TryGetValue(userId, out var logs))
        {
            return logs.OrderByDescending(x => x.CreatedAt).Take(take).ToList();
        }

        return new List<AuditLog>();
    }
}
