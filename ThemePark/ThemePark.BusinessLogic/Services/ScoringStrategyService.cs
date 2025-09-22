using ThemePark.Entities;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic.Services;

public class ScoringStrategyService(IScoringStrategyRepository repository) : IScoringStrategyService
{
    public List<ScoringStrategy> GetAllStrategies()
    {
        return repository.GetAll();
    }

    public ScoringStrategy GetByName(string name)
    {
        return repository.GetAll().First(s => s.Name == name);
    }

    public ScoringStrategy Create(ScoringStrategy entity)
    {
        return repository.Add(entity);
    }

    public ScoringStrategy ToggleActive(string name)
    {
        throw new NotImplementedException();
    }

    public ScoringStrategy Update(string name, ScoringStrategy partialUpdate)
    {
        throw new NotImplementedException();
    }

    public void Delete(string name)
    {
        throw new NotImplementedException();
    }
}
