using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using DoEcommerce.API.Services;

namespace DoEcommerce.API.Middleware;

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

    public async Task Invoke(HttpContext context)
    {
        var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

        if (token != null)
        {
            await attachUserToContext(context, token);
        }

        await _next(context);
    }

    private async Task attachUserToContext(HttpContext context, string token)
    {
        try
        {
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
