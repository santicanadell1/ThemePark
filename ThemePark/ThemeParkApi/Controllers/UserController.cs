using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Users;
using ThemeParkApi.Filters;

namespace ThemeParkApi.Controllers;

[ApiController]
[Route("users")]
public class UserController(IUserService userService) : ControllerBase
{
    private readonly IUserService _userService = userService;

    [HttpPost("register")]
    public IActionResult Register([FromBody] UserRegisterRequest request)
    {
        var result = _userService.Register(request);
        var response = (UserRegisterResponse)result;
        return Created(string.Empty, response);
    }

    [HttpPut("profile")]
    [AuthorizationFilter]
    public IActionResult UpdateProfile([FromBody] UserProfileUpdateRequest request)
    {
        var result = _userService.UpdateProfile(request);
        var response = (UserProfileUpdateResponse)result;
        return Ok(response);
    }
}
