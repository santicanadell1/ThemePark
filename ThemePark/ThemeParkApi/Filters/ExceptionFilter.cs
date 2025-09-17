using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ThemeParkApi.Filters;

public class ExceptionFilter : Attribute, IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is ArgumentException)
        {
            context.Result = new ObjectResult(new { error = context.Exception.Message })
            {
                StatusCode = 400
            };
        }

        if (context.Exception is FormatException)
        {
            context.Result = new ObjectResult(new { error = context.Exception.Message })
            {
                StatusCode = 422
            };
        }
    }
}
