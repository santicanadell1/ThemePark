using System.Text.Json;
using ThemePark.Entities;
using ThemePark.IBusinessLogic;

namespace ScoringStrategyPlugins;

public class PuntuacionPorHoraPlugin : IScoringStrategyPlugin
{
    public string StrategyName => "Puntuación por Hora";

    public string Description => "Aplica multiplicadores de puntuación basados en la hora del día de la visita";

    public string StrategyTypeIdentifier => "PuntuacionPorHora";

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
        return new PuntuacionPorHoraAlgorithm();
    }
}
