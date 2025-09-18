using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic;
using ThemeParkApi.Filters;

namespace ThemeParkApi.Controllers;

[ApiController]
[Route("attractions")]

// [ExceptionFilter]
public class AttractionsController(IAttractionsBusinessLogic attractionsBusinessLogic) : ControllerBase
{
    private readonly IAttractionsBusinessLogic _attractionsBusinessLogic = attractionsBusinessLogic;

    [HttpPost]
    public IActionResult CreateAttraction(object request)
    {
        var response = _attractionsBusinessLogic.CreateAttraction(request);
        return Created(string.Empty, response);
    }

    [HttpDelete("{nombre}")]
    public IActionResult DeleteAttraction(string nombre)
    {
        _attractionsBusinessLogic.DeleteAttraction(nombre);
        return NoContent();
    }

    [HttpPost("{nombre}/visits")]
    public IActionResult RegisterVisit(string nombre, object request)
    {
        // var response = _attractionsBusinessLogic.RegisterVisitByNFC(nombre, request);
        var response = new { id = "fake" };
        return Created(string.Empty, response);
    }
}
