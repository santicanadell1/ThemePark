using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic;

namespace ThemeParkApi.Controllers;

[ApiController]
[Route("scoring")]
[ThemeParkApi.Filters.AuthenticationFilter]
public class ScoringController(IRankingService rankingService) : ControllerBase
{
    private readonly IRankingService _rankingService = rankingService;

    [HttpGet("ranking")]
    [ThemeParkApi.Filters.AuthorizationFilterAttribute]
    public IActionResult GetRanking()
    {
        var ranking = _rankingService.GetDailyRanking();
        return Ok(ranking);
    }
}
