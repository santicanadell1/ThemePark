using ThemePark.Entities;
namespace ThemePark.TestDomain;

[TestClass]
public class ScoringStrategyTests
{
    private ScoringStrategy _scoringStrategy = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _scoringStrategy = new ScoringStrategy();
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _scoringStrategy = null!;
    }

    [TestMethod]
    public void ScoringStrategy_ShouldInitializeWithEmptyName()
    {
        Assert.AreEqual(string.Empty, _scoringStrategy.Name);
    }
}
