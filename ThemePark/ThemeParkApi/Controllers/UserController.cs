using Microsoft.AspNetCore.Mvc;
using ThemePark.Enums;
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
        var user = request.ToEntity();
        var result = _userService.Register(user);
        var response = UserWithAllResponse.FromEntity(result);
        return Created(string.Empty, response);
    }

    [HttpPut("{id}")]
    [AuthenticationFilter]
    [AuthorizationFilter]
    public IActionResult UpdateProfile(Guid id, [FromBody] UserProfileUpdateRequest request)
    {
        var user = request.ToEntity(id);
        var result = _userService.UpdateProfile(user);
        var response = UserProfileUpdateResponse.FromEntity(result);
        return Ok(response);
    }

    [HttpGet]
    [AuthenticationFilter]
    [AuthorizationFilter(Rol.AdministradorParque)]
    public IActionResult GetAllUsers()
    {
        var result = _userService.GetAllUsers();
        var response = result.Select(UserWithAllResponse.FromEntity).ToList();
        return Ok(response);
    }

    [HttpGet("{id}")]
    [AuthenticationFilter]
    [AuthorizationFilter(Rol.AdministradorParque)]
    public IActionResult GetUserById(Guid id)
    {
        var result = _userService.GetUserById(id);
        var response = UserWithAllResponse.FromEntity(result);
        return Ok(response);
    }

    [HttpPut("{id}/admin")]
    [AuthenticationFilter]
    [AuthorizationFilter(Rol.AdministradorParque)]
    public IActionResult UpdateUserAdmin(Guid id, [FromBody] UserAdminUpdateRequest request)
    {
        var user = request.ToEntity(id);
        var result = _userService.UpdateUserPrivileges(user);
        var response = UserWithAllResponse.FromEntity(result);
        return Ok(response);
    }
}
