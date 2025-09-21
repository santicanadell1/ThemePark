using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Users;

namespace ThemeParkApi.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class AuthenticationFilter() : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var headers = context.HttpContext.Request.Headers;

        if(!headers.ContainsKey("Authorization") || string.IsNullOrEmpty(headers["Authorization"]))
        {
            context.Result = new ObjectResult(new
            {
                InnerCode = "Unauthenticated",
                Message = "Authentication required"
            })
            {
                StatusCode = (int)HttpStatusCode.Unauthorized
            };
            return;
        }

        var authorizationHeader = headers["Authorization"].ToString();

        if(!IsValidTokenFormat(authorizationHeader))
        {
            context.Result = new ObjectResult(new
            {
                InnerCode = "InvalidAuthorization",
                Message = "Invalid token format"
            })
            {
                StatusCode = (int)HttpStatusCode.Unauthorized
            };
            return;
        }

        var token = authorizationHeader.Substring("Bearer ".Length);
        var userModel = GetUserFromToken(token, context);

        if(userModel == null)
        {
            context.Result = new ObjectResult(new
            {
                InnerCode = "InvalidToken",
                Message = "Invalid or expired token"
            })
            {
                StatusCode = (int)HttpStatusCode.Unauthorized
            };
            return;
        }

        context.HttpContext.Items["User"] = userModel;
    }

    private bool IsValidTokenFormat(string token)
    {
        return token.StartsWith("Bearer ");
    }

    private UserWithAllResponse? GetUserFromToken(string token, AuthorizationFilterContext context)
    {
        var authService = context.HttpContext.RequestServices.GetService<IAuthService>();
        var user = authService?.GetUserByToken(token);
        return user != null ? UserWithAllResponse.FromEntity(user) : null;
    }
}
