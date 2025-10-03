using Microsoft.EntityFrameworkCore;
using ThemePark.DataAccess;
using ThemePark.DataAccess.Repositories;
using ThemePark.Entities;
using ThemePark.Entities.Roles;
using ThemePark.Enums;

namespace ThemePark.TestDataAccess;

[TestClass]
public class UserRankingRepositoryTests
{
    private ThemeParkDbContext _context = null!;
    private UserRankingRepository _repository = null!;
    private User _testUser = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        var options = new DbContextOptionsBuilder<ThemeParkDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ThemeParkDbContext(options);
        _repository = new UserRankingRepository(_context);

        _testUser = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan",
            Apellido = "Pérez",
            Email = "juan@email.com",
            Contraseña = "password123",
            FechaNacimiento = DateTime.Parse("1990-01-15"),
            Roles = [new RolVisitante { NivelMembresia = NivelMembresia.Estándar }],
            FechaRegistro = DateTime.Now
        };
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _context.Dispose();
    }

    [TestMethod]
    public void Save_ShouldReturnUserRanking_WhenValidUserRankingProvided()
    {
        var today = DateTime.Today;
        var userRanking = new UserRanking(1, _testUser, 100, today);

        var result = _repository.Save(userRanking);

        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.Posicion);
        Assert.AreEqual(_testUser.Id, result.Usuario.Id);
    }

    [TestMethod]
    public void Save_ShouldReturnUserRankingWithCorrectPoints_WhenValidUserRankingProvided()
    {
        var today = DateTime.Today;
        var userRanking = new UserRanking(1, _testUser, 100, today);

        var result = _repository.Save(userRanking);

        Assert.AreEqual(100, result.Puntos);
        Assert.AreEqual(today, result.Fecha);
    }

    [TestMethod]
    public void GetByDate_ShouldReturnRankings_WhenRankingsExistForDate()
    {
        var today = DateTime.Today;
        var ranking1 = new UserRanking(1, _testUser, 100, today);
        var ranking2 = new UserRanking(2, _testUser, 50, today);

        _repository.Save(ranking1);
        _repository.Save(ranking2);

        var result = _repository.GetByDate(today);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(1, result[0].Posicion);
        Assert.AreEqual(2, result[1].Posicion);
    }

    [TestMethod]
    public void DeleteByDate_ShouldRemoveRankings_WhenRankingsExistForDate()
    {
        var today = DateTime.Today;
        var tomorrow = DateTime.Today.AddDays(1);
        var rankingToday = new UserRanking(1, _testUser, 100, today);
        var rankingTomorrow = new UserRanking(1, _testUser, 200, tomorrow);

        _repository.Save(rankingToday);
        _repository.Save(rankingTomorrow);

        _repository.DeleteByDate(today);

        var todayResults = _repository.GetByDate(today);
        var tomorrowResults = _repository.GetByDate(tomorrow);

        Assert.AreEqual(0, todayResults.Count);
        Assert.AreEqual(1, tomorrowResults.Count);
    }
}
