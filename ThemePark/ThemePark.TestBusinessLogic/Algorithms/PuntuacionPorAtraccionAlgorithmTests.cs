using ThemePark.BusinessLogic.Algorithms;
using ThemePark.BusinessLogic.ScoringStrategy;
using ThemePark.Entities;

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
        _testVisit = new Visit(Guid.NewGuid(), "Montaña Rusa", DateTime.Now);
    }

    [TestMethod]
    public void CalculatePoints_ShouldReturnPointsBasedOnAttractionType()
    {
        // Arrange
        var configuration = "{\"attractionPoints\": {\"montaña rusa\": 100, \"simulador\": 50}}";
        var userVisits = new List<Visit>();

        // Act
        var points = _algorithm.CalculatePoints(_testVisit, configuration, userVisits);

        // Assert
        Assert.AreEqual(100, points);
    }
}
