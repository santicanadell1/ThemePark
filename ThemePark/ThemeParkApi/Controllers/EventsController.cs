using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Events;
using ThemeParkApi.Filters;

namespace ThemeParkApi.Controllers;

[ApiController]
[Route("events")]
[ExceptionFilter]
public class EventsController(IEventsService eventsBusinessLogic) : ControllerBase
{
    private readonly IEventsService _eventsBusinessLogic = eventsBusinessLogic;

    [HttpPost]
    [AuthenticationFilter]
    [AuthorizationFilterAttribute("AdministradorParque")]
    public IActionResult CreateEvent(CreateEventRequest request)
    {
        var result = _eventsBusinessLogic.CreateEvent(
            request.Nombre,
            request.Fecha,
            request.Hora,
            request.Aforo,
            request.CostoAdicional,
            request.AtraccionesIncluidas);

        return Created(string.Empty, result);
    }

    [HttpDelete("{id}")]
    [AuthenticationFilter]
    [AuthorizationFilterAttribute("AdministradorParque")]
    public IActionResult DeleteEvent(string id)
    {
        _eventsBusinessLogic.DeleteEvent(id);
        return NoContent();
    }

    [HttpGet]
    [AuthenticationFilter]
    public IActionResult GetAllEvents()
    {
        return Ok(_eventsBusinessLogic.GetAllEvents());
    }

    [HttpGet("{id}")]
    [AuthenticationFilter]
    public IActionResult GetEventById(string id)
    {
        return Ok(_eventsBusinessLogic.GetEventById(id));
    }
}
