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
        var response = (UserWithAllResponse)result;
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

    [HttpGet]
    [AuthorizationFilter("administrator")]
    public IActionResult GetAllUsers()
    {
        var result = _userService.GetAllUsers();
        var response = (List<UserWithAllResponse>)result;
        return Ok(response);
    }

    [HttpGet("{id}")]
    [AuthorizationFilter("administrator")]
    public IActionResult GetUserById(Guid id)
    {
        var result = _userService.GetUserById(id);
        var response = (UserWithAllResponse)result;
        return Ok(response);
    }
}
