using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Tickets;
using ThemeParkApi.Filters;

namespace ThemeParkApi.Controllers;

[ApiController]
[Route("tickets")]
[ExceptionFilter]
public class TicketsController(ITicketsBusinessLogic ticketsBusinessLogic) : ControllerBase
{
    private readonly ITicketsBusinessLogic _ticketsBusinessLogic = ticketsBusinessLogic;

    [HttpPost]
    [AuthenticationFilter]
    public IActionResult CreateTicket([FromBody] CreateTicketRequest request)
    {
        var ticket = request.ToEntity();
        var result = _ticketsBusinessLogic.CreateTicket(ticket);
        var response = TicketResponseModel.FromEntity(result);
        return Created(string.Empty, response);
    }
}
