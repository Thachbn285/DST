using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Shared.Auth.Services;

namespace Shared.Auth.Middleware;

public class AuthorizationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IAuthService _authService;
    private readonly ILogger<AuthorizationMiddleware> _logger;

    public AuthorizationMiddleware(RequestDelegate next, IAuthService authService, ILogger<AuthorizationMiddleware> logger)
    {
        _next = next;
        _authService = authService;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip authorization for login, register, and public endpoints
        if (IsPublicEndpoint(context.Request.Path))
        {
            await _next(context);
            return;
        }

        // Check if user is authenticated
        if (!context.User.Identity?.IsAuthenticated ?? true)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Authentication required");
            return;
        }

        // Get user ID from claims
        var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Invalid user identification");
            return;
        }

        // Check if user is still active
        var currentUser = await _authService.GetCurrentUserAsync(context.Request.Headers["Authorization"].ToString().Replace("Bearer ", ""));
        if (currentUser == null || !currentUser.IsActive)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("User account is not active");
            return;
        }

        // Add user information to HttpContext.Items for easy access
        context.Items["UserId"] = userId;
        context.Items["CurrentUser"] = currentUser;

        await _next(context);
    }

    private bool IsPublicEndpoint(string path)
    {
        var publicEndpoints = new[]
        {
            "/api/auth/login",
            "/api/auth/register",
            "/api/auth/refresh-token",
            "/api/auth/forgot-password",
            "/api/auth/reset-password",
            "/api/auth/verify-email",
            "/api/auth/verify-phone",
            "/swagger",
            "/health",
            "/metrics"
        };

        return publicEndpoints.Any(endpoint => path.StartsWith(endpoint, StringComparison.OrdinalIgnoreCase));
    }
}

public class PermissionBasedAuthorizationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IAuthService _authService;
    private readonly ILogger<PermissionBasedAuthorizationMiddleware> _logger;

    public PermissionBasedAuthorizationMiddleware(RequestDelegate next, IAuthService authService, ILogger<PermissionBasedAuthorizationMiddleware> logger)
    {
        _next = next;
        _authService = authService;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip permission check for public endpoints
        if (IsPublicEndpoint(context.Request.Path))
        {
            await _next(context);
            return;
        }

        // Get required permissions from endpoint metadata
        var requiredPermissions = GetRequiredPermissions(context);
        if (requiredPermissions.Count == 0)
        {
            await _next(context);
            return;
        }

        // Get user ID
        if (!context.Items.ContainsKey("UserId"))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("User not authenticated");
            return;
        }

        var userId = (int)context.Items["UserId"];

        // Check permissions
        foreach (var permission in requiredPermissions)
        {
            if (!await _authService.HasPermissionAsync(userId, permission))
            {
                _logger.LogWarning("User {UserId} attempted to access endpoint requiring permission {Permission}", userId, permission);
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsync("Insufficient permissions");
                return;
            }
        }

        await _next(context);
    }

    private List<string> GetRequiredPermissions(HttpContext context)
    {
        var permissions = new List<string>();

        // Get permissions from endpoint metadata
        var endpoint = context.GetEndpoint();
        if (endpoint != null)
        {
            var requirePermissionAttribute = endpoint.Metadata.GetMetadata<RequirePermissionAttribute>();
            if (requirePermissionAttribute != null)
            {
                permissions.AddRange(requirePermissionAttribute.Permissions);
            }

            var authorizeAttribute = endpoint.Metadata.GetMetadata<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>();
            if (authorizeAttribute != null)
            {
                // Convert roles to permissions if needed
                var roles = authorizeAttribute.Roles?.Split(',') ?? Array.Empty<string>();
                foreach (var role in roles)
                {
                    permissions.Add($"role.{role.Trim()}");
                }
            }
        }

        return permissions;
    }

    private bool IsPublicEndpoint(string path)
    {
        var publicEndpoints = new[]
        {
            "/api/auth/login",
            "/api/auth/register",
            "/api/auth/refresh-token",
            "/api/auth/forgot-password",
            "/api/auth/reset-password",
            "/api/auth/verify-email",
            "/api/auth/verify-phone",
            "/swagger",
            "/health",
            "/metrics"
        };

        return publicEndpoints.Any(endpoint => path.StartsWith(endpoint, StringComparison.OrdinalIgnoreCase));
    }
}

public class RequirePermissionAttribute : Attribute
{
    public List<string> Permissions { get; }

    public RequirePermissionAttribute(params string[] permissions)
    {
        Permissions = permissions.ToList();
    }
}

public class RequireRoleAttribute : Attribute
{
    public List<string> Roles { get; }

    public RequireRoleAttribute(params string[] roles)
    {
        Roles = roles.ToList();
    }
}

public class RequireProjectAccessAttribute : Attribute
{
    public string ProjectType { get; }

    public RequireProjectAccessAttribute(string projectType)
    {
        ProjectType = projectType;
    }
}
