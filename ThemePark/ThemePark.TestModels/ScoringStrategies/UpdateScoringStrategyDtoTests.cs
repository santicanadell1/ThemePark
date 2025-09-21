using ThemePark.Entities;
using ThemePark.Enums;
using ThemePark.Models.Enums;
using ThemePark.Models.ScoringStrategy;

namespace ThemePark.TestModels.ScoringStrategies;

[TestClass]
public class UpdateScoringStrategyDtoTests
{
    private ScoringStrategy _existingEntity = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _existingEntity = new ScoringStrategy("Original Strategy", TipoEstrategia.PuntuacionPorAtraccion, "Original Description", "{\"original\": true}");
        _existingEntity.Id = Guid.NewGuid();
        _existingEntity.Active = true;
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _existingEntity = null!;
    }

    [TestMethod]
    public void UpdateScoringStrategyDto_ShouldApplyChangesToEntity()
    {
        var updateDto = new UpdateScoringStrategyDto
        {
            Description = "Nueva descripción",
            Algorithm = TipoAlgoritmoDto.PuntuacionCombo,
            Configuration = "{\"new\": \"config\"}"
        };

        updateDto.ToEntity(_existingEntity);

        Assert.AreEqual("Original Strategy", _existingEntity.Name);
        Assert.AreEqual("Nueva descripción", _existingEntity.Description);
        Assert.AreEqual(TipoEstrategia.PuntuacionCombo, _existingEntity.Type);
        Assert.AreEqual("{\"new\": \"config\"}", _existingEntity.Configuration);
        Assert.AreEqual(true, _existingEntity.Active);
    }
}
