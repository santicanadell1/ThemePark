using ThemePark.Entities;

namespace ThemePark.BusinessLogic.ScoringStrategy;

public interface IScoringAlgorithm
{
    int CalculatePoints(Visit visit, string configuration, List<Visit> userVisits);
}
