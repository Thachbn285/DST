using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DoEcommerce.API.Attributes;

namespace DoEcommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Microsoft.AspNetCore.Authorization.Authorize]
public class AuthenticatedController : ControllerBase
{
    protected int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        return userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;
    }

    protected string GetCurrentUsername()
    {
        return User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value ?? string.Empty;
    }

    protected string GetCurrentEmail()
    {
        return User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? string.Empty;
    }

    protected string GetCurrentRole()
    {
        return User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? string.Empty;
    }

    protected bool IsAdmin()
    {
        return GetCurrentRole() == "Admin";
    }

    protected bool IsCurrentUser(int userId)
    {
        return GetCurrentUserId() == userId;
    }
}
