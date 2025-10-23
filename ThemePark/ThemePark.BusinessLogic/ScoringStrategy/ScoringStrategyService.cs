using ThemePark.IBusinessLogic;
using ThemePark.IBusinessLogic.Exceptions;
using ThemePark.IDataAccess;
using ThemePark.IDataAccess.Exceptions;

namespace ThemePark.BusinessLogic.ScoringStrategy;

public class ScoringStrategyService(IScoringStrategyRepository repository, IScoringAlgorithmFactory algorithmFactory, IPluginLoader pluginLoader) : IScoringStrategyService
{
    private readonly IPluginLoader _pluginLoader = pluginLoader;
    public List<Entities.ScoringStrategy> GetAllStrategies()
    {
        return repository.GetAll();
    }

    public Entities.ScoringStrategy GetByName(string name)
    {
        var strategy = repository.GetAll().FirstOrDefault(s => s.Name == name);
        if(strategy == null)
        {
            throw new ScoringStrategyNotFoundException(name);
        }

        return strategy;
    }

    public Entities.ScoringStrategy? GetActiveStrategy()
    {
        return repository.GetActiveStrategy();
    }

    public Entities.ScoringStrategy Create(Entities.ScoringStrategy entity)
    {
        return repository.Add(entity);
    }

    public int CalculateVisitPoints(Entities.Visit visit, List<Entities.Visit> userVisits)
    {
        var activeStrategy = repository.GetActiveStrategy();
        if(activeStrategy == null)
        {
            throw ScoringStrategyException.NoActiveStrategy();
        }

        if(activeStrategy.ConfiguracionTyped == null)
        {
            throw ScoringStrategyException.NoTypedConfiguration();
        }

        var algorithm = algorithmFactory.CreateAlgorithm(activeStrategy.Type);
        return algorithm.CalculatePoints(visit, activeStrategy.ConfiguracionTyped, userVisits);
    }

    public Entities.ScoringStrategy ToggleActive(string name)
    {
        var strategy = repository.GetAll().FirstOrDefault(s => s.Name == name);
        if(strategy == null)
        {
            throw new ScoringStrategyNotFoundException(name);
        }

        if(strategy.Active)
        {
            throw ScoringStrategyException.CannotActivateStrategy();
        }

        var allStrategies = repository.GetAll();
        var hasAnotherActive = allStrategies.Any(s => s.Active && s.Name != name);
        if(hasAnotherActive)
        {
            throw ScoringStrategyException.CannotActivateStrategy();
        }

        strategy.Active = true;
        return repository.Update(strategy);
    }

    public void Deactivate()
    {
        var activeStrategy = repository.GetActiveStrategy();
        if(activeStrategy == null)
        {
            throw ScoringStrategyException.NoActiveStrategyToDeactivate();
        }

        activeStrategy.Active = false;
        repository.Update(activeStrategy);
    }

    public Entities.ScoringStrategy Update(string name, Entities.ScoringStrategy partialUpdate)
    {
        var existingStrategy = repository.GetAll().FirstOrDefault(s => s.Name == name);
        if(existingStrategy == null)
        {
            throw new ScoringStrategyNotFoundException(name);
        }

        if(!string.IsNullOrEmpty(partialUpdate.Description))
        {
            existingStrategy.Description = partialUpdate.Description;
        }

        if(partialUpdate.ConfiguracionTyped != null)
        {
            existingStrategy.ConfiguracionTyped = partialUpdate.ConfiguracionTyped;
        }

        return repository.Update(existingStrategy);
    }

    public void Delete(string name)
    {
        var strategy = repository.GetAll().FirstOrDefault(s => s.Name == name);
        if(strategy == null)
        {
            throw new ScoringStrategyNotFoundException(name);
        }

        if(strategy.Active)
        {
            throw ScoringStrategyException.CannotDeleteActiveStrategy();
        }

        repository.Delete(strategy.Id);
    }

    public List<object> GetAvailableStrategyTypes()
    {
        var types = new List<object>
        {
            new
            {
                Id = "PuntuacionPorAtraccion",
                Name = "Puntuación por Atracción",
                Description = "Asigna puntos según el tipo de atracción visitada",
                IsPlugin = false
            },
            new
            {
                Id = "PuntuacionCombo",
                Name = "Puntuación Combo",
                Description = "Bonifica al visitar combinaciones específicas de atracciones",
                IsPlugin = false
            },
            new
            {
                Id = "PuntuacionPorEvento",
                Name = "Puntuación por Evento",
                Description = "Otorga puntos al participar en eventos especiales",
                IsPlugin = false
            }
        };

        var plugins = _pluginLoader.GetAllPlugins();
        foreach (var plugin in plugins)
        {
            types.Add(new
            {
                Id = plugin.StrategyTypeIdentifier,
                Name = plugin.StrategyName,
                Description = plugin.Description,
                IsPlugin = true
            });
        }

        return types;
    }
}
