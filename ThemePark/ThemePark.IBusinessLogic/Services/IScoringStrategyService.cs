using ThemePark.Models.DTOs.ScoringStrategy;

namespace ThemePark.IBusinessLogic.Services;

public interface IScoringStrategyService
{
    List<ScoringStrategyDto> GetAllStrategies();
    ScoringStrategyDto GetByName(string name);
    ScoringStrategyDto Create(CreateScoringStrategyDto createDto);
    ScoringStrategyDto ToggleActive(string name);
    ScoringStrategyDto Update(string name, UpdateScoringStrategyDto updateDto);
    void Delete(string name);
}
