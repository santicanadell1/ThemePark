namespace ThemePark.Models.DTOs.ScoringStrategy;

public class ScoringStrategyDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool Active { get; set; }
    public string Algorithm { get; set; } = string.Empty;
    public string Configuration { get; set; } = string.Empty;
}
