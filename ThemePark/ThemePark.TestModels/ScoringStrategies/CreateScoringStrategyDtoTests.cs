using ThemePark.Enums;
using ThemePark.Models.Enums;
using ThemePark.Models.ScoringStrategy;

namespace ThemePark.TestModels.ScoringStrategies;

[TestClass]
public class CreateScoringStrategyDtoTests
{
    [TestMethod]
    public void CreateScoringStrategyDto_ShouldConvertToEntity()
    {
        var dto = new CreateScoringStrategyDto
        {
            Name = "Nueva Estrategia",
            Description = "Descripción de prueba",
            Algorithm = TipoAlgoritmoDto.PuntuacionPorEvento,
            Configuration = "{\"multiplier\": 2.0}"
        };

        var entity = dto.ToEntity();

        Assert.AreEqual(dto.Name, entity.Name);
        Assert.AreEqual(dto.Description, entity.Description);
        Assert.AreEqual(TipoEstrategia.PuntuacionPorEvento, entity.Type);
        Assert.AreEqual(dto.Configuration, entity.Configuration);
        Assert.AreEqual(false, entity.Active);
        Assert.AreEqual(Guid.Empty, entity.Id);
        Assert.IsTrue(entity.CreatedDate > System.DateTime.MinValue);
    }

    [TestMethod]
    public void CreateScoringStrategyDto_ShouldMapPuntuacionPorAtraccion()
    {
        var dto = new CreateScoringStrategyDto
        {
            Name = "Estrategia Atracción",
            Description = "Por atracción",
            Algorithm = TipoAlgoritmoDto.PuntuacionPorAtraccion,
            Configuration = "{\"base\": 10}"
        };

        var entity = dto.ToEntity();

        Assert.AreEqual(TipoEstrategia.PuntuacionPorAtraccion, entity.Type);
    }

    [TestMethod]
    public void CreateScoringStrategyDto_ShouldMapPuntuacionCombo()
    {
        var dto = new CreateScoringStrategyDto
        {
            Name = "Estrategia Combo",
            Description = "Por combo",
            Algorithm = TipoAlgoritmoDto.PuntuacionCombo,
            Configuration = "{\"combo\": 5}"
        };

        var entity = dto.ToEntity();

        Assert.AreEqual(TipoEstrategia.PuntuacionCombo, entity.Type);
    }

    [TestMethod]
    public void CreateScoringStrategyDto_ShouldUseDefaultForInvalidAlgorithm()
    {
        var dto = new CreateScoringStrategyDto
        {
            Name = "Estrategia Inválida",
            Description = "Algoritmo inválido",
            Algorithm = (TipoAlgoritmoDto)999,
            Configuration = "{}"
        };

        var entity = dto.ToEntity();

        Assert.AreEqual(TipoEstrategia.PuntuacionPorAtraccion, entity.Type);
    }

    [TestMethod]
    public void CreateScoringStrategyDto_ShouldInitializeWithDefaultValues()
    {
        var dto = new CreateScoringStrategyDto();

        Assert.AreEqual(string.Empty, dto.Name);
        Assert.AreEqual(string.Empty, dto.Description);
        Assert.AreEqual(TipoAlgoritmoDto.PuntuacionPorAtraccion, dto.Algorithm);
        Assert.AreEqual(string.Empty, dto.Configuration);
    }
}
