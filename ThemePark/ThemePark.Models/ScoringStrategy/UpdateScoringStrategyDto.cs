using ThemePark.Entities;
using ThemePark.Enums;
using ThemePark.Models.Enums;

namespace ThemePark.Models.ScoringStrategy;

public class UpdateScoringStrategyDto
{
    public string? Description { get; set; }
    public TipoAlgoritmoDto? Algorithm { get; set; }
    public string? Configuration { get; set; }
}
