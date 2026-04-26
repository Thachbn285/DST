using System.Security.Claims;

namespace DoEcommerce.API.Services;

public interface IJwtService
{
    string GenerateToken(int userId, string username, string email, string role);
    ClaimsPrincipal? GetPrincipalFromToken(string token);
    bool ValidateToken(string token);
    string GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}
