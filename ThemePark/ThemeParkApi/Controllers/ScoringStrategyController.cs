using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic.Services;
using ThemePark.Models.DTOs.ScoringStrategy;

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
        var strategies = _scoringStrategyService.GetAllStrategies();
        return Ok(strategies);
    }

    [HttpGet("{nombre}")]
    public IActionResult GetStrategy(string nombre)
    {
        var strategies = _scoringStrategyService.GetByName(nombre);
        return Ok(strategies);
    }

    [HttpPost]
    public IActionResult CreateStrategy(CreateScoringStrategyDto createDto)
    {
        var strategy = _scoringStrategyService.Create(createDto);
        return CreatedAtAction(nameof(GetStrategy), new { nombre = strategy.Name }, strategy);
    }

    [HttpPatch("{nombre}/activate")]
    public IActionResult ToggleActiveStrategy(string nombre)
    {
        var strategy = _scoringStrategyService.ToggleActive(nombre);
        return Ok(strategy);
    }

    public IActionResult UpdateStrategy(string nombre, UpdateScoringStrategyDto updateDto)
    {
        throw new NotImplementedException();
    }
}
