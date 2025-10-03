using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic;
using ThemePark.Models.ScoringStrategy;
using ThemeParkApi.Filters;

namespace ThemeParkApi.Controllers;

[ApiController]
[Route("scoring/strategies")]
[ExceptionFilter]
public class ScoringStrategyController(IScoringStrategyService scoringStrategyService) : ControllerBase
{
    private readonly IScoringStrategyService _scoringStrategyService = scoringStrategyService;

    [HttpGet]
    public IActionResult GetStrategies()
    {
        var strategiesDto = ScoringStrategyDto.FromEntities(_scoringStrategyService.GetAllStrategies());
        return Ok(strategiesDto);
    }

    [HttpGet("{nombre}")]
    public IActionResult GetStrategy(string nombre)
    {
        var strategyDto = ScoringStrategyDto.FromEntity(_scoringStrategyService.GetByName(nombre));
        return Ok(strategyDto);
    }

    [HttpPost]
    public IActionResult CreateStrategy([FromBody] CreateScoringStrategyDto createDto)
    {
        var createdDto = ScoringStrategyDto.FromEntity(_scoringStrategyService.Create(createDto.ToEntity()));
        return CreatedAtAction(nameof(GetStrategy), new { nombre = createdDto.Name }, createdDto);
    }

    [HttpPatch("{nombre}/activate")]
    public IActionResult ToggleActiveStrategy(string nombre)
    {
        var updatedDto = ScoringStrategyDto.FromEntity(_scoringStrategyService.ToggleActive(nombre));
        return Ok(updatedDto);
    }

    [HttpPatch("deactivate")]
    public IActionResult DeactivateStrategy()
    {
        _scoringStrategyService.Deactivate();
        return Ok();
    }

    [HttpPatch("{nombre}")]
    public IActionResult UpdateStrategy(string nombre, [FromBody] UpdateScoringStrategyDto updateDto)
    {
        var updatedEntity = _scoringStrategyService.Update(nombre, updateDto.ToEntity());
        var updatedDto = ScoringStrategyDto.FromEntity(updatedEntity);
        return Ok(updatedDto);
    }

    [HttpDelete("{nombre}")]
    public IActionResult DeleteStrategy(string nombre)
    {
        _scoringStrategyService.Delete(nombre);
        return NoContent();
    }
}
