using ThemePark.Models.Enums;

namespace ThemePark.Models.ScoringStrategy;

public class CreateScoringStrategyDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TipoAlgoritmoDto Algorithm { get; set; } = TipoAlgoritmoDto.PuntuacionPorAtraccion;
    public string Configuration { get; set; } = string.Empty;
}
