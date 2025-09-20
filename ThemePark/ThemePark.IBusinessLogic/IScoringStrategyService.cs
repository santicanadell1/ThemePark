using ThemePark.Models.ScoringStrategy;

namespace ThemePark.IBusinessLogic;

public interface IScoringStrategyService
{
    List<ScoringStrategyDto> GetAllStrategies();
    ScoringStrategyDto GetByName(string name);
    ScoringStrategyDto Create(CreateScoringStrategyDto createDto);
    ScoringStrategyDto ToggleActive(string name);
    ScoringStrategyDto Update(string name, UpdateScoringStrategyDto updateDto);
    void Delete(string name);
}
