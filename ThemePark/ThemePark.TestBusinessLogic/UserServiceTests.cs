using Moq;
using ThemePark.BusinessLogic;
using ThemePark.Entities;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.TestBusinessLogic;

[TestClass]
public class UserServiceTests
{
    private Mock<IUserRepository> _mockUserRepository = null!;
    private IUserService _userService = null!;
    private User _testUser = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockUserRepository = new Mock<IUserRepository>(MockBehavior.Strict);
        _userService = new UserService(_mockUserRepository.Object);

        _testUser = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan",
            Apellido = "Pérez",
            Email = "juan@example.com",
            Contraseña = "password123",
            FechaNacimiento = DateTime.Now.AddYears(-25),
            FechaRegistro = DateTime.Now
        };
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _mockUserRepository = null!;
        _userService = null!;
        _testUser = null!;
    }

    [TestMethod]
    public void UserService_Register_ShouldReturnUserWithValidId()
    {
        _mockUserRepository.Setup(r => r.ExistsByEmail(_testUser.Email)).Returns(false);
        _mockUserRepository.Setup(r => r.Add(_testUser)).Returns(_testUser);

        var result = _userService.Register(_testUser);

        Assert.IsNotNull(result);
        Assert.AreEqual(_testUser.Id, result.Id);
        Assert.AreEqual(_testUser.Nombre, result.Nombre);
        _mockUserRepository.Verify(r => r.Add(_testUser), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void UserService_Register_ShouldThrowArgumentException_WhenEmailAlreadyExists()
    {
        _mockUserRepository.Setup(r => r.ExistsByEmail(_testUser.Email)).Returns(true);

        _userService.Register(_testUser);
    }

    [TestMethod]
    public void UserService_UpdateProfile_ShouldReturnUpdatedUser()
    {
        var updatedUser = new User
        {
            Id = _testUser.Id,
            Nombre = "Carlos",
            Apellido = "González",
            Email = _testUser.Email,
            Contraseña = _testUser.Contraseña,
            FechaNacimiento = _testUser.FechaNacimiento,
            FechaRegistro = _testUser.FechaRegistro
        };

        _mockUserRepository.Setup(r => r.GetById(updatedUser.Id)).Returns(updatedUser);
        _mockUserRepository.Setup(r => r.Update(updatedUser)).Returns(updatedUser);

        var result = _userService.UpdateProfile(updatedUser);

        Assert.IsNotNull(result);
        Assert.AreEqual(updatedUser.Nombre, result.Nombre);
        Assert.AreEqual(updatedUser.Apellido, result.Apellido);
        _mockUserRepository.Verify(r => r.Update(updatedUser), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void UserService_UpdateProfile_ShouldThrowArgumentException_WhenUserNotExists()
    {
        var nonExistentUser = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "NoExiste",
            Apellido = "Usuario",
            Email = "noexiste@example.com",
            Contraseña = "password123",
            FechaNacimiento = DateTime.Now.AddYears(-25),
            FechaRegistro = DateTime.Now
        };

        _mockUserRepository.Setup(r => r.GetById(nonExistentUser.Id)).Returns((User)null!);

        _userService.UpdateProfile(nonExistentUser);
    }
}
