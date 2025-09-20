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

    [HttpPut("profile")]
    [AuthenticationFilter]
    [AuthorizationFilter]
    public IActionResult UpdateProfile([FromBody] UserProfileUpdateRequest request)
    {
        // TODO: Obtener userId del usuario logueado desde el contexto de autenticación
        // Por ahora usamos un GUID temporal para que compile
        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        var user = request.ToEntity(userId);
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
}
