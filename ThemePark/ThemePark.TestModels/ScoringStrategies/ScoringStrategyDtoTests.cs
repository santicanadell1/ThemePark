using ThemePark.Entities;
using ThemePark.Enums;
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
        Assert.AreEqual(TipoAlgoritmoDto.PuntuacionCombo, dto.Algorithm);
        Assert.AreEqual(_entity.Configuration, dto.Configuration);
    }

    [TestMethod]
    public void ScoringStrategyDto_ShouldConvertToEntity()
    {
        var dto = new ScoringStrategyDto
        {
            Id = Guid.NewGuid(),
            Name = "Test Strategy",
            Description = "Test Description",
            Active = true,
            Algorithm = TipoAlgoritmoDto.PuntuacionCombo,
            Configuration = "{\"test\": \"config\"}"
        };

        var entity = dto.ToEntity();

        Assert.AreEqual(dto.Id, entity.Id);
        Assert.AreEqual(dto.Name, entity.Name);
        Assert.AreEqual(dto.Description, entity.Description);
        Assert.AreEqual(dto.Active, entity.Active);
        Assert.AreEqual(TipoEstrategia.PuntuacionCombo, entity.Type);
        Assert.AreEqual(dto.Configuration, entity.Configuration);
    }

    [TestMethod]
    public void ScoringStrategyDto_ShouldConvertListFromEntities()
    {
        var entity1 = new ScoringStrategy("Strategy 1", TipoEstrategia.PuntuacionPorAtraccion, "Description 1", "{\"config1\": \"value1\"}");
        entity1.Id = Guid.NewGuid();
        entity1.Active = true;

        var entity2 = new ScoringStrategy("Strategy 2", TipoEstrategia.PuntuacionCombo, "Description 2", "{\"config2\": \"value2\"}");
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
}
