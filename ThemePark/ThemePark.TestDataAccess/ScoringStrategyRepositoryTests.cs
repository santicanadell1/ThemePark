using Microsoft.EntityFrameworkCore;
using ThemePark.DataAccess;
using ThemePark.DataAccess.Repositories;
using ThemePark.Entities;
using ThemePark.Enums;
using ThemePark.IDataAccess;

namespace ThemePark.TestDataAccess;

[TestClass]
public class ScoringStrategyRepositoryTests
{
    private ThemeParkDbContext _context = null!;
    private IScoringStrategyRepository _repository = null!;
    private ScoringStrategy _testStrategy = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        var options = new DbContextOptionsBuilder<ThemeParkDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ThemeParkDbContext(options);
        _repository = new ScoringStrategyRepository(_context);

        _testStrategy = new ScoringStrategy(
            "Estrategia Test",
            TipoEstrategia.PuntuacionPorAtraccion,
            "Descripción test",
            "{\"attractionPoints\": {\"montaña rusa\": 100}}");
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _context.Dispose();
    }

    [TestMethod]
    public void Add_ShouldAddStrategyToDatabase()
    {
        var result = _repository.Add(_testStrategy);

        Assert.AreEqual(_testStrategy, result);
        Assert.AreEqual(1, _context.ScoringStrategies.Count());
        var savedStrategy = _context.ScoringStrategies.First();
        Assert.AreEqual(_testStrategy.Name, savedStrategy.Name);
        Assert.AreEqual(_testStrategy.Type, savedStrategy.Type);
    }

    [TestMethod]
    public void Add_ShouldAddStrategyWithConfiguracionTyped()
    {
        var configuracion = new ConfiguracionPorCombo(15, 2, 3);
        var strategy = new ScoringStrategy("Test Strategy", TipoEstrategia.PuntuacionCombo, "Test Description", configuracion);

        var result = _repository.Add(strategy);
        _context.SaveChanges();

        Assert.AreEqual(strategy, result);
        var savedStrategy = _context.ScoringStrategies.Include(s => s.ConfiguracionTyped).First();
        Assert.IsNotNull(savedStrategy.ConfiguracionTyped);
        Assert.IsInstanceOfType(savedStrategy.ConfiguracionTyped, typeof(ConfiguracionPorCombo));
        var savedConfig = (ConfiguracionPorCombo)savedStrategy.ConfiguracionTyped;
        Assert.AreEqual(15, savedConfig.VentanaTemporalMinutos);
        Assert.AreEqual(2, savedConfig.BonusMultiplicador);
        Assert.AreEqual(3, savedConfig.MinimoAtracciones);
    }

    [TestMethod]
    public void GetAll_ShouldReturnAllStrategiesFromDatabase()
    {
        _context.ScoringStrategies.Add(_testStrategy);
        var secondStrategy = new ScoringStrategy(
            "Segunda Estrategia",
            TipoEstrategia.PuntuacionCombo,
            "Segunda descripción",
            "{\"timeWindowMinutes\": 10}");
        _context.ScoringStrategies.Add(secondStrategy);
        _context.SaveChanges();

        var result = _repository.GetAll();

        Assert.AreEqual(2, result.Count);
        Assert.IsTrue(result.Any(s => s.Name == "Estrategia Test"));
        Assert.IsTrue(result.Any(s => s.Name == "Segunda Estrategia"));
    }

    [TestMethod]
    public void GetActiveStrategy_ShouldReturnActiveStrategyFromDatabase()
    {
        var inactiveStrategy = new ScoringStrategy(
            "Estrategia Inactiva",
            TipoEstrategia.PuntuacionPorAtraccion,
            "Descripción inactiva",
            "{\"attractionPoints\": {\"montaña rusa\": 50}}")
        {
            Active = false
        };
        var activeStrategy = new ScoringStrategy(
            "Estrategia Activa",
            TipoEstrategia.PuntuacionCombo,
            "Descripción activa",
            "{\"timeWindowMinutes\": 15}")
        {
            Active = true
        };

        _context.ScoringStrategies.Add(inactiveStrategy);
        _context.ScoringStrategies.Add(activeStrategy);
        _context.SaveChanges();

        var result = _repository.GetActiveStrategy();

        Assert.IsNotNull(result);
        Assert.AreEqual("Estrategia Activa", result.Name);
        Assert.IsTrue(result.Active);
    }

    [TestMethod]
    public void GetActiveStrategy_ShouldReturnNull_WhenNoActiveStrategyExists()
    {
        var inactiveStrategy = new ScoringStrategy(
            "Estrategia Inactiva",
            TipoEstrategia.PuntuacionPorAtraccion,
            "Descripción inactiva",
            "{\"attractionPoints\": {\"montaña rusa\": 50}}")
        {
            Active = false
        };

        _context.ScoringStrategies.Add(inactiveStrategy);
        _context.SaveChanges();

        var result = _repository.GetActiveStrategy();

        Assert.IsNull(result);
    }

    [TestMethod]
    public void Update_ShouldUpdateExistingStrategyInDatabase()
    {
        _context.ScoringStrategies.Add(_testStrategy);
        _context.SaveChanges();

        _testStrategy.Description = "Descripción actualizada";
        _testStrategy.Configuration = "{\"attractionPoints\": {\"montaña rusa\": 200}}";
        _testStrategy.Active = true;

        var result = _repository.Update(_testStrategy);

        Assert.AreEqual(_testStrategy, result);
        Assert.AreEqual("Descripción actualizada", result.Description);
        Assert.AreEqual("{\"attractionPoints\": {\"montaña rusa\": 200}}", result.Configuration);
        Assert.IsTrue(result.Active);

        var updatedInDb = _context.ScoringStrategies.First(s => s.Id == _testStrategy.Id);
        Assert.AreEqual("Descripción actualizada", updatedInDb.Description);
        Assert.IsTrue(updatedInDb.Active);
    }

    [TestMethod]
    public void GetById_ShouldReturnStrategyWithMatchingId()
    {
        _context.ScoringStrategies.Add(_testStrategy);
        _context.SaveChanges();

        var result = _repository.GetById(_testStrategy.Id);

        Assert.AreEqual(_testStrategy.Id, result.Id);
        Assert.AreEqual(_testStrategy.Name, result.Name);
        Assert.AreEqual(_testStrategy.Type, result.Type);
    }

    [TestMethod]
    public void Delete_ShouldRemoveStrategyFromDatabase()
    {
        _context.ScoringStrategies.Add(_testStrategy);
        _context.SaveChanges();

        Assert.AreEqual(1, _context.ScoringStrategies.Count());

        var result = _repository.Delete(_testStrategy.Id);

        Assert.IsTrue(result);
        Assert.AreEqual(0, _context.ScoringStrategies.Count());
    }

    [TestMethod]
    public void ExistsByName_ShouldReturnTrue_WhenStrategyWithNameExists()
    {
        _context.ScoringStrategies.Add(_testStrategy);
        _context.SaveChanges();

        var result = _repository.ExistsByName("Estrategia Test");

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void ExistsByName_ShouldReturnFalse_WhenStrategyWithNameDoesNotExist()
    {
        var result = _repository.ExistsByName("Estrategia Inexistente");

        Assert.IsFalse(result);
    }
}
