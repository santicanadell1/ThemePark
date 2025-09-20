using ThemePark.Entities;
using ThemePark.Enums;
using ThemePark.Models.Enums;

namespace ThemePark.Models.ScoringStrategy;

public class UpdateScoringStrategyDto
{
    public string? Description { get; set; }
    public TipoAlgoritmoDto? Algorithm { get; set; }
    public string? Configuration { get; set; }

    public void ToEntity(Entities.ScoringStrategy entity)
    {
        if (Description != null)
        {
            entity.Description = Description;
        }

        if (Algorithm != null)
        {
            entity.Type = MapToEntity(Algorithm.Value);
        }

        if (Configuration != null)
        {
            entity.Configuration = Configuration;
        }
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
