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
}
