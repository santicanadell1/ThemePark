using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Tickets;
using ThemeParkApi.Filters;

namespace ThemeParkApi.Controllers;

[ApiController]
[Route("tickets")]
public class TicketsController(ITicketsBusinessLogic ticketsBusinessLogic) : ControllerBase
{
    private readonly ITicketsBusinessLogic _ticketsBusinessLogic = ticketsBusinessLogic;

    [HttpPost]
    [AuthenticationFilter]
    public IActionResult CreateTicket([FromBody] CreateTicketRequest request)
    {
        var result = _ticketsBusinessLogic.CreateTicket(request.ToEntity());
        var response = TicketResponseModel.FromEntity(result);
        return Created(string.Empty, response);
    }

    [HttpGet("my-tickets")]
    [AuthenticationFilter]
    public IActionResult GetMyTickets()
    {
        var tickets = _ticketsBusinessLogic.GetMyTickets();
        var response = tickets.Select(TicketResponseModel.FromEntity).ToList();
        return Ok(response);
    }
}
