using Moq;
using ThemePark.BusinessLogic;
using ThemePark.Entities;
using ThemePark.Entities.Roles;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.TestBusinessLogic;

[TestClass]
public class UserServiceTests
{
    private Mock<IUserRepository> _mockUserRepository = null!;
    private IUserService _userService = null!;
    private User _testUser = null!;
    private User _testUser2 = null!;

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
            FechaRegistro = DateTime.Now,
            CodigoIdentificacion = "ABC12345"
        };

        _testUser2 = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "María",
            Apellido = "González",
            Email = "maria@example.com",
            Contraseña = "password456",
            FechaNacimiento = DateTime.Now.AddYears(-30),
            FechaRegistro = DateTime.Now
        };
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _mockUserRepository = null!;
        _userService = null!;
        _testUser = null!;
        _testUser2 = null!;
    }

    [TestMethod]
    public void UserService_Register_ShouldReturnUserWithValidId()
    {
        _mockUserRepository.Setup(r => r.ExistsByEmail(_testUser.Email)).Returns(false);
        _mockUserRepository.Setup(r => r.ExistsByCodigoIdentificacion(It.IsAny<string>())).Returns(false);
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
        _mockUserRepository.Setup(r => r.ExistsByEmailExcludingUser(updatedUser.Email, updatedUser.Id)).Returns(false);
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

        _mockUserRepository.Setup(r => r.GetById(nonExistentUser.Id))
                          .Throws(new ArgumentException($"Usuario con ID {nonExistentUser.Id} no encontrado", nameof(nonExistentUser.Id)));

        _userService.UpdateProfile(nonExistentUser);
    }

    [TestMethod]
    public void UserService_GetAllUsers_ShouldReturnListOfUsers()
    {
        var userList = new List<User> { _testUser, _testUser2 };
        _mockUserRepository.Setup(r => r.GetAll()).Returns(userList);

        var result = _userService.GetAllUsers();

        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(_testUser.Id, result[0].Id);
        Assert.AreEqual(_testUser2.Id, result[1].Id);
        _mockUserRepository.Verify(r => r.GetAll(), Times.Once);
    }

    [TestMethod]
    public void UserService_GetUserById_ShouldReturnUser()
    {
        _mockUserRepository.Setup(r => r.GetById(_testUser.Id)).Returns(_testUser);

        var result = _userService.GetUserById(_testUser.Id);

        Assert.IsNotNull(result);
        Assert.AreEqual(_testUser.Id, result.Id);
        Assert.AreEqual(_testUser.Nombre, result.Nombre);
        _mockUserRepository.Verify(r => r.GetById(_testUser.Id), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void UserService_GetUserById_ShouldThrowArgumentException_WhenUserNotExists()
    {
        var nonExistentId = Guid.NewGuid();
        _mockUserRepository.Setup(r => r.GetById(nonExistentId))
                          .Throws(new ArgumentException($"Usuario con ID {nonExistentId} no encontrado", nameof(nonExistentId)));

        _userService.GetUserById(nonExistentId);
    }

    [TestMethod]
    public void UpdateUserPrivileges_ShouldCallRepositoryUpdateAdmin_WhenValidUser()
    {
        var privilegeUser = new User
        {
            Id = _testUser.Id,
            Roles = [new RolAdministradorParque(), new RolOperadorAtraccion()]
        };

        _mockUserRepository.Setup(r => r.GetById(_testUser.Id))
                          .Returns(_testUser);
        _mockUserRepository.Setup(r => r.UpdateAdmin(It.IsAny<User>()))
                          .Returns(privilegeUser);

        var result = _userService.UpdateUserPrivileges(privilegeUser);

        Assert.IsNotNull(result);
        Assert.AreEqual(privilegeUser.Id, result.Id);
        Assert.AreEqual(2, result.Roles.Count);
        Assert.IsTrue(result.Roles.Any(r => r is RolAdministradorParque));
        Assert.IsTrue(result.Roles.Any(r => r is RolOperadorAtraccion));

        _mockUserRepository.Verify(r => r.GetById(_testUser.Id), Times.Once);
        _mockUserRepository.Verify(r => r.UpdateAdmin(It.IsAny<User>()), Times.Once);
    }

    [TestMethod]
    public void UpdateProfile_ShouldNotValidateEmail_WhenEmailIsEmpty()
    {
        var userWithEmptyEmail = new User
        {
            Id = _testUser.Id,
            Nombre = "Juan Updated",
            Apellido = "Pérez Updated",
            Email = string.Empty,
            Contraseña = _testUser.Contraseña,
            FechaNacimiento = _testUser.FechaNacimiento,
            FechaRegistro = _testUser.FechaRegistro
        };

        _mockUserRepository.Setup(r => r.GetById(userWithEmptyEmail.Id)).Returns(userWithEmptyEmail);
        _mockUserRepository.Setup(r => r.Update(userWithEmptyEmail)).Returns(userWithEmptyEmail);

        var result = _userService.UpdateProfile(userWithEmptyEmail);

        Assert.IsNotNull(result);
        _mockUserRepository.Verify(r => r.GetById(userWithEmptyEmail.Id), Times.Once);
        _mockUserRepository.Verify(r => r.Update(userWithEmptyEmail), Times.Once);
        _mockUserRepository.Verify(r => r.ExistsByEmailExcludingUser(It.IsAny<string>(), It.IsAny<Guid>()), Times.Never);
    }

    
    [TestMethod]
    public void UpdateProfile_ShouldThrowInvalidOperationException_WhenEmailAlreadyInUseByAnotherUser()
    {
        var userWithDuplicateEmail = new User
        {
            Id = _testUser.Id,
            Nombre = "Juan Updated",
            Apellido = "Pérez Updated",
            Email = "maria@example.com", // Email que ya existe en otro usuario
            Contraseña = _testUser.Contraseña,
            FechaNacimiento = _testUser.FechaNacimiento,
            FechaRegistro = _testUser.FechaRegistro
        };

        _mockUserRepository.Setup(r => r.GetById(userWithDuplicateEmail.Id)).Returns(userWithDuplicateEmail);
        _mockUserRepository.Setup(r => r.ExistsByEmailExcludingUser(userWithDuplicateEmail.Email, userWithDuplicateEmail.Id)).Returns(true);

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            _userService.UpdateProfile(userWithDuplicateEmail));

        Assert.AreEqual($"El email {userWithDuplicateEmail.Email} ya está en uso por otro usuario", exception.Message);
        _mockUserRepository.Verify(r => r.GetById(userWithDuplicateEmail.Id), Times.Once);
        _mockUserRepository.Verify(r => r.ExistsByEmailExcludingUser(userWithDuplicateEmail.Email, userWithDuplicateEmail.Id), Times.Once);
        _mockUserRepository.Verify(r => r.Update(It.IsAny<User>()), Times.Never);
    }

    [TestMethod]
    public void Delete_ShouldCallRepositoryDelete_WhenValidId()
    {
        _mockUserRepository.Setup(r => r.GetById(_testUser.Id)).Returns(_testUser);
        _mockUserRepository.Setup(r => r.Delete(_testUser.Id));

        _userService.Delete(_testUser.Id);

        _mockUserRepository.Verify(r => r.GetById(_testUser.Id), Times.Once);
        _mockUserRepository.Verify(r => r.Delete(_testUser.Id), Times.Once);
    }

    [TestMethod]
    public void Register_ShouldGenerateUniqueCodigoIdentificacion_WhenUserHasEmptyCode()
    {
        var userWithoutCode = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Test",
            Apellido = "User",
            Email = "test@email.com",
            Contraseña = "password123",
            FechaNacimiento = DateTime.Now.AddYears(-25),
            CodigoIdentificacion = string.Empty
        };

        _mockUserRepository.Setup(r => r.ExistsByEmail("test@email.com")).Returns(false);
        _mockUserRepository.Setup(r => r.ExistsByCodigoIdentificacion(It.IsAny<string>())).Returns(false);
        _mockUserRepository.Setup(r => r.Add(It.IsAny<User>())).Returns((User u) => u);

        var result = _userService.Register(userWithoutCode);

        Assert.IsNotNull(result);
        Assert.IsFalse(string.IsNullOrEmpty(result.CodigoIdentificacion));
        Assert.AreNotEqual(string.Empty, result.CodigoIdentificacion);
        _mockUserRepository.Verify(r => r.ExistsByCodigoIdentificacion(It.IsAny<string>()), Times.AtLeastOnce);
        _mockUserRepository.Verify(r => r.Add(It.IsAny<User>()), Times.Once);
    }

    [TestMethod]
    public void GetUserByCodigoIdentificacion_ShouldReturnUser_WhenValidCodigoIdentificacion()
    {
        _mockUserRepository.Setup(r => r.GetByCodigoIdentificacion(_testUser.CodigoIdentificacion)).Returns(_testUser);

        var result = _userService.GetUserByCodigoIdentificacion(_testUser.CodigoIdentificacion);

        Assert.IsNotNull(result);
        Assert.AreEqual(_testUser.Id, result.Id);
        Assert.AreEqual(_testUser.Nombre, result.Nombre);
        Assert.AreEqual(_testUser.CodigoIdentificacion, result.CodigoIdentificacion);
        _mockUserRepository.Verify(r => r.GetByCodigoIdentificacion(_testUser.CodigoIdentificacion), Times.Once);
    }
}
