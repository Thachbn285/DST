using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Shared.Auth.Services;

namespace Shared.Auth.Middleware;

public class JwtMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;
    private readonly IJwtService _jwtService;

    public JwtMiddleware(RequestDelegate next, IConfiguration configuration, IJwtService jwtService)
    {
        _next = next;
        _configuration = configuration;
        _jwtService = jwtService;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

        if (token != null)
        {
            await AttachUserToContext(context, token);
        }

        await _next(context);
    }

    private async Task AttachUserToContext(HttpContext context, string token)
    {
        try
        {
            // Validate token
            if (!_jwtService.ValidateToken(token))
            {
                return;
            }

            // Check if token is expired
            if (_jwtService.IsTokenExpired(token))
            {
                return;
            }

            var principal = _jwtService.GetPrincipalFromToken(token);
            if (principal != null)
            {
                context.User = principal;
            }
        }
        catch
        {
            // Token is invalid, do not attach user
        }
    }
}

public class JwtValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IJwtService _jwtService;
    private readonly ILogger<JwtValidationMiddleware> _logger;

    public JwtValidationMiddleware(RequestDelegate next, IJwtService jwtService, ILogger<JwtValidationMiddleware> logger)
    {
        _next = next;
        _jwtService = jwtService;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

        if (!string.IsNullOrEmpty(token))
        {
            await ValidateTokenAsync(context, token);
        }

        await _next(context);
    }

    private async Task ValidateTokenAsync(HttpContext context, string token)
    {
        try
        {
            // Check if token is expired
            if (_jwtService.IsTokenExpired(token))
            {
                _logger.LogWarning("Expired token used: {Token}", token);
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Token has expired");
                return;
            }

            // Validate token signature
            if (!_jwtService.ValidateToken(token))
            {
                _logger.LogWarning("Invalid token used: {Token}", token);
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Invalid token");
                return;
            }

            // Add user to context
            var principal = _jwtService.GetPrincipalFromToken(token);
            if (principal != null)
            {
                context.User = principal;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating token");
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Token validation failed");
        }
    }
}
