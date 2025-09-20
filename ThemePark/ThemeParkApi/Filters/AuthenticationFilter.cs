using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ThemePark.Entities;
using ThemePark.Enums;

namespace ThemeParkApi.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class AuthenticationFilter : Attribute, IAuthorizationFilter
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
        var user = GetUserFromToken(token);

        if(user == null)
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

        context.HttpContext.Items["User"] = user;
    }

    private bool IsValidTokenFormat(string token)
    {
        return token.StartsWith("Bearer ");
    }

    private User? GetUserFromToken(string token)
    {
        // TODO: Implementar validación real de JWT/API Key
        // Por ahora devolvemos un usuario mock para testing
        if(token == "admin-token")
        {
            return new User
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Nombre = "Admin",
                Apellido = "Sistema",
                Email = "admin@themepark.com",
                Contraseña = "hashedpassword",
                FechaNacimiento = DateTime.Parse("1980-01-01"),
                NivelMembresia = NivelMembresia.Premium,
                Roles = [Rol.AdministradorParque],
                FechaRegistro = DateTime.Now
            };
        }
        else if(token == "visitor-token")
        {
            return new User
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Nombre = "Juan",
                Apellido = "Visitante",
                Email = "juan@email.com",
                Contraseña = "hashedpassword",
                FechaNacimiento = DateTime.Parse("1990-05-15"),
                NivelMembresia = NivelMembresia.Estándar,
                Roles = [Rol.Visitante],
                FechaRegistro = DateTime.Now
            };
        }
        else if(token == "valid_token_123")
        {
            return new User
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Nombre = "Test",
                Apellido = "User",
                Email = "test@email.com",
                Contraseña = "hashedpassword",
                FechaNacimiento = DateTime.Parse("1995-03-10"),
                NivelMembresia = NivelMembresia.Estándar,
                Roles = [Rol.Visitante],
                FechaRegistro = DateTime.Now
            };
        }

        return null; // Token inválido
    }
}
