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
            Rol = Rol.Visitante,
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
}
