using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Scoring;
using ThemeParkApi.Filters;

namespace ThemeParkApi.Controllers;

[ApiController]
[Route("scoring")]
[ExceptionFilter]
public class ScoringController(IRankingService rankingService) : ControllerBase
{
    private readonly IRankingService _rankingService = rankingService;

    [HttpGet("ranking")]
    [AuthenticationFilter]
    [AuthorizationFilterAttribute("AdministradorParque")]

    public IActionResult GetRanking()
    {
        var ranking = _rankingService.GetDailyRanking();
        var response = ranking.Select(RankingResponseModel.FromEntity).ToList();
        return Ok(response);
    }
}
