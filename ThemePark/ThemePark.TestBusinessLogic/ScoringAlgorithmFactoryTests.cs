using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;
using ThemePark.Entities;
using ThemePark.BusinessLogic.ScoringStrategy;
using ThemePark.BusinessLogic.Algorithms;
using Moq;

namespace ThemePark.TestBusinessLogic;

[TestClass]
public class ScoringAlgorithmFactoryTests
{
    private IScoringAlgorithmFactory _factory = null!;
    private Mock<IEventRepository> _mockEventRepository = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockEventRepository = new Mock<IEventRepository>(MockBehavior.Strict);
        _factory = new ScoringAlgorithmFactory(_mockEventRepository.Object);
    }

    [TestMethod]
    public void CreateAlgorithm_ShouldReturnPuntuacionPorAtraccionAlgorithm_WhenTypeIsPuntuacionPorAtraccion()
    {
        var result = _factory.CreateAlgorithm(TipoEstrategia.PuntuacionPorAtraccion);

        Assert.IsInstanceOfType(result, typeof(PuntuacionPorAtraccionAlgorithm));
    }
}
