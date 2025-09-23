using ThemePark.BusinessLogic.Algorithms;
using ThemePark.BusinessLogic.ScoringStrategy;
using ThemePark.Entities;

namespace ThemePark.TestBusinessLogic.Algorithms;

[TestClass]
public class PuntuacionComboAlgorithmTests
{
    private IScoringAlgorithm _algorithm = null!;
    private Visit _testVisit = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _algorithm = new PuntuacionComboAlgorithm();
        _testVisit = new Visit(Guid.NewGuid(), "Simulador", DateTime.Now);
    }

    [TestMethod]
    public void CalculatePoints_ShouldReturnBonusPoints_WhenCompletingCombo()
    {
        // Arrange
        var configuration = "{\"timeWindowMinutes\": 10, \"bonusPoints\": 50, \"minimumAttractions\": 2}";
        var userId = Guid.NewGuid();
        var baseTime = DateTime.Now;

        var userVisits = new List<Visit>
        {
            new Visit(userId, "Montaña Rusa", baseTime.AddMinutes(-5))
        };

        // Act - Esta es la segunda atracción que completa el combo
        var points = _algorithm.CalculatePoints(_testVisit, configuration, userVisits);

        // Assert
        Assert.AreEqual(50, points);
    }
}