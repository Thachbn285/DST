using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DoEcommerce.API.Attributes;

public class AuthorizeAttribute : Microsoft.AspNetCore.Authorization.AuthorizeAttribute, IAuthorizationFilter
{
    private readonly string[] _roles;

    public AuthorizeAttribute(params string[] roles)
    {
        _roles = roles;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;

        // Check if user is authenticated
        if (!user.Identity?.IsAuthenticated ?? true)
        {
            context.Result = new JsonResult(new { Message = "Unauthorized" }) { StatusCode = 401 };
            return;
        }

        // Check if roles are specified and user has required role
        if (_roles.Length > 0)
        {
            var userRole = user.FindFirst(ClaimTypes.Role)?.Value;
            if (userRole == null || !_roles.Contains(userRole))
            {
                context.Result = new JsonResult(new { Message = "Forbidden" }) { StatusCode = 403 };
                return;
            }
        }
    }
}

public class RequireRoleAttribute : AuthorizeAttribute
{
    public RequireRoleAttribute(params string[] roles) : base(roles) { }
}
