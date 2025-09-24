using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic;

namespace ThemeParkApi.Controllers;

[ApiController]
[Route("tickets")]
public class TicketsController : ControllerBase
{
    public TicketsController(ITicketsBusinessLogic ticketsBusinessLogic)
    {
    }
}