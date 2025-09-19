using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ThemePark.Domain.Exceptions;

namespace ThemeParkApi.Filters;

public sealed class ExceptionFilter : Attribute, IExceptionFilter
{
    private readonly Dictionary<Type, IActionResult> _exceptionResponses = new Dictionary<Type, IActionResult>
    {
        {
            typeof(ArgumentException),
            new ObjectResult(new
            {
                InnerCode = "BadRequest",
                Message = "Invalid argument provided"
            })
            {
                StatusCode = (int)HttpStatusCode.BadRequest
            }
        },
        {
            typeof(FormatException),
            new ObjectResult(new
            {
                InnerCode = "UnprocessableEntity",
                Message = "Invalid format provided"
            })
            {
                StatusCode = (int)HttpStatusCode.UnprocessableEntity
            }
        },
        {
            typeof(KeyNotFoundException),
            new ObjectResult(new
            {
                InnerCode = "NotFound",
                Message = "The requested resource was not found"
            })
            {
                StatusCode = (int)HttpStatusCode.NotFound
            }
        },
        {
            typeof(InvalidOperationException),
            new ObjectResult(new
            {
                InnerCode = "Conflict",
                Message = "The operation conflicts with the current state"
            })
            {
                StatusCode = (int)HttpStatusCode.Conflict
            }
        },
        {
            typeof(UnauthorizedAccessException),
            new ObjectResult(new
            {
                InnerCode = "Unauthorized",
                Message = "Authentication is required to access this resource"
            })
            {
                StatusCode = (int)HttpStatusCode.Unauthorized
            }
        },
        {
            typeof(ForbiddenException),
            new ObjectResult(new
            {
                InnerCode = "Forbidden",
                Message = "Access to this resource is forbidden"
            })
            {
                StatusCode = (int)HttpStatusCode.Forbidden
            }
        }
    };

    public void OnException(ExceptionContext context)
    {
        var response = _exceptionResponses.GetValueOrDefault(context.Exception.GetType());

        if(response == null)
        {
            context.Result = new ObjectResult(new
            {
                InnerCode = "InternalError",
                Message = "There was an error when processing the request"
            })
            {
                StatusCode = (int)HttpStatusCode.InternalServerError
            };
            return;
        }

        context.Result = response;
    }
}
