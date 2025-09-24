using System.Text.Json;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic.ScoringStrategy;

public class ScoringStrategyService(IScoringStrategyRepository repository) : IScoringStrategyService
{
    public List<Entities.ScoringStrategy> GetAllStrategies()
    {
        return repository.GetAll();
    }

    public Entities.ScoringStrategy GetByName(string name)
    {
        return repository.GetAll().First(s => s.Name == name);
    }

    public Entities.ScoringStrategy? GetActiveStrategy()
    {
        return repository.GetActiveStrategy();
    }

    public Entities.ScoringStrategy Create(Entities.ScoringStrategy entity)
    {
        ValidateJsonFormat(entity);
        return repository.Add(entity);
    }

    public Entities.ScoringStrategy ToggleActive(string name)
    {
        var strategy = repository.GetAll().First(s => s.Name == name);
        var allStrategies = repository.GetAll();
        if(!strategy.Active)
        {
            var hasAnotherActive = allStrategies.Any(s => s.Active && s.Name != name);
            if(hasAnotherActive)
            {
                throw new InvalidOperationException("Cannot activate strategy: another strategy is already active");
            }
        }

        strategy.Active = !strategy.Active;
        return repository.Update(strategy);
    }

    public Entities.ScoringStrategy Update(string name, Entities.ScoringStrategy partialUpdate)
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

    private void ValidateJsonFormat(Entities.ScoringStrategy strategy)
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
