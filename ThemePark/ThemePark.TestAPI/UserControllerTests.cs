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
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _controller = null!;
        _mockUserService = null!;
        _validRequest = null!;
        _expectedResponse = null!;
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
}
