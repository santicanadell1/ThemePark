using Moq;
using ThemePark.BusinessLogic.ScoringStrategy;
using ThemePark.Entities;
using ThemePark.Enums;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.TestBusinessLogic;

[TestClass]
public class ScoringStrategyServiceTests
{
    private Mock<IScoringStrategyRepository> _mockRepository = null!;
    private IScoringStrategyService _service = null!;
    private ScoringStrategy _testStrategy = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockRepository = new Mock<IScoringStrategyRepository>(MockBehavior.Strict);
        _service = new ScoringStrategyService(_mockRepository.Object);

        _testStrategy = new ScoringStrategy(
            "Estrategia Test",
            TipoEstrategia.PuntuacionPorAtraccion,
            "Descripción test",
            "{\"attractionPoints\": {\"montaña rusa\": 100}}");
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _mockRepository.VerifyAll();
    }

    [TestMethod]
    public void GetAllStrategies_ShouldReturnAllStrategiesFromRepository()
    {
        var expectedStrategies = new List<ScoringStrategy> { _testStrategy };
        _mockRepository.Setup(r => r.GetAll()).Returns(expectedStrategies);

        var result = _service.GetAllStrategies();

        Assert.AreEqual(expectedStrategies, result);
        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(_testStrategy.Name, result[0].Name);
    }

    [TestMethod]
    public void GetByName_ShouldReturnSpecificStrategyFromRepository()
    {
        var strategyName = "Estrategia Test";
        var allStrategies = new List<ScoringStrategy> { _testStrategy };
        _mockRepository.Setup(r => r.GetAll()).Returns(allStrategies);

        var result = _service.GetByName(strategyName);

        Assert.AreEqual(_testStrategy, result);
        Assert.AreEqual(strategyName, result.Name);
    }

    [TestMethod]
    public void Create_ShouldAddNewStrategyToRepository()
    {
        var newStrategy = new ScoringStrategy(
            "Nueva Estrategia",
            TipoEstrategia.PuntuacionCombo,
            "Descripción nueva",
            "{\"timeWindowMinutes\": 10}");
        _mockRepository.Setup(r => r.Add(newStrategy)).Returns(newStrategy);

        var result = _service.Create(newStrategy);

        Assert.AreEqual(newStrategy, result);
        Assert.AreEqual("Nueva Estrategia", result.Name);
    }

    [TestMethod]
    public void Create_ShouldThrowFormatException_WhenConfigurationIsInvalidJson()
    {
        var invalidStrategy = new ScoringStrategy(
            "Estrategia Inválida",
            TipoEstrategia.PuntuacionPorAtraccion,
            "Descripción test",
            "invalid json format");

        Assert.ThrowsException<FormatException>(() => _service.Create(invalidStrategy));
    }

    [TestMethod]
    public void ToggleActive_ShouldChangeActiveStatusAndUpdateRepository()
    {
        var strategyName = "Estrategia Test";
        var originalActive = _testStrategy.Active;
        var allStrategies = new List<ScoringStrategy> { _testStrategy };

        _mockRepository.Setup(r => r.GetAll()).Returns(allStrategies);
        _mockRepository.Setup(r => r.Update(It.IsAny<ScoringStrategy>())).Returns((ScoringStrategy s) => s);

        var result = _service.ToggleActive(strategyName);

        Assert.AreEqual(_testStrategy, result);
        Assert.AreNotEqual(originalActive, result.Active);
        Assert.AreEqual(!originalActive, result.Active);
    }

    [TestMethod]
    public void ToggleActive_ShouldThrowInvalidOperationException_WhenActivatingAndAnotherStrategyIsActive()
    {
        var activeStrategy = new ScoringStrategy("Estrategia Activa", TipoEstrategia.PuntuacionPorAtraccion, "Descripción", "{\"config\": true}")
        {
            Active = true
        };
        var inactiveStrategy = new ScoringStrategy("Estrategia Inactiva", TipoEstrategia.PuntuacionCombo, "Descripción", "{\"config\": false}")
        {
            Active = false
        };
        var allStrategies = new List<ScoringStrategy> { activeStrategy, inactiveStrategy };

        _mockRepository.Setup(r => r.GetAll()).Returns(allStrategies);

        Assert.ThrowsException<InvalidOperationException>(() => _service.ToggleActive("Estrategia Inactiva"));
    }

    [TestMethod]
    public void Update_ShouldMergePartialUpdateAndUpdateRepository()
    {
        var strategyName = "Estrategia Test";
        var allStrategies = new List<ScoringStrategy> { _testStrategy };
        var partialUpdate = new ScoringStrategy
        {
            Description = "Nueva descripción actualizada",
            Configuration = "{\"newConfig\": true}"
        };
        var expectedUpdated = new ScoringStrategy(_testStrategy.Name, _testStrategy.Type, partialUpdate.Description, partialUpdate.Configuration);

        _mockRepository.Setup(r => r.GetAll()).Returns(allStrategies);
        _mockRepository.Setup(r => r.Update(It.IsAny<ScoringStrategy>())).Returns(expectedUpdated);

        var result = _service.Update(strategyName, partialUpdate);

        Assert.AreEqual(expectedUpdated, result);
        Assert.AreEqual("Nueva descripción actualizada", result.Description);
        Assert.AreEqual("{\"newConfig\": true}", result.Configuration);
    }

    [TestMethod]
    public void Update_ShouldThrowFormatException_WhenConfigurationIsInvalidJson()
    {
        var strategyName = "Estrategia Test";
        var allStrategies = new List<ScoringStrategy> { _testStrategy };
        var invalidPartialUpdate = new ScoringStrategy
        {
            Configuration = "invalid json format"
        };

        _mockRepository.Setup(r => r.GetAll()).Returns(allStrategies);

        Assert.ThrowsException<FormatException>(() => _service.Update(strategyName, invalidPartialUpdate));
    }

    [TestMethod]
    public void GetActiveStrategy_ShouldReturnActiveStrategyFromRepository()
    {
        // Arrange
        var activeStrategy = new ScoringStrategy("Estrategia Activa", TipoEstrategia.PuntuacionPorAtraccion, "Descripción", "{\"config\": true}")
        {
            Active = true
        };

        _mockRepository.Setup(r => r.GetActiveStrategy()).Returns(activeStrategy);

        // Act
        var result = _service.GetActiveStrategy();

        // Assert
        Assert.AreEqual(activeStrategy, result);
        Assert.IsTrue(result!.Active);
    }

    [TestMethod]
    public void Delete_ShouldRemoveStrategyFromRepository()
    {
        var strategyName = "Estrategia Test";
        var allStrategies = new List<ScoringStrategy> { _testStrategy };
        _mockRepository.Setup(r => r.GetAll()).Returns(allStrategies);
        _mockRepository.Setup(r => r.Delete(_testStrategy.Id)).Returns(true);

        _service.Delete(strategyName);

        _mockRepository.Verify(r => r.Delete(_testStrategy.Id), Times.Once);
    }
}
