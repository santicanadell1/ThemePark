using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Rewards;
using ThemeParkApi.Filters;

namespace ThemeParkApi.Controllers;

[ApiController]
[Route("rewards")]
public class RewardsController(IRewardsBusinessLogic rewardsBusinessLogic) : ControllerBase
{
    private readonly IRewardsBusinessLogic _rewardsBusinessLogic = rewardsBusinessLogic;

    [HttpPost]
    [AuthenticationFilter]
    [AuthorizationFilter("AdministradorParque")]
    public IActionResult CreateReward(CreateRewardRequest request)
    {
        var result = _rewardsBusinessLogic.CreateReward(request.Nombre, request.Descripcion, request.CostoPuntos!.Value, request.CantidadDisponible!.Value, request.NivelMembresiaRequerido);
        return Created(string.Empty, result);
    }

    [HttpDelete("{id}")]
    [AuthenticationFilter]
    [AuthorizationFilter("AdministradorParque")]
    public IActionResult DeleteReward(int id)
    {
        _rewardsBusinessLogic.DeleteReward(id);
        return NoContent();
    }

    [HttpGet]
    [AuthenticationFilter]
    public IActionResult GetAllRewards()
    {
        return Ok(_rewardsBusinessLogic.GetAllRewards());
    }

    [HttpGet("{id}")]
    [AuthenticationFilter]
    public IActionResult GetRewardById(int id)
    {
        return Ok(_rewardsBusinessLogic.GetRewardById(id));
    }

    [HttpPut("{id}")]
    [AuthenticationFilter]
    [AuthorizationFilter("AdministradorParque")]
    public IActionResult UpdateReward(int id, UpdateRewardRequest request)
    {
        var result = _rewardsBusinessLogic.UpdateReward(id, request.Descripcion, request.CostoPuntos, request.CantidadDisponible, request.NivelMembresiaRequerido);
        return Ok(result);
    }

    [HttpGet("user")]
    [AuthenticationFilter]
    public IActionResult GetAvailableRewardsForUser()
    {
        return Ok(_rewardsBusinessLogic.GetAvailableRewardsForUser());
    }

    [HttpPost("{id}/exchange")]
    [AuthenticationFilter]
    public IActionResult ExchangeReward(int id)
    {
        var result = _rewardsBusinessLogic.ExchangeReward(id);
        return Created(string.Empty, result);
    }

    [HttpGet("user/exchanges")]
    [AuthenticationFilter]
    public IActionResult GetUserExchanges()
    {
        return Ok(_rewardsBusinessLogic.GetUserExchanges());
    }
}
