using ThemePark.Entities;

namespace ThemePark.Models.ScoringStrategy;

public class ScoringStrategyDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool Active { get; set; }
    public string Algorithm { get; set; } = string.Empty;
    public string Configuration { get; set; } = string.Empty;

    public static ScoringStrategyDto FromEntity(Entities.ScoringStrategy entity)
    {
        return new ScoringStrategyDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            Active = entity.Active,
            Algorithm = entity.Type.ToString(),
            Configuration = entity.Configuration
        };
    }
}
