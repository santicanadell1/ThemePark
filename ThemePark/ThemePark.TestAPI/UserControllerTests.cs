using Microsoft.AspNetCore.Mvc;
using Moq;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Users;
using ThemeParkApi.Controllers;

namespace ThemePark.TestAPI;

[TestClass]
public class UserControllerTests
{
    private UserController _controller = null!;
    private Mock<IUserService> _mockUserService = null!;
    private UserRegisterRequest _validRequest = null!;
    private UserRegisterResponse _expectedResponse = null!;
    private UserProfileUpdateRequest _profileUpdateRequest = null!;
    private UserProfileUpdateResponse _expectedProfileResponse = null!;
    private List<UserWithAllResponse> _expectedUsersList = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockUserService = new Mock<IUserService>(MockBehavior.Strict);
        _controller = new UserController(_mockUserService.Object);

        _validRequest = new UserRegisterRequest
        {
            Nombre = "Juan",
            Apellido = "Pérez",
            Email = "juan@email.com",
            Contraseña = "password123",
            FechaNacimiento = "1990-01-15"
        };

        _expectedResponse = new UserRegisterResponse
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan",
            Apellido = "Pérez",
            Email = "juan@email.com",
            FechaNacimiento = "1990-01-15",
            NivelMembresia = "Estándar",
            Rol = "Visitante",
            FechaRegistro = "2025-09-19T10:30:00"
        };

        _profileUpdateRequest = new UserProfileUpdateRequest
        {
            Nombre = "Carlos",
            Apellido = "González",
            FechaNacimiento = "1985-05-20"
        };

        _expectedProfileResponse = new UserProfileUpdateResponse
        {
            Id = Guid.NewGuid(),
            Nombre = "Carlos",
            Apellido = "González",
            Email = "juan@email.com",
            FechaNacimiento = "1985-05-20",
            NivelMembresia = "Estándar",
            FechaRegistro = "2025-09-19T10:30:00"
        };

        _expectedUsersList = new List<UserWithAllResponse>
        {
            new UserWithAllResponse
            {
                Id = Guid.NewGuid(),
                Nombre = "Juan",
                Apellido = "Pérez",
                Email = "juan@email.com",
                FechaNacimiento = "1990-01-15",
                NivelMembresia = "Estándar",
                Rol = "Visitante"
            },
            new UserWithAllResponse
            {
                Id = Guid.NewGuid(),
                Nombre = "María",
                Apellido = "García",
                Email = "maria@email.com",
                FechaNacimiento = "1985-03-20",
                NivelMembresia = "Premium",
                Rol = "Administrador"
            }
        };
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _controller = null!;
        _mockUserService = null!;
        _validRequest = null!;
        _expectedResponse = null!;
        _profileUpdateRequest = null!;
        _expectedProfileResponse = null!;
        _expectedUsersList = null!;
    }

    [TestMethod]
    public void Register_ShouldReturnCreated_WhenValidRequest()
    {
        _mockUserService.Setup(x => x.Register(It.IsAny<UserRegisterRequest>()))
                       .Returns(_expectedResponse);

        var result = _controller.Register(_validRequest);

        Assert.IsInstanceOfType(result, typeof(CreatedResult));
        var createdResult = (CreatedResult)result;
        Assert.AreEqual(201, createdResult.StatusCode);

        var response = (UserRegisterResponse)createdResult.Value!;
        Assert.AreEqual(_expectedResponse.Nombre, response.Nombre);
        Assert.AreEqual("Estándar", response.NivelMembresia);
        Assert.AreEqual("Visitante", response.Rol);

        _mockUserService.Verify(x => x.Register(It.IsAny<UserRegisterRequest>()), Times.Once);
    }

    [TestMethod]
    public void UpdateProfile_ShouldReturnOk_WhenValidRequest()
    {
        _mockUserService.Setup(x => x.UpdateProfile(It.IsAny<UserProfileUpdateRequest>()))
                       .Returns(_expectedProfileResponse);

        var result = _controller.UpdateProfile(_profileUpdateRequest);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = (OkObjectResult)result;
        Assert.AreEqual(200, okResult.StatusCode);

        var response = (UserProfileUpdateResponse)okResult.Value!;
        Assert.AreEqual(_expectedProfileResponse.Nombre, response.Nombre);
        Assert.AreEqual(_expectedProfileResponse.Apellido, response.Apellido);

        _mockUserService.Verify(x => x.UpdateProfile(It.IsAny<UserProfileUpdateRequest>()), Times.Once);
    }

    [TestMethod]
    public void GetAllUsers_ShouldReturnOk_WhenRequestedByAdmin()
    {
        _mockUserService.Setup(x => x.GetAllUsers())
                       .Returns(_expectedUsersList);

        var result = _controller.GetAllUsers();

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = (OkObjectResult)result;
        Assert.AreEqual(200, okResult.StatusCode);

        var response = (List<UserWithAllResponse>)okResult.Value!;
        Assert.AreEqual(2, response.Count);
        Assert.AreEqual(_expectedUsersList[0].Nombre, response[0].Nombre);
        Assert.AreEqual(_expectedUsersList[1].Rol, response[1].Rol);

        _mockUserService.Verify(x => x.GetAllUsers(), Times.Once);
    }
}
