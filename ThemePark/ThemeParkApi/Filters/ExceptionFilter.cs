using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ThemeParkApi.Filters;

public class ExceptionFilter : Attribute, IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var statusCode = 500;
        object response = new { error = "Internal server error" };

        if(context.Exception is ArgumentException)
        {
            statusCode = 400;
            response = new { error = context.Exception.Message };
        }
        else if(context.Exception is FormatException)
        {
            statusCode = 422;
            response = new { error = context.Exception.Message };
        }

        context.Result = new ObjectResult(response)
        {
            StatusCode = statusCode
        };
    }
}
