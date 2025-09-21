using ThemePark.Entities;

namespace ThemePark.IDataAccess;

public interface IScoringStrategyRepository
{
    ScoringStrategy Add(ScoringStrategy scoringStrategy);
    ScoringStrategy Update(ScoringStrategy scoringStrategy);
    ScoringStrategy GetById(Guid id);
    List<ScoringStrategy> GetAll();
    List<ScoringStrategy> GetAllActive();
    bool Delete(Guid id);
    bool ExistsByName(string name);
}
