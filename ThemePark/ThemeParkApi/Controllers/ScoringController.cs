using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Scoring;
using ThemeParkApi.Filters;

namespace ThemeParkApi.Controllers;

[ApiController]
[Route("scoring")]
[AuthenticationFilter]
public class ScoringController(IRankingService rankingService) : ControllerBase
{
    private readonly IRankingService _rankingService = rankingService;

    [HttpGet("ranking")]
    [AuthorizationFilterAttribute]
    public IActionResult GetRanking()
    {
        var ranking = _rankingService.GetDailyRanking();
        return Ok(ranking);
    }
}