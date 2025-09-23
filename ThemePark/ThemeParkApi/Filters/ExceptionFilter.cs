using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ThemePark.Exceptions;

namespace ThemeParkApi.Filters;

public sealed class ExceptionFilter : Attribute, IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var (statusCode, innerCode) = context.Exception.GetType() switch
        {
            var t when t == typeof(ArgumentException) => ((int)HttpStatusCode.BadRequest, "BadRequest"),
            var t when t == typeof(FormatException) => ((int)HttpStatusCode.UnprocessableEntity, "UnprocessableEntity"),
            var t when t == typeof(KeyNotFoundException) => ((int)HttpStatusCode.NotFound, "NotFound"),
            var t when t == typeof(InvalidOperationException) => ((int)HttpStatusCode.Conflict, "Conflict"),
            var t when t == typeof(UnauthorizedAccessException) => ((int)HttpStatusCode.Unauthorized, "Unauthorized"),
            var t when t == typeof(ForbiddenException) => ((int)HttpStatusCode.Forbidden, "Forbidden"),
            _ => ((int)HttpStatusCode.InternalServerError, "InternalError")
        };

        context.Result = new ObjectResult(new
        {
            innerCode = innerCode,
            message = context.Exception.Message
        })
        {
            StatusCode = statusCode
        };
    }
}
