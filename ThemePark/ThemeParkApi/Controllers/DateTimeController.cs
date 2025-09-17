using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic;
using ThemeParkApi.Filters;

namespace ThemeParkApi.Controllers;

[ApiController]
[Route("datetime")]
[ExceptionFilter]
public class DateTimeController(IDateTimeBusinessLogic dateTimeBusinessLogic) : ControllerBase
{
    private readonly IDateTimeBusinessLogic _dateTimeBusinessLogic = dateTimeBusinessLogic;

    [HttpGet]
    public IActionResult GetDateTime()
    {
        var currentDateTime = _dateTimeBusinessLogic.GetCurrentDateTime();
        return Ok(new { fechaHora = currentDateTime });
    }

    [HttpPost]
    public IActionResult PostDateTime(object request)
    {
        var updatedDateTime = _dateTimeBusinessLogic.SetCurrentDateTime(request);
        return Ok(new { fechaHora = updatedDateTime, mensaje = "Fecha y hora actualizada correctamente" });
    }
}
