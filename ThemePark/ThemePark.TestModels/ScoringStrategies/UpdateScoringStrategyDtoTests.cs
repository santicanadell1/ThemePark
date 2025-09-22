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

    [TestMethod]
    public void UpdateScoringStrategyDto_ShouldHandleNullDescription()
    {
        var updateDto = new UpdateScoringStrategyDto
        {
            Description = null,
            Algorithm = TipoAlgoritmoDto.PuntuacionCombo,
            Configuration = "{\"test\": true}"
        };

        var partialEntity = updateDto.ToEntity();

        Assert.AreEqual(string.Empty, partialEntity.Description);
        Assert.AreEqual(TipoEstrategia.PuntuacionCombo, partialEntity.Type);
        Assert.AreEqual("{\"test\": true}", partialEntity.Configuration);
    }

    [TestMethod]
    public void UpdateScoringStrategyDto_ShouldHandleNullAlgorithm()
    {
        var updateDto = new UpdateScoringStrategyDto
        {
            Description = "Test description",
            Algorithm = null,
            Configuration = "{\"test\": true}"
        };

        var partialEntity = updateDto.ToEntity();

        Assert.AreEqual("Test description", partialEntity.Description);
        Assert.AreEqual(TipoEstrategia.PuntuacionPorAtraccion, partialEntity.Type);
        Assert.AreEqual("{\"test\": true}", partialEntity.Configuration);
    }

    [TestMethod]
    public void UpdateScoringStrategyDto_ShouldHandleNullConfiguration()
    {
        var updateDto = new UpdateScoringStrategyDto
        {
            Description = "Test description",
            Algorithm = TipoAlgoritmoDto.PuntuacionPorEvento,
            Configuration = null
        };

        var partialEntity = updateDto.ToEntity();

        Assert.AreEqual("Test description", partialEntity.Description);
        Assert.AreEqual(TipoEstrategia.PuntuacionPorEvento, partialEntity.Type);
        Assert.AreEqual(string.Empty, partialEntity.Configuration);
    }

    [TestMethod]
    public void UpdateScoringStrategyDto_ShouldMapAllAlgorithmTypes()
    {
        var dto1 = new UpdateScoringStrategyDto { Algorithm = TipoAlgoritmoDto.PuntuacionPorAtraccion };
        var dto2 = new UpdateScoringStrategyDto { Algorithm = TipoAlgoritmoDto.PuntuacionCombo };
        var dto3 = new UpdateScoringStrategyDto { Algorithm = TipoAlgoritmoDto.PuntuacionPorEvento };

        var entity1 = dto1.ToEntity();
        var entity2 = dto2.ToEntity();
        var entity3 = dto3.ToEntity();

        Assert.AreEqual(TipoEstrategia.PuntuacionPorAtraccion, entity1.Type);
        Assert.AreEqual(TipoEstrategia.PuntuacionCombo, entity2.Type);
        Assert.AreEqual(TipoEstrategia.PuntuacionPorEvento, entity3.Type);
    }

    [TestMethod]
    public void UpdateScoringStrategyDto_ShouldUseDefaultForInvalidAlgorithm()
    {
        var updateDto = new UpdateScoringStrategyDto
        {
            Algorithm = (TipoAlgoritmoDto)999
        };

        var partialEntity = updateDto.ToEntity();

        Assert.AreEqual(TipoEstrategia.PuntuacionPorAtraccion, partialEntity.Type);
    }

    [TestMethod]
    public void UpdateScoringStrategyDto_ShouldInitializeWithNullValues()
    {
        var dto = new UpdateScoringStrategyDto();

        Assert.IsNull(dto.Description);
        Assert.IsNull(dto.Algorithm);
        Assert.IsNull(dto.Configuration);
    }
}
