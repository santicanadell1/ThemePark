using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Events;

namespace ThemeParkApi.Controllers;

[ApiController]
[Route("events")]
public class EventsController(IEventsBusinessLogic eventsBusinessLogic) : ControllerBase
{
    private readonly IEventsBusinessLogic _eventsBusinessLogic = eventsBusinessLogic;

    [HttpPost]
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
    public IActionResult DeleteEvent(string id)
    {
        _eventsBusinessLogic.DeleteEvent(id);
        return NoContent();
    }

    [HttpGet]
    public IActionResult GetAllEvents()
    {
        return Ok(_eventsBusinessLogic.GetAllEvents());
    }

    [HttpGet("{id}")]
    public IActionResult GetEventById(string id)
    {
        return Ok(_eventsBusinessLogic.GetEventById(id));
    }
}