using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Tickets;

namespace ThemeParkApi.Controllers;

[ApiController]
[Route("tickets")]
public class TicketsController : ControllerBase
{
    private readonly ITicketsBusinessLogic _ticketsBusinessLogic;

    public TicketsController(ITicketsBusinessLogic ticketsBusinessLogic)
    {
        _ticketsBusinessLogic = ticketsBusinessLogic;
    }

    [HttpPost]
    public IActionResult CreateTicket([FromBody] CreateTicketRequest request)
    {
        var response = _ticketsBusinessLogic.CreateTicket(request);
        return Created(string.Empty, response);
    }
}