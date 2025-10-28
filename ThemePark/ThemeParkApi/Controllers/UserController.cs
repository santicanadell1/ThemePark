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
        var user = request.ToEntity();
        var result = _userService.Register(user);
        var response = UserWithAllResponse.FromEntity(result);
        return Created(string.Empty, response);
    }

    [HttpPut("{codigoIdentificacion}")]
    [AuthenticationFilter]
    [AuthorizationFilterAttribute]
    public IActionResult UpdateProfile(string codigoIdentificacion, [FromBody] UserProfileUpdateRequest request)
    {
        var existingUser = _userService.GetUserByCodigoIdentificacion(codigoIdentificacion);
        var user = request.ToEntity(existingUser.Id);
        var result = _userService.UpdateProfile(user);
        var response = UserProfileUpdateResponse.FromEntity(result);
        return Ok(response);
    }

    [HttpGet]
    [AuthenticationFilter]
    [AuthorizationFilterAttribute("AdministradorParque")]
    public IActionResult GetAllUsers()
    {
        var result = _userService.GetAllUsers();
        var response = result.Select(UserWithAllResponse.FromEntity).ToList();
        return Ok(response);
    }

    [HttpGet("{id}")]
    [AuthenticationFilter]
    [AuthorizationFilterAttribute("AdministradorParque")]
    public IActionResult GetUserById(Guid id)
    {
        var result = _userService.GetUserById(id);
        var response = UserWithAllResponse.FromEntity(result);
        return Ok(response);
    }

    [HttpPut("{id}/admin")]
    [AuthenticationFilter]
    [AuthorizationFilterAttribute("AdministradorParque")]
    public IActionResult UpdateUserAdmin(Guid id, [FromBody] UserAdminUpdateRequest request)
    {
        var user = request.ToEntity(id);
        var result = _userService.UpdateUserPrivileges(user);
        var response = UserWithAllResponse.FromEntity(result);
        return Ok(response);
    }

    [HttpDelete("{id}")]
    [AuthenticationFilter]
    [AuthorizationFilterAttribute("AdministradorParque")]
    public IActionResult DeleteUser(Guid id)
    {
        _userService.Delete(id);
        return NoContent();
    }

    [HttpGet("points/history")]
    [AuthenticationFilter]
    public IActionResult GetUserPointHistory()
    {
        var result = _userService.GetUserPointHistory();
        var response = result.Select(PointHistoryResponseModel.FromDynamic).ToList();
        return Ok(response);
    }

    [HttpGet("points")]
    public IActionResult GetUserPoints()
    {
        // var result = _userService.GetUserPoints();
        var result = new { PuntosDisponibles = 0, PuntosAcumulados = 0, PuntosGastados = 0 };
        var response = UserPointsResponseModel.FromDynamic(result);
        return Ok(response);
    }
}
