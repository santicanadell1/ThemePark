using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic.Services;
using ThemePark.Models.DTOs.ScoringStrategy;
using ThemeParkApi.Filters;

namespace ThemeParkApi.Controllers;

[ApiController]
[Route("scoring/strategies")]
[ExceptionFilter]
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
        var strategy = _scoringStrategyService.GetByName(nombre);
        return Ok(strategy);
    }

    [HttpPost]
    public IActionResult CreateStrategy([FromBody] CreateScoringStrategyDto createDto)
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

    [HttpPatch("{nombre}")]
    public IActionResult UpdateStrategy(string nombre, [FromBody] UpdateScoringStrategyDto updateDto)
    {
        var strategy = _scoringStrategyService.Update(nombre, updateDto);
        return Ok(strategy);
    }

    [HttpDelete("{nombre}")]
    public IActionResult DeleteStrategy(string nombre)
    {
        _scoringStrategyService.Delete(nombre);
        return NoContent();
    }
}
