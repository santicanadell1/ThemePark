using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic;
using ThemeParkApi.Filters;

namespace ThemeParkApi.Controllers;

[ApiController]
[Route("attractions")]

// [ExceptionFilter]
public class AttractionsController(/*IAttractionsBusinessLogic attractionsBusinessLogic*/) : ControllerBase
{
    // private readonly IAttractionsBusinessLogic _attractionsBusinessLogic = attractionsBusinessLogic;

    [HttpPost]
    public IActionResult CreateAttraction(object request)
    {
        // var response = _attractionsBusinessLogic.CreateAttraction(request);
        var response = new { nombre = "default" };
        return Created(string.Empty, response);
    }
}
