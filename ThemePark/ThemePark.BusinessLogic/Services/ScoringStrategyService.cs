using ThemePark.Entities;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic.Services;

public class ScoringStrategyService : IScoringStrategyService
{
    private readonly IScoringStrategyRepository _repository;

    public ScoringStrategyService(IScoringStrategyRepository repository)
    {
        _repository = repository;
    }

    public List<ScoringStrategy> GetAllStrategies()
    {
        return _repository.GetAll();
    }

    public ScoringStrategy GetByName(string name)
    {
        throw new NotImplementedException();
    }

    public ScoringStrategy Create(ScoringStrategy entity)
    {
        throw new NotImplementedException();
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