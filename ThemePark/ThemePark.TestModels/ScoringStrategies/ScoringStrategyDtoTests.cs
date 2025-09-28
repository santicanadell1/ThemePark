using ThemePark.Entities;
using ThemePark.Enums;
using ThemePark.Models.Configuracion;
using ThemePark.Models.Enums;
using ThemePark.Models.ScoringStrategy;

namespace ThemePark.TestModels.ScoringStrategies;

[TestClass]
public class ScoringStrategyDtoTests
{
    private ScoringStrategy _entity = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        var configuracion = new ConfiguracionPorCombo(15, 50, 3);
        _entity = new ScoringStrategy("Test Strategy", TipoEstrategia.PuntuacionCombo, "Test Description", configuracion);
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
        Assert.AreEqual(TipoAlgoritmoDto.PuntuacionCombo, dto.Algorithm);
        Assert.IsInstanceOfType(dto.ConfiguracionTyped, typeof(ConfiguracionPorComboDto));
    }

    [TestMethod]
    public void ScoringStrategyDto_ShouldConvertToEntity()
    {
        var configuracionDto = new ConfiguracionPorComboDto { VentanaTemporalMinutos = 10, BonusMultiplicador = 75, MinimoAtracciones = 2 };
        var dto = new ScoringStrategyDto
        {
            Id = Guid.NewGuid(),
            Name = "Test Strategy",
            Description = "Test Description",
            Active = true,
            Algorithm = TipoAlgoritmoDto.PuntuacionCombo,
            ConfiguracionTyped = configuracionDto
        };

        var entity = dto.ToEntity();

        Assert.AreEqual(dto.Id, entity.Id);
        Assert.AreEqual(dto.Name, entity.Name);
        Assert.AreEqual(dto.Description, entity.Description);
        Assert.AreEqual(dto.Active, entity.Active);
        Assert.AreEqual(TipoEstrategia.PuntuacionCombo, entity.Type);
        Assert.IsInstanceOfType(entity.ConfiguracionTyped, typeof(ConfiguracionPorCombo));
    }

    [TestMethod]
    public void ScoringStrategyDto_ShouldConvertListFromEntities()
    {
        var config1 = new ConfiguracionPorAtraccion(new Dictionary<string, int> { ["test"] = 100 });
        var entity1 = new ScoringStrategy("Strategy 1", TipoEstrategia.PuntuacionPorAtraccion, "Description 1", config1);
        entity1.Id = Guid.NewGuid();
        entity1.Active = true;

        var config2 = new ConfiguracionPorCombo(10, 50, 2);
        var entity2 = new ScoringStrategy("Strategy 2", TipoEstrategia.PuntuacionCombo, "Description 2", config2);
        entity2.Id = Guid.NewGuid();
        entity2.Active = false;

        var entities = new List<ScoringStrategy> { entity1, entity2 };

        var dtos = ScoringStrategyDto.FromEntities(entities);

        Assert.AreEqual(2, dtos.Count);
        Assert.AreEqual(entity1.Id, dtos[0].Id);
        Assert.AreEqual(entity1.Name, dtos[0].Name);
        Assert.AreEqual(TipoAlgoritmoDto.PuntuacionPorAtraccion, dtos[0].Algorithm);
        Assert.AreEqual(entity2.Id, dtos[1].Id);
        Assert.AreEqual(entity2.Name, dtos[1].Name);
        Assert.AreEqual(TipoAlgoritmoDto.PuntuacionCombo, dtos[1].Algorithm);
    }

    [TestMethod]
    public void ScoringStrategyDto_ShouldMapAllAlgorithmTypesToDto()
    {
        var config1 = new ConfiguracionPorAtraccion(new Dictionary<string, int>());
        var entity1 = new ScoringStrategy("Strategy 1", TipoEstrategia.PuntuacionPorAtraccion, "Desc 1", config1);
        var config2 = new ConfiguracionPorCombo(10, 50, 2);
        var entity2 = new ScoringStrategy("Strategy 2", TipoEstrategia.PuntuacionCombo, "Desc 2", config2);
        var config3 = new ConfiguracionPorEvento(100, "Test Event");
        var entity3 = new ScoringStrategy("Strategy 3", TipoEstrategia.PuntuacionPorEvento, "Desc 3", config3);

        var dto1 = ScoringStrategyDto.FromEntity(entity1);
        var dto2 = ScoringStrategyDto.FromEntity(entity2);
        var dto3 = ScoringStrategyDto.FromEntity(entity3);

        Assert.AreEqual(TipoAlgoritmoDto.PuntuacionPorAtraccion, dto1.Algorithm);
        Assert.AreEqual(TipoAlgoritmoDto.PuntuacionCombo, dto2.Algorithm);
        Assert.AreEqual(TipoAlgoritmoDto.PuntuacionPorEvento, dto3.Algorithm);
    }

    [TestMethod]
    public void ScoringStrategyDto_ShouldMapAllAlgorithmTypesToEntity()
    {
        var config1 = new ConfiguracionPorAtraccionDto { Valores = new Dictionary<string, int> { ["test"] = 10 } };
        var dto1 = new ScoringStrategyDto { Algorithm = TipoAlgoritmoDto.PuntuacionPorAtraccion, Name = "Test1", Description = "Desc1", ConfiguracionTyped = config1 };

        var config2 = new ConfiguracionPorComboDto { VentanaTemporalMinutos = 10, BonusMultiplicador = 50, MinimoAtracciones = 2 };
        var dto2 = new ScoringStrategyDto { Algorithm = TipoAlgoritmoDto.PuntuacionCombo, Name = "Test2", Description = "Desc2", ConfiguracionTyped = config2 };

        var config3 = new ConfiguracionPorEventoDto { Puntos = 100, Evento = "Test Event" };
        var dto3 = new ScoringStrategyDto { Algorithm = TipoAlgoritmoDto.PuntuacionPorEvento, Name = "Test3", Description = "Desc3", ConfiguracionTyped = config3 };

        var entity1 = dto1.ToEntity();
        var entity2 = dto2.ToEntity();
        var entity3 = dto3.ToEntity();

        Assert.AreEqual(TipoEstrategia.PuntuacionPorAtraccion, entity1.Type);
        Assert.AreEqual(TipoEstrategia.PuntuacionCombo, entity2.Type);
        Assert.AreEqual(TipoEstrategia.PuntuacionPorEvento, entity3.Type);
    }

    [TestMethod]
    public void ScoringStrategyDto_ShouldUseDefaultForInvalidEntityType()
    {
        var config = new ConfiguracionPorAtraccion(new Dictionary<string, int>());
        var entity = new ScoringStrategy("Test", (TipoEstrategia)999, "Description", config);

        var dto = ScoringStrategyDto.FromEntity(entity);

        Assert.AreEqual(TipoAlgoritmoDto.PuntuacionPorAtraccion, dto.Algorithm);
    }

    [TestMethod]
    public void ScoringStrategyDto_ShouldUseDefaultForInvalidDtoType()
    {
        var configDto = new ConfiguracionPorAtraccionDto { Valores = new Dictionary<string, int>() };
        var dto = new ScoringStrategyDto
        {
            Name = "Test",
            Description = "Description",
            Algorithm = (TipoAlgoritmoDto)999,
            ConfiguracionTyped = configDto
        };

        var entity = dto.ToEntity();

        Assert.AreEqual(TipoEstrategia.PuntuacionPorAtraccion, entity.Type);
    }

    [TestMethod]
    public void ScoringStrategyDto_ShouldInitializeWithDefaultValues()
    {
        var dto = new ScoringStrategyDto();

        Assert.AreEqual(Guid.Empty, dto.Id);
        Assert.AreEqual(string.Empty, dto.Name);
        Assert.AreEqual(string.Empty, dto.Description);
        Assert.IsFalse(dto.Active);
        Assert.AreEqual(TipoAlgoritmoDto.PuntuacionPorAtraccion, dto.Algorithm);
        Assert.IsNotNull(dto.ConfiguracionTyped);
    }

    [TestMethod]
    public void ScoringStrategyDto_ShouldMapFromEntityWithConfiguracionTyped()
    {
        var configuracion = new ConfiguracionPorCombo(15, 2, 3);
        var entity = new ScoringStrategy("Test Strategy", TipoEstrategia.PuntuacionCombo, "Test Description", configuracion);
        entity.Id = Guid.NewGuid();
        entity.Active = true;

        var dto = ScoringStrategyDto.FromEntity(entity);

        Assert.AreEqual(entity.Id, dto.Id);
        Assert.AreEqual(entity.Name, dto.Name);
        Assert.AreEqual(entity.Description, dto.Description);
        Assert.AreEqual(entity.Active, dto.Active);
        Assert.AreEqual(TipoAlgoritmoDto.PuntuacionCombo, dto.Algorithm);
        Assert.IsInstanceOfType(dto.ConfiguracionTyped, typeof(ConfiguracionPorComboDto));
        var configDto = (ConfiguracionPorComboDto)dto.ConfiguracionTyped;
        Assert.AreEqual(15, configDto.VentanaTemporalMinutos);
        Assert.AreEqual(2, configDto.BonusMultiplicador);
        Assert.AreEqual(3, configDto.MinimoAtracciones);
    }
}
