using ThemePark.Entities;
using ThemePark.Enums;
using ThemePark.Models.Configuracion;
using ThemePark.Models.Enums;
using ThemePark.Models.ScoringStrategy;

namespace ThemePark.TestModels.ScoringStrategies;

[TestClass]
public class CreateScoringStrategyDtoTests
{
    [TestMethod]
    public void CreateScoringStrategyDto_ShouldConvertToEntity()
    {
        var configuracionDto = new ConfiguracionPorEventoDto { Puntos = 200, Evento = "Noche de Terror" };
        var dto = new CreateScoringStrategyDto
        {
            Name = "Nueva Estrategia",
            Description = "Descripción de prueba",
            Algorithm = TipoAlgoritmoDto.PuntuacionPorEvento,
            ConfiguracionTyped = configuracionDto
        };

        var entity = dto.ToEntity();

        Assert.AreEqual(dto.Name, entity.Name);
        Assert.AreEqual(dto.Description, entity.Description);
        Assert.AreEqual(TipoEstrategia.PuntuacionPorEvento, entity.Type);
        Assert.IsInstanceOfType(entity.ConfiguracionTyped, typeof(ConfiguracionPorEvento));
        Assert.AreEqual(false, entity.Active);
        Assert.AreEqual(Guid.Empty, entity.Id);
        Assert.IsTrue(entity.CreatedDate > System.DateTime.MinValue);
    }

    [TestMethod]
    public void CreateScoringStrategyDto_ShouldMapPuntuacionPorAtraccion()
    {
        var configuracionDto = new ConfiguracionPorAtraccionDto { Valores = new Dictionary<string, int> { ["montaña rusa"] = 100 } };
        var dto = new CreateScoringStrategyDto
        {
            Name = "Estrategia Atracción",
            Description = "Por atracción",
            Algorithm = TipoAlgoritmoDto.PuntuacionPorAtraccion,
            ConfiguracionTyped = configuracionDto
        };

        var entity = dto.ToEntity();

        Assert.AreEqual(TipoEstrategia.PuntuacionPorAtraccion, entity.Type);
    }

    [TestMethod]
    public void CreateScoringStrategyDto_ShouldMapPuntuacionCombo()
    {
        var configuracionDto = new ConfiguracionPorComboDto { VentanaTemporalMinutos = 15, BonusMultiplicador = 50, MinimoAtracciones = 3 };
        var dto = new CreateScoringStrategyDto
        {
            Name = "Estrategia Combo",
            Description = "Por combo",
            Algorithm = TipoAlgoritmoDto.PuntuacionCombo,
            ConfiguracionTyped = configuracionDto
        };

        var entity = dto.ToEntity();

        Assert.AreEqual(TipoEstrategia.PuntuacionCombo, entity.Type);
    }

    [TestMethod]
    public void CreateScoringStrategyDto_ShouldUseDefaultForInvalidAlgorithm()
    {
        var configuracionDto = new ConfiguracionPorAtraccionDto { Valores = new Dictionary<string, int>() };
        var dto = new CreateScoringStrategyDto
        {
            Name = "Estrategia Inválida",
            Description = "Algoritmo inválido",
            Algorithm = (TipoAlgoritmoDto)999,
            ConfiguracionTyped = configuracionDto
        };

        var entity = dto.ToEntity();

        Assert.AreEqual(TipoEstrategia.PuntuacionPorAtraccion, entity.Type);
    }
}
