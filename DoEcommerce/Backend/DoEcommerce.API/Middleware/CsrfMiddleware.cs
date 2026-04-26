namespace DoEcommerce.API.Middleware;

public class CsrfMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<CsrfMiddleware> _logger;

    public CsrfMiddleware(RequestDelegate next, ILogger<CsrfMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip CSRF for GET, HEAD, OPTIONS, TRACE methods
        if (HttpMethods.IsGet(context.Request.Method) ||
            HttpMethods.IsHead(context.Request.Method) ||
            HttpMethods.IsOptions(context.Request.Method) ||
            HttpMethods.IsTrace(context.Request.Method))
        {
            await _next(context);
            return;
        }

        // Skip CSRF for API endpoints with JWT authentication
        if (context.Request.Path.StartsWithSegments("/api/auth") ||
            context.Request.Headers.ContainsKey("Authorization"))
        {
            await _next(context);
            return;
        }

        // Check for CSRF token
        var requestToken = context.Request.Headers["X-CSRF-TOKEN"].FirstOrDefault();
        var cookieToken = context.Request.Cookies["XSRF-TOKEN"];

        if (string.IsNullOrEmpty(requestToken) || string.IsNullOrEmpty(cookieToken) || requestToken != cookieToken)
        {
            _logger.LogWarning("CSRF token validation failed for request {Method} {Path}", context.Request.Method, context.Request.Path);
            
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsync("CSRF token validation failed");
            return;
        }

        await _next(context);
    }
}
