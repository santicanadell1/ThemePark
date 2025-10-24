using ThemePark.Entities;
using ThemePark.IBusinessLogic;

namespace ScoringStrategyPlugins;

public class PuntuacionPorHoraPlugin : IScoringStrategyPlugin
{
    public string StrategyName => throw new NotImplementedException();

    public string Description => throw new NotImplementedException();

    public string StrategyTypeIdentifier => throw new NotImplementedException();

    public object GetConfigurationSchema()
    {
        throw new NotImplementedException();
    }

    public Configuracion CreateDefaultConfiguration()
    {
        throw new NotImplementedException();
    }

    public Configuracion CreateConfigurationFromJson(string json)
    {
        throw new NotImplementedException();
    }

    public string SerializeConfiguration(Configuracion config)
    {
        throw new NotImplementedException();
    }

    public bool ValidateConfiguration(Configuracion config)
    {
        throw new NotImplementedException();
    }

    public IScoringAlgorithm CreateAlgorithm(IServiceProvider serviceProvider)
    {
        throw new NotImplementedException();
    }
}
