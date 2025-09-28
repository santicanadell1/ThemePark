using Microsoft.EntityFrameworkCore;
using ThemePark.DataAccess;
using ThemePark.DataAccess.Repositories;
using ThemePark.Entities;
using ThemePark.Enums;

namespace ThemePark.TestDataAccess;

[TestClass]
public class UserRepositoryTests
{
    private ThemeParkDbContext _context = null!;
    private UserRepository _repository = null!;
    private User _testUser = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        var options = new DbContextOptionsBuilder<ThemeParkDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ThemeParkDbContext(options);
        _repository = new UserRepository(_context);

        _testUser = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan",
            Apellido = "Pérez",
            Email = "juan@email.com",
            Contraseña = "password123",
            FechaNacimiento = DateTime.Parse("1990-01-15"),
            NivelMembresia = NivelMembresia.Estándar,
            Roles = [Rol.Visitante],
            FechaRegistro = DateTime.Now
        };
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _context.Dispose();
        _context = null!;
        _repository = null!;
        _testUser = null!;
    }

    [TestMethod]
    public void Add_ShouldReturnUser_WhenValidUserProvided()
    {
        var result = _repository.Add(_testUser);

        Assert.IsNotNull(result);
        Assert.AreEqual(_testUser.Id, result.Id);
        Assert.AreEqual(_testUser.Email, result.Email);
        Assert.AreEqual(_testUser.Nombre, result.Nombre);
    }

    [TestMethod]
    public void ExistsByEmail_ShouldReturnTrue_WhenEmailExists()
    {
        _repository.Add(_testUser);

        var result = _repository.ExistsByEmail("juan@email.com");

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void GetAll_ShouldReturnAllUsers_WhenUsersExist()
    {
        var user2 = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "María",
            Apellido = "García",
            Email = "maria@email.com",
            Contraseña = "password456",
            FechaNacimiento = DateTime.Parse("1988-03-20"),
            NivelMembresia = NivelMembresia.Premium,
            Roles = [Rol.AdministradorParque],
            FechaRegistro = DateTime.Now
        };

        _repository.Add(_testUser);
        _repository.Add(user2);

        var result = _repository.GetAll();

        Assert.AreEqual(2, result.Count);
        Assert.IsTrue(result.Any(u => u.Email == "juan@email.com"));
        Assert.IsTrue(result.Any(u => u.Email == "maria@email.com"));
    }

    [TestMethod]
    public void GetById_ShouldReturnUser_WhenUserExists()
    {
        _repository.Add(_testUser);

        var result = _repository.GetById(_testUser.Id);

        Assert.IsNotNull(result);
        Assert.AreEqual(_testUser.Id, result.Id);
        Assert.AreEqual(_testUser.Email, result.Email);
        Assert.AreEqual(_testUser.Nombre, result.Nombre);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void GetById_ShouldThrowArgumentException_WhenUserNotFound()
    {
        var nonExistentId = Guid.NewGuid();

        _repository.GetById(nonExistentId);
    }

    [TestMethod]
    public void Update_ShouldReturnUpdatedUser_WhenValidUserProvided()
    {
        _repository.Add(_testUser);

        var updatedUser = new User
        {
            Id = _testUser.Id,
            Nombre = "Juan Carlos",
            Apellido = "Pérez González",
            Email = "nuevo@email.com",
            Contraseña = "nuevapassword123",
            FechaNacimiento = DateTime.Parse("1985-03-10"),
            NivelMembresia = NivelMembresia.Premium, // Esto NO debería cambiar
            Roles = [Rol.AdministradorParque], // Esto NO debería cambiar
            FechaRegistro = DateTime.Now // Esto NO debería cambiar
        };

        var result = _repository.Update(updatedUser);

        Assert.IsNotNull(result);
        Assert.AreEqual(updatedUser.Id, result.Id);

        // Campos que SÍ deben actualizarse
        Assert.AreEqual("Juan Carlos", result.Nombre);
        Assert.AreEqual("Pérez González", result.Apellido);
        Assert.AreEqual("nuevo@email.com", result.Email);
        Assert.AreEqual("nuevapassword123", result.Contraseña);
        Assert.AreEqual(DateTime.Parse("1985-03-10"), result.FechaNacimiento);

        // Campos que NO deben cambiar (mantienen valores originales)
        Assert.AreEqual(_testUser.NivelMembresia, result.NivelMembresia); // Debe ser Estándar
        Assert.AreEqual(_testUser.Roles[0], result.Roles[0]); // Debe ser Visitante
        Assert.AreEqual(_testUser.FechaRegistro.Date, result.FechaRegistro.Date); // Debe mantener fecha original
    }

    [TestMethod]
    public void Add_ShouldPersistMultipleRoles_WhenUserHasMultipleRoles()
    {
        var userWithMultipleRoles = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Admin",
            Apellido = "Operador",
            Email = "admin.operador@email.com",
            Contraseña = "password123",
            FechaNacimiento = DateTime.Parse("1980-01-01"),
            NivelMembresia = NivelMembresia.Premium,
            Roles = [Rol.AdministradorParque, Rol.OperadorAtraccion],
            FechaRegistro = DateTime.Now
        };

        var result = _repository.Add(userWithMultipleRoles);

        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Roles.Count);
        Assert.IsTrue(result.Roles.Contains(Rol.AdministradorParque));
        Assert.IsTrue(result.Roles.Contains(Rol.OperadorAtraccion));
    }

    [TestMethod]
    public void UpdateAdmin_ShouldUpdateRolesAndMembership_WhenValidUserProvided()
    {
        _repository.Add(_testUser);

        var adminUpdate = new User
        {
            Id = _testUser.Id,
            Roles = [Rol.AdministradorParque, Rol.OperadorAtraccion],
            NivelMembresia = NivelMembresia.VIP
        };

        var result = _repository.UpdateAdmin(adminUpdate);

        Assert.IsNotNull(result);
        Assert.AreEqual(_testUser.Id, result.Id);

        // Admin puede cambiar roles y membresía
        Assert.AreEqual(2, result.Roles.Count);
        Assert.IsTrue(result.Roles.Contains(Rol.AdministradorParque));
        Assert.IsTrue(result.Roles.Contains(Rol.OperadorAtraccion));
        Assert.AreEqual(NivelMembresia.VIP, result.NivelMembresia);

        // Otros campos no deben cambiar
        Assert.AreEqual(_testUser.Nombre, result.Nombre);
        Assert.AreEqual(_testUser.Email, result.Email);
        Assert.AreEqual(_testUser.FechaRegistro.Date, result.FechaRegistro.Date);
    }

    [TestMethod]
    public void ExistsByEmailExcludingUser_ShouldReturnFalse_WhenEmailBelongsToSameUser()
    {
        _repository.Add(_testUser);

        var result = _repository.ExistsByEmailExcludingUser(_testUser.Email, _testUser.Id);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void GetByEmailAndPassword_ShouldReturnUser_WhenCredentialsAreValid()
    {
        _repository.Add(_testUser);

        var result = _repository.GetByEmailAndPassword("juan@email.com", "password123");

        Assert.IsNotNull(result);
        Assert.AreEqual(_testUser.Id, result.Id);
        Assert.AreEqual(_testUser.Email, result.Email);
        Assert.AreEqual(_testUser.Nombre, result.Nombre);
    }

    [TestMethod]
    public void GetByEmailAndPassword_ShouldReturnNull_WhenCredentialsAreInvalid()
    {
        _repository.Add(_testUser);

        var result = _repository.GetByEmailAndPassword("juan@email.com", "wrongpassword");

        Assert.IsNull(result);
    }

    [TestMethod]
    public void GetByEmailAndPassword_ShouldReturnNull_WhenEmailDoesNotExist()
    {
        _repository.Add(_testUser);

        var result = _repository.GetByEmailAndPassword("noexiste@email.com", "password123");

        Assert.IsNull(result);
    }

    [TestMethod]
    public void GetByCodigoIdentificacion_ShouldReturnUser_WhenCodigoExists()
    {
        _testUser.CodigoIdentificacion = "12345678";
        _repository.Add(_testUser);

        var result = _repository.GetByCodigoIdentificacion("12345678");

        Assert.IsNotNull(result);
        Assert.AreEqual(_testUser.Id, result.Id);
        Assert.AreEqual(_testUser.CodigoIdentificacion, result.CodigoIdentificacion);
        Assert.AreEqual(_testUser.Email, result.Email);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void GetByCodigoIdentificacion_ShouldThrowArgumentException_WhenCodigoNotFound()
    {
        _testUser.CodigoIdentificacion = "12345678";
        _repository.Add(_testUser);

        _repository.GetByCodigoIdentificacion("87654321");
    }

    [TestMethod]
    public void Add_ShouldAssignAdminRole_WhenFirstUserHasNoRoles()
    {
        var firstUser = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Primer",
            Apellido = "Usuario",
            Email = "primero@email.com",
            Contraseña = "password123",
            FechaNacimiento = DateTime.Parse("1990-01-01"),
            NivelMembresia = NivelMembresia.Estándar,
            Roles = null, // Sin roles
            FechaRegistro = DateTime.Now
        };

        var result = _repository.Add(firstUser);

        Assert.IsNotNull(result);
        Assert.IsNotNull(result.Roles);
        Assert.AreEqual(1, result.Roles.Count);
        Assert.AreEqual(Rol.AdministradorParque, result.Roles[0]);
        Assert.AreEqual(NivelMembresia.Premium, result.NivelMembresia);
    }

    [TestMethod]
    public void Add_ShouldAssignAdminRole_WhenFirstUserHasEmptyRoles()
    {
        var firstUser = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Primer",
            Apellido = "Usuario",
            Email = "primero@email.com",
            Contraseña = "password123",
            FechaNacimiento = DateTime.Parse("1990-01-01"),
            NivelMembresia = NivelMembresia.Estándar,
            Roles = [], // Lista vacía
            FechaRegistro = DateTime.Now
        };

        var result = _repository.Add(firstUser);

        Assert.IsNotNull(result);
        Assert.IsNotNull(result.Roles);
        Assert.AreEqual(1, result.Roles.Count);
        Assert.AreEqual(Rol.AdministradorParque, result.Roles[0]);
        Assert.AreEqual(NivelMembresia.Premium, result.NivelMembresia);
    }

    [TestMethod]
    public void Add_ShouldNotAssignAdminRole_WhenFirstUserHasNonVisitanteRole()
    {
        var firstUser = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Primer",
            Apellido = "Usuario",
            Email = "primero@email.com",
            Contraseña = "password123",
            FechaNacimiento = DateTime.Parse("1990-01-01"),
            NivelMembresia = NivelMembresia.Estándar,
            Roles = [Rol.OperadorAtraccion], // Ya tiene un rol específico
            FechaRegistro = DateTime.Now
        };

        var result = _repository.Add(firstUser);

        Assert.IsNotNull(result);
        Assert.IsNotNull(result.Roles);
        Assert.AreEqual(1, result.Roles.Count);
        Assert.AreEqual(Rol.OperadorAtraccion, result.Roles[0]); // Mantiene el rol original
        Assert.AreEqual(NivelMembresia.Estándar, result.NivelMembresia); // Mantiene membresía original
    }

    [TestMethod]
    public void Add_ShouldNotAssignAdminRole_WhenUsersAlreadyExist()
    {
        // Agregar un usuario primero
        _repository.Add(_testUser);

        // Intentar agregar segundo usuario sin roles
        var secondUser = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Segundo",
            Apellido = "Usuario",
            Email = "segundo@email.com",
            Contraseña = "password123",
            FechaNacimiento = DateTime.Parse("1990-01-01"),
            NivelMembresia = NivelMembresia.Estándar,
            Roles = [], // Lista vacía
            FechaRegistro = DateTime.Now
        };

        var result = _repository.Add(secondUser);

        Assert.IsNotNull(result);

        // Como ya existen usuarios, no debe asignar rol de admin automáticamente
        Assert.IsNotNull(result.Roles);
        Assert.AreEqual(0, result.Roles.Count); // Mantiene lista vacía (no se asigna admin)
        Assert.AreEqual(NivelMembresia.Estándar, result.NivelMembresia); // No cambia a Premium
    }

    [TestMethod]
    public void Delete_ShouldRemoveUser_WhenUserExists()
    {
        _repository.Add(_testUser);

        _repository.Delete(_testUser.Id);

        var allUsers = _repository.GetAll();
        Assert.AreEqual(0, allUsers.Count);
    }

    [TestMethod]
    public void Exists_ShouldReturnTrue_WhenUserExists()
    {
        _repository.Add(_testUser);

        var result = _repository.Exists(_testUser.Id);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void ExistsByCodigoIdentificacion_ShouldReturnTrue_WhenCodigoExists()
    {
        _testUser.CodigoIdentificacion = "TEST123";
        _repository.Add(_testUser);

        var result = _repository.ExistsByCodigoIdentificacion("TEST123");

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void ExistsByCodigoIdentificacion_ShouldReturnFalse_WhenCodigoNotExists()
    {
        _testUser.CodigoIdentificacion = "TEST123";
        _repository.Add(_testUser);

        var result = _repository.ExistsByCodigoIdentificacion("DIFFERENT");

        Assert.IsFalse(result);
    }
}
