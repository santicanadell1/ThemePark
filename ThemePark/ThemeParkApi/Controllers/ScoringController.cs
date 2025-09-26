using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Scoring;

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
        var response = ranking.Select(RankingResponseModel.FromEntity).ToList();
        return Ok(response);
    }
}
