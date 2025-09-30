using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ThemePark.Exceptions;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Users;

namespace ThemeParkApi.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class AuthenticationFilter() : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        try
        {
            var headers = context.HttpContext.Request.Headers;

            if(!headers.ContainsKey("Authorization") || string.IsNullOrEmpty(headers["Authorization"]))
            {
                throw new MissingTokenException();
            }

            var authorizationHeader = headers["Authorization"].ToString();

            if(!IsValidTokenFormat(authorizationHeader))
            {
                throw new InvalidTokenFormatException();
            }

            var token = authorizationHeader.Substring("Bearer ".Length);
            var userModel = GetUserFromToken(token, context);

            if(userModel == null)
            {
                throw new InvalidTokenException();
            }

            context.HttpContext.Items["User"] = userModel;
        }
        catch (Exception ex)
        {
            var (statusCode, title, message) = ex switch
            {
                MissingTokenException exception => (401, "Token Faltante", exception.Message),
                InvalidTokenFormatException exception => (401, "Formato de Token Inválido", exception.Message),
                InvalidTokenException exception => (401, "Token Inválido", exception.Message),
                _ => (500, "Error Interno del Servidor", "Ocurrió un error inesperado")
            };

            context.Result = new ObjectResult(new
            {
                title = title,
                status = statusCode,
                message = message
            })
            {
                StatusCode = statusCode
            };
        }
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
