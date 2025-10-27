using ThemePark.Enums;
using ThemePark.Models.Configuracion;
using ThemePark.Models.Enums;

namespace ThemePark.Models.ScoringStrategy;

public class ScoringStrategyDto
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public bool Activa { get; set; }
    public TipoAlgoritmoDto Algoritmo { get; set; } = TipoAlgoritmoDto.PuntuacionPorAtraccion;
    public ConfiguracionDto Configuracion { get; set; } = new ConfiguracionPorAtraccionDto();

    public static ScoringStrategyDto FromEntity(Entities.ScoringStrategy entity)
    {
        // Si es un plugin, no intentar convertir la configuración a DTO
        ConfiguracionDto configuracion = new ConfiguracionPorAtraccionDto();
        if (!string.IsNullOrEmpty(entity.PluginTypeIdentifier))
        {
            // Para plugins, usar configuración por defecto ya que no tienen DTO específico
            configuracion = new ConfiguracionPorAtraccionDto();
        }
        else if (entity.ConfiguracionTyped != null)
        {
            configuracion = ConfiguracionDto.FromEntity(entity.ConfiguracionTyped);
        }

        return new ScoringStrategyDto
        {
            Id = entity.Id,
            Nombre = entity.Name,
            Descripcion = entity.Description,
            Activa = entity.Active,
            Algoritmo = MapToDto(entity.Type),
            Configuracion = configuracion
        };
    }

    public static List<ScoringStrategyDto> FromEntities(List<Entities.ScoringStrategy> entities)
    {
        return entities.Select(FromEntity).ToList();
    }

    public Entities.ScoringStrategy ToEntity()
    {
        var type = MapToEntity(Algoritmo);
        var configuration = Configuracion.ToEntity();
        var entity = new Entities.ScoringStrategy(Nombre, type, Descripcion, configuration)
        {
            Id = Id,
            Active = Activa
        };
        return entity;
    }

    private static TipoAlgoritmoDto MapToDto(TipoEstrategia? entityType)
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
