using ThemePark.Entities;
using ThemePark.Enums;
using ThemePark.Models.Configuracion;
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
        var configuracion = new ConfiguracionPorAtraccion(new Dictionary<string, int> { ["original"] = 100 });
        _existingEntity = new ScoringStrategy("Original Strategy", TipoEstrategia.PuntuacionPorAtraccion, "Original Description", configuracion);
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
        var configuracionDto = new ConfiguracionPorComboDto { VentanaTemporalMinutos = 10, BonusMultiplicador = 50, MinimoAtracciones = 2 };
        var updateDto = new UpdateScoringStrategyDto
        {
            Description = "Nueva descripción",
            Algorithm = TipoAlgoritmoDto.PuntuacionCombo,
            ConfiguracionTyped = configuracionDto
        };

        var partialEntity = updateDto.ToEntity();

        Assert.AreEqual(string.Empty, partialEntity.Name);
        Assert.AreEqual("Nueva descripción", partialEntity.Description);
        Assert.AreEqual(TipoEstrategia.PuntuacionCombo, partialEntity.Type);
        Assert.IsInstanceOfType(partialEntity.ConfiguracionTyped, typeof(ConfiguracionPorCombo));
        Assert.AreEqual(false, partialEntity.Active);
    }

    [TestMethod]
    public void UpdateScoringStrategyDto_ShouldHandleNullConfiguracionTyped()
    {
        var updateDto = new UpdateScoringStrategyDto
        {
            Description = "Test description",
            Algorithm = TipoAlgoritmoDto.PuntuacionPorEvento,
            ConfiguracionTyped = null
        };

        var partialEntity = updateDto.ToEntity();

        Assert.AreEqual("Test description", partialEntity.Description);
        Assert.AreEqual(TipoEstrategia.PuntuacionPorEvento, partialEntity.Type);
        Assert.IsNull(partialEntity.ConfiguracionTyped);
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
    public void UpdateScoringStrategyDto_ShouldInitializeWithNullValues()
    {
        var dto = new UpdateScoringStrategyDto();

        Assert.IsNull(dto.Description);
        Assert.IsNull(dto.Algorithm);
        Assert.IsNull(dto.ConfiguracionTyped);
    }
}
