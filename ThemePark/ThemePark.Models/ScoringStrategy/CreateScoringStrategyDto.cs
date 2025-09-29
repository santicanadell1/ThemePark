using ThemePark.Enums;
using ThemePark.Models.Configuracion;
using ThemePark.Models.Enums;

namespace ThemePark.Models.ScoringStrategy;

public class CreateScoringStrategyDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TipoAlgoritmoDto Algorithm { get; set; } = TipoAlgoritmoDto.PuntuacionPorAtraccion;
    public ConfiguracionDto ConfiguracionTyped { get; set; } = null!;

    public Entities.ScoringStrategy ToEntity()
    {
        var type = MapToEntity(Algorithm);
        var configuration = ConfiguracionTyped.ToEntity();
        return new Entities.ScoringStrategy(Name, type, Description, configuration);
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
