using ThemePark.Entities;
using ThemePark.Enums;
using ThemePark.Models.ScoringStrategy;

namespace ThemePark.TestModels.ScoringStrategies;

[TestClass]
public class ScoringStrategyDtoTests
{
    private ScoringStrategy _entity = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _entity = new ScoringStrategy("Test Strategy", TipoEstrategia.PuntuacionCombo, "Test Description", "{\"test\": \"config\"}");
        _entity.Id = Guid.NewGuid();
        _entity.Active = true;
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _entity = null!;
    }

    [TestMethod]
    public void ScoringStrategyDto_ShouldConvertFromEntity()
    {
        var dto = ScoringStrategyDto.FromEntity(_entity);

        Assert.AreEqual(_entity.Id, dto.Id);
        Assert.AreEqual(_entity.Name, dto.Name);
        Assert.AreEqual(_entity.Description, dto.Description);
        Assert.AreEqual(_entity.Active, dto.Active);
        Assert.AreEqual(_entity.Type.ToString(), dto.Algorithm);
        Assert.AreEqual(_entity.Configuration, dto.Configuration);
    }
}