using ThemePark.BusinessLogic.Algorithms;
using ThemePark.Entities;
using ThemePark.IBusinessLogic;

namespace ThemePark.TestBusinessLogic.Algorithms;

[TestClass]
public class PuntuacionComboAlgorithmTests
{
    private IScoringAlgorithm _algorithm = null!;
    private Visit _testVisit = null!;
    private Attraction _testAttraction = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _algorithm = new PuntuacionComboAlgorithm();
        _testAttraction = new Attraction("Montaña Rusa", "montaña rusa", 12, 50, "Emocionante", DateTime.Now, 100);
        _testVisit = new Visit(Guid.NewGuid(), _testAttraction, DateTime.Now);
    }

    [TestMethod]
    public void CalculatePoints_ShouldReturnBonusPoints_WhenCompletingCombo()
    {
        var configuration = "{\"timeWindowMinutes\": 10, \"bonusPoints\": 50, \"minimumAttractions\": 2}";
        var userId = Guid.NewGuid();
        var baseTime = DateTime.Now;

        var userVisits = new List<Visit>
        {
            new Visit(userId, "Simulador", baseTime.AddMinutes(-5))
        };
        var points = _algorithm.CalculatePoints(_testVisit, configuration, userVisits);
        Assert.AreEqual(150, points);
    }

    [TestMethod]
    public void CalculatePoints_ShouldReturnBasePoints_WhenNotCompletingCombo()
    {
        var configuration = "{\"timeWindowMinutes\": 10, \"bonusPoints\": 50, \"minimumAttractions\": 3}";
        var userId = Guid.NewGuid();
        var baseTime = DateTime.Now;

        var userVisits = new List<Visit>
        {
            new Visit(userId, "Montaña Rusa", baseTime.AddMinutes(-5))
        };
        var points = _algorithm.CalculatePoints(_testVisit, configuration, userVisits);
        Assert.AreEqual(100, points);
    }

    [TestMethod]
    public void CalculatePoints_ShouldReturnBonusPoints_WhenUsingConfiguracionPorCombo()
    {
        var configuracion = new ConfiguracionPorCombo(10, 50, 2);
        var userId = Guid.NewGuid();
        var baseTime = DateTime.Now;

        var userVisits = new List<Visit>
        {
            new Visit(userId, "Simulador", baseTime.AddMinutes(-5))
        };
        var points = _algorithm.CalculatePoints(_testVisit, configuracion, userVisits);
        Assert.AreEqual(150, points);
    }
}
