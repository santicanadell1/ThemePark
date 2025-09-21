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
    public void UpdateScoringStrategyDto_ShouldCreatePartialEntity()
    {
        var updateDto = new UpdateScoringStrategyDto
        {
            Description = "Nueva descripción",
            Algorithm = TipoAlgoritmoDto.PuntuacionCombo,
            Configuration = "{\"new\": \"config\"}"
        };

        var partialEntity = updateDto.ToEntity();

        Assert.AreEqual(string.Empty, partialEntity.Name);
        Assert.AreEqual("Nueva descripción", partialEntity.Description);
        Assert.AreEqual(TipoEstrategia.PuntuacionCombo, partialEntity.Type);
        Assert.AreEqual("{\"new\": \"config\"}", partialEntity.Configuration);
        Assert.AreEqual(false, partialEntity.Active);
    }
}
