using ThemePark.Models.DTOs.ScoringStrategy;

namespace ThemePark.IBusinessLogic.Services;

public interface IScoringStrategyService
{
    List<ScoringStrategyDto> GetAllStrategies();
}
