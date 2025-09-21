using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ThemePark.Entities;
using ThemePark.Enums;

namespace ThemeParkApi.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class AuthorizationFilterAttribute(params string[] requiredRoles)
    : Attribute,
    IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if(context.Result != null)
        {
            return;
        }

        var userLogged = context.HttpContext.Items["User"];

        var userIsNotIdentified = userLogged == null;
        if(userIsNotIdentified)
        {
            context.Result = new ObjectResult(new
            {
                InnerCode = "UnAuthorized",
                Message = "Not authenticated"
            })
            {
                StatusCode = StatusCodes.Status401Unauthorized
            };
            return;
        }

        if(requiredRoles.Length > 0)
        {
            var userLoggedMapped = (User)userLogged;
            var userHasRequiredRole = requiredRoles.Any(role => userLoggedMapped.Roles.Any(userRole => userRole.ToString() == role));

            if(!userHasRequiredRole)
            {
                var requiredRolesText = string.Join(", ", requiredRoles.Select(r => r.ToString()));
                var currentRolesText = string.Join(", ", userLoggedMapped.Roles.Select(r => r.ToString()));
                context.Result = new ObjectResult(new
                {
                    InnerCode = "Forbidden",
                    Message = $"Missing required role. Required: {requiredRolesText}, Current: {currentRolesText}"
                })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }
        }
    }
}
