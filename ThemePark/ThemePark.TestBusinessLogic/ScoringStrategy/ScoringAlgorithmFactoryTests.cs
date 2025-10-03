using Moq;
using ThemePark.BusinessLogic.ScoringStrategy;
using ThemePark.Enums;
using ThemePark.IBusinessLogic;
using ThemePark.IBusinessLogic.Exceptions;
using ThemePark.IDataAccess;

namespace ThemePark.TestBusinessLogic.ScoringStrategy;

[TestClass]
public class ScoringAlgorithmFactoryTests
{
    private Mock<IEventRepository> _mockEventRepository = null!;
    private Mock<IAttractionRepository> _mockAttractionRepository = null!;
    private IScoringAlgorithmFactory _factory = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockEventRepository = new Mock<IEventRepository>(MockBehavior.Strict);
        _mockAttractionRepository = new Mock<IAttractionRepository>(MockBehavior.Strict);
        _factory = new ScoringAlgorithmFactory(_mockEventRepository.Object, _mockAttractionRepository.Object);
    }

    [TestMethod]
    public void CreateAlgorithm_ShouldReturnPuntuacionPorAtraccionAlgorithm_WhenTypePuntuacionPorAtraccion()
    {
        var algorithm = _factory.CreateAlgorithm(TipoEstrategia.PuntuacionPorAtraccion);
        Assert.IsNotNull(algorithm);
        Assert.AreEqual("ThemePark.BusinessLogic.Algorithms.PuntuacionPorAtraccionAlgorithm", algorithm.GetType().FullName);
    }

    [TestMethod]
    public void CreateAlgorithm_ShouldReturnPuntuacionComboAlgorithm_WhenTypePuntuacionCombo()
    {
        var algorithm = _factory.CreateAlgorithm(TipoEstrategia.PuntuacionCombo);
        Assert.IsNotNull(algorithm);
        Assert.AreEqual("ThemePark.BusinessLogic.Algorithms.PuntuacionComboAlgorithm", algorithm.GetType().FullName);
    }

    [TestMethod]
    public void CreateAlgorithm_ShouldReturnPuntuacionPorEventoAlgorithm_WhenTypePuntuacionPorEvento()
    {
        var algorithm = _factory.CreateAlgorithm(TipoEstrategia.PuntuacionPorEvento);
        Assert.IsNotNull(algorithm);
        Assert.AreEqual("ThemePark.BusinessLogic.Algorithms.PuntuacionPorEventoAlgorithm", algorithm.GetType().FullName);
    }

    [TestMethod]
    [ExpectedException(typeof(ScoringStrategyException))]
    public void CreateAlgorithm_ShouldThrowScoringStrategyException_WhenTypeNotSupported()
    {
        _factory.CreateAlgorithm((TipoEstrategia)999);
    }
}
