using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;

namespace ThemeParkApi.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class AuthenticationFilter : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var headers = context.HttpContext.Request.Headers;

        if (!headers.ContainsKey("Authorization") || string.IsNullOrEmpty(headers["Authorization"]))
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

        if (!IsValidTokenFormat(authorizationHeader))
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
        var user = GetUserFromToken(token);

        context.HttpContext.Items["User"] = user;
    }

    private bool IsValidTokenFormat(string token)
    {
        return token.StartsWith("Bearer ");
    }

    private object GetUserFromToken(string token)
    {
        return new { Id = "user123", Name = "Test User", Token = token };
    }
}