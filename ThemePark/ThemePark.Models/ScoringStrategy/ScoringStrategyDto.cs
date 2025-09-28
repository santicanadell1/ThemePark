using ThemePark.Enums;
using ThemePark.Models.Configuracion;
using ThemePark.Models.Enums;

namespace ThemePark.Models.ScoringStrategy;

public class ScoringStrategyDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool Active { get; set; }
    public TipoAlgoritmoDto Algorithm { get; set; } = TipoAlgoritmoDto.PuntuacionPorAtraccion;
    public string Configuration { get; set; } = string.Empty;
    public ConfiguracionDto? ConfiguracionTyped { get; set; }

    public static ScoringStrategyDto FromEntity(Entities.ScoringStrategy entity)
    {
        return new ScoringStrategyDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            Active = entity.Active,
            Algorithm = MapToDto(entity.Type),
            Configuration = entity.Configuration,
            ConfiguracionTyped = entity.ConfiguracionTyped != null ? ConfiguracionDto.FromEntity(entity.ConfiguracionTyped) : null
        };
    }

    public static List<ScoringStrategyDto> FromEntities(List<Entities.ScoringStrategy> entities)
    {
        return entities.Select(FromEntity).ToList();
    }

    public Entities.ScoringStrategy ToEntity()
    {
        var type = MapToEntity(Algorithm);
        var entity = new Entities.ScoringStrategy(Name, type, Description, Configuration)
        {
            Id = Id,
            Active = Active
        };
        return entity;
    }

    private static TipoAlgoritmoDto MapToDto(TipoEstrategia entityType)
    {
        return entityType switch
        {
            TipoEstrategia.PuntuacionPorAtraccion => TipoAlgoritmoDto.PuntuacionPorAtraccion,
            TipoEstrategia.PuntuacionCombo => TipoAlgoritmoDto.PuntuacionCombo,
            TipoEstrategia.PuntuacionPorEvento => TipoAlgoritmoDto.PuntuacionPorEvento,
            _ => TipoAlgoritmoDto.PuntuacionPorAtraccion
        };
    }

    private static TipoEstrategia MapToEntity(TipoAlgoritmoDto dtoType)
    {
        return dtoType switch
        {
            TipoAlgoritmoDto.PuntuacionPorAtraccion => TipoEstrategia.PuntuacionPorAtraccion,
            TipoAlgoritmoDto.PuntuacionCombo => TipoEstrategia.PuntuacionCombo,
            TipoAlgoritmoDto.PuntuacionPorEvento => TipoEstrategia.PuntuacionPorEvento,
            _ => TipoEstrategia.PuntuacionPorAtraccion
        };
    }
}
