using System.Text.Json;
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
        ValidateJsonFormat(entity);
        return repository.Add(entity);
    }

    public ScoringStrategy ToggleActive(string name)
    {
        var strategy = repository.GetAll().First(s => s.Name == name);
        strategy.Active = !strategy.Active;
        return repository.Update(strategy);
    }

    public ScoringStrategy Update(string name, ScoringStrategy partialUpdate)
    {
        var existingStrategy = repository.GetAll().First(s => s.Name == name);

        if(!string.IsNullOrEmpty(partialUpdate.Description))
        {
            existingStrategy.Description = partialUpdate.Description;
        }

        if(!string.IsNullOrEmpty(partialUpdate.Configuration))
        {
            ValidateJsonFormat(partialUpdate);
            existingStrategy.Configuration = partialUpdate.Configuration;
        }

        return repository.Update(existingStrategy);
    }

    public void Delete(string name)
    {
        var strategy = repository.GetAll().First(s => s.Name == name);
        repository.Delete(strategy.Id);
    }

    private void ValidateJsonFormat(ScoringStrategy strategy)
    {
        try
        {
            JsonDocument.Parse(strategy.Configuration);
        }
        catch(JsonException)
        {
            throw new FormatException("Configuration must be valid JSON format");
        }
    }
}
