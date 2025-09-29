using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ThemePark.BusinessLogic.Exceptions;
using ThemePark.Exceptions;

namespace ThemeParkApi.Filters;

public sealed class ExceptionFilter : Attribute, IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var (statusCode, title, message) = context.Exception switch
        {
            // Excepciones personalizadas de Business Logic
            BusinessLogicException ex => ((int)HttpStatusCode.BadRequest, "Business Logic Error", ex.Message),
            DateTimeBusinessLogicException ex => ((int)HttpStatusCode.BadRequest, "DateTime Validation Error", ex.Message),
            ScoringStrategyException ex => ((int)HttpStatusCode.BadRequest, "Scoring Strategy Error", ex.Message),
            UserRegistrationException ex => ((int)HttpStatusCode.BadRequest, "User Registration Error", ex.Message),
            InvalidAuthenticationException ex => ((int)HttpStatusCode.Unauthorized, "Authentication Error", ex.Message),

            // Excepciones de autenticación y autorización
            UnauthorizedAccessException ex => ((int)HttpStatusCode.Unauthorized, "Unauthorized", ex.Message),
            ForbiddenException ex => ((int)HttpStatusCode.Forbidden, "Forbidden", ex.Message),

            // Excepciones estándar del sistema
            ArgumentException ex => ((int)HttpStatusCode.BadRequest, "Bad Request", ex.Message),
            FormatException ex => ((int)HttpStatusCode.UnprocessableEntity, "Unprocessable Entity", ex.Message),
            KeyNotFoundException ex => ((int)HttpStatusCode.NotFound, "Not Found", ex.Message),
            InvalidOperationException ex => ((int)HttpStatusCode.Conflict, "Conflict", ex.Message),

            // Error genérico
            _ => ((int)HttpStatusCode.InternalServerError, "Internal Server Error", "An unexpected error occurred")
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

        context.ExceptionHandled = true;
    }
}
