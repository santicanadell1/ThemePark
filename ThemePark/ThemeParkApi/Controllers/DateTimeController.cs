using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic;

namespace ThemeParkApi.Controllers;

[ApiController]
[Route("datetime")]
public class DateTimeController : ControllerBase
{
    private readonly IDateTimeBusinessLogic _dateTimeBusinessLogic;

    public DateTimeController(IDateTimeBusinessLogic dateTimeBusinessLogic)
    {
        _dateTimeBusinessLogic = dateTimeBusinessLogic;
    }

    [HttpGet]
    public IActionResult GetDateTime()
    {
        var currentDateTime = _dateTimeBusinessLogic.GetCurrentDateTime();
        return Ok(new { fechaHora = currentDateTime });
    }

    [HttpPost]
    public IActionResult PostDateTime(object request)
    {
        var updatedDateTime = _dateTimeBusinessLogic.SetCurrentDateTime("2025-09-17T15:45");
        return Ok(new { fechaHora = updatedDateTime, mensaje = "Fecha y hora actualizada correctamente" });
    }
}