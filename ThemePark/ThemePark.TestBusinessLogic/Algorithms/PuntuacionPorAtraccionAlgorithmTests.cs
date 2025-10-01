using ThemePark.BusinessLogic.Algorithms;
using ThemePark.Entities;
using ThemePark.Enums;
using ThemePark.IBusinessLogic;
using ThemePark.IBusinessLogic.Exceptions;

namespace ThemePark.TestBusinessLogic.Algorithms;

[TestClass]
public class PuntuacionPorAtraccionAlgorithmTests
{
    private IScoringAlgorithm _algorithm = null!;
    private Visit _testVisit = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _algorithm = new PuntuacionPorAtraccionAlgorithm();
        var testAttraction = new Attraction("Montaña Rusa", TipoAtraccion.MontañaRusa, 12, 50, "Emocionante montaña rusa", DateTime.Now, 100);
        _testVisit = new Visit(Guid.NewGuid(), testAttraction, DateTime.Now);
    }

    [TestMethod]
    public void CalculatePoints_ShouldReturnPointsBasedOnAttractionType()
    {
        var configuracion = new ConfiguracionPorAtraccion(new Dictionary<string, int> { ["montaña rusa"] = 100, ["simulador"] = 50 });
        var userVisits = new List<Visit>();
        var points = _algorithm.CalculatePoints(_testVisit, configuracion, userVisits);
        Assert.AreEqual(100, points);
    }

    [TestMethod]
    public void CalculatePoints_ShouldReturnBasePoints_WhenAttractionTypeNotInConfiguration()
    {
        var configuracion = new ConfiguracionPorAtraccion(new Dictionary<string, int> { ["simulador"] = 50 });
        var userVisits = new List<Visit>();
        var points = _algorithm.CalculatePoints(_testVisit, configuracion, userVisits);
        Assert.AreEqual(100, points);
    }

    [TestMethod]
    public void CalculatePoints_ShouldReturnPointsBasedOnAttractionType_WhenUsingConfiguracionPorAtraccion()
    {
        var configuracion = new ConfiguracionPorAtraccion(new Dictionary<string, int> { ["montaña rusa"] = 150, ["simulador"] = 75 });
        var userVisits = new List<Visit>();
        var points = _algorithm.CalculatePoints(_testVisit, configuracion, userVisits);
        Assert.AreEqual(150, points);
    }

    [TestMethod]
    [ExpectedException(typeof(ScoringStrategyException))]
    public void CalculatePoints_ShouldThrowScoringStrategyException_WhenConfigurationIsNotConfiguracionPorAtraccion()
    {
        var configuracion = new ConfiguracionPorCombo(10, 50, 2);
        var userVisits = new List<Visit>();
        _algorithm.CalculatePoints(_testVisit, configuracion, userVisits);
    }
}
