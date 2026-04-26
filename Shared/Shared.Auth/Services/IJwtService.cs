using System.Security.Claims;

namespace Shared.Auth.Services;

public interface IJwtService
{
    string GenerateAccessToken(int userId, string username, string email, IEnumerable<string> roles, IEnumerable<string> permissions);
    string GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromToken(string token);
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    bool ValidateToken(string token);
    bool IsTokenExpired(string token);
    DateTime? GetTokenExpiration(string token);
    string GetUserIdFromToken(string token);
    string GetUsernameFromToken(string token);
    IEnumerable<string> GetRolesFromToken(string token);
    IEnumerable<string> GetPermissionsFromToken(string token);
}
