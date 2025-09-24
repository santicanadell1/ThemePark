using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Tickets;
using ThemeParkApi.Filters;

namespace ThemeParkApi.Controllers;

[ApiController]
[Route("tickets")]
[ExceptionFilter]
public class TicketsController : ControllerBase
{
    private readonly ITicketsBusinessLogic _ticketsBusinessLogic;

    public TicketsController(ITicketsBusinessLogic ticketsBusinessLogic)
    {
        _ticketsBusinessLogic = ticketsBusinessLogic;
    }

    [HttpPost]
    [AuthenticationFilter]
    public IActionResult CreateTicket([FromBody] CreateTicketRequest request)
    {
        var response = _ticketsBusinessLogic.CreateTicket(request);
        return Created(string.Empty, response);
    }
}
