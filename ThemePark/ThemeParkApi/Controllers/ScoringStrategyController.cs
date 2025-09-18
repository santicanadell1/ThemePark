using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic.Services;

namespace ThemeParkApi.Controllers;

[ApiController]
[Route("scoring/strategies")]
public class ScoringStrategyController : ControllerBase
{
    private readonly IScoringStrategyService _scoringStrategyService;

    public ScoringStrategyController(IScoringStrategyService scoringStrategyService)
    {
        _scoringStrategyService = scoringStrategyService;
    }

    [HttpGet]
    public IActionResult GetStrategies()
    {
        // TODO: Implementar
        throw new NotImplementedException();
    }
}
