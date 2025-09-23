using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic;
using ThemePark.Models.DateTime;
using ThemeParkApi.Filters;

namespace ThemeParkApi.Controllers;

[ApiController]
[Route("datetime")]
[ExceptionFilter]
public class DateTimeController(IDateTimeBusinessLogic dateTimeBusinessLogic) : ControllerBase
{
    private readonly IDateTimeBusinessLogic _dateTimeBusinessLogic = dateTimeBusinessLogic;

    [HttpGet]
    [AuthenticationFilter]
    public IActionResult GetDateTime()
    {
        var currentDateTime = _dateTimeBusinessLogic.GetCurrentDateTime();
        var response = new DateTimeResponse(currentDateTime);
        return Ok(response);
    }

    [HttpPost]
    [AuthenticationFilter]
    [AuthorizationFilterAttribute("AdministradorParque")]
    public IActionResult PostDateTime([FromBody] DateTimeRequest request)
    {
        var updatedDateTime = _dateTimeBusinessLogic.SetCurrentDateTime(request.FechaHora);
        var response = new DateTimePostResponse(updatedDateTime, "Fecha y hora actualizada correctamente");
        return Ok(response);
    }
}
