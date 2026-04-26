using System.Collections.Concurrent;

namespace DoEcommerce.API.Middleware;

public class RateLimitingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RateLimitingMiddleware> _logger;
    private readonly RateLimitingOptions _options;
    private readonly ConcurrentDictionary<string, RequestTracker> _requestTrackers;

    public RateLimitingMiddleware(RequestDelegate next, ILogger<RateLimitingMiddleware> logger, RateLimitingOptions options)
    {
        _next = next;
        _logger = logger;
        _options = options;
        _requestTrackers = new ConcurrentDictionary<string, RequestTracker>();
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var clientId = GetClientId(context);
        var endpoint = context.Request.Path.Value ?? "";
        
        var tracker = _requestTrackers.GetOrAdd(clientId, _ => new RequestTracker());
        
        if (tracker.IsRateLimited(endpoint, _options.RequestsPerWindow, _options.WindowSize))
        {
            _logger.LogWarning("Rate limit exceeded for client {ClientId} on endpoint {Endpoint}", clientId, endpoint);
            
            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            context.Response.Headers.Add("Retry-After", _options.WindowSize.TotalSeconds.ToString());
            await context.Response.WriteAsync("Rate limit exceeded. Please try again later.");
            return;
        }

        await _next(context);
    }

    private string GetClientId(HttpContext context)
    {
        // Try to get user ID from claims first
        var userId = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!string.IsNullOrEmpty(userId))
        {
            return $"user:{userId}";
        }

        // Fall back to IP address
        var ipAddress = context.Connection.RemoteIpAddress?.ToString();
        if (!string.IsNullOrEmpty(ipAddress))
        {
            return $"ip:{ipAddress}";
        }

        // Last resort - use a random identifier
        return $"anonymous:{Guid.NewGuid()}";
    }
}

public class RequestTracker
{
    private readonly Dictionary<string, Queue<DateTime>> _endpointRequests = new();
    private readonly object _lock = new object();

    public bool IsRateLimited(string endpoint, int maxRequests, TimeSpan windowSize)
    {
        lock (_lock)
        {
            if (!_endpointRequests.ContainsKey(endpoint))
            {
                _endpointRequests[endpoint] = new Queue<DateTime>();
            }

            var requests = _endpointRequests[endpoint];
            var now = DateTime.UtcNow;

            // Remove old requests outside the window
            while (requests.Count > 0 && now - requests.Peek() > windowSize)
            {
                requests.Dequeue();
            }

            // Check if rate limit exceeded
            if (requests.Count >= maxRequests)
            {
                return true;
            }

            // Add current request
            requests.Enqueue(now);
            return false;
        }
    }
}

public class RateLimitingOptions
{
    public int RequestsPerWindow { get; set; } = 100;
    public TimeSpan WindowSize { get; set; } = TimeSpan.FromMinutes(1);
}
