using ThemePark.Entities;

namespace ThemePark.IBusinessLogic;

public interface IScoringStrategyPlugin
{
    string StrategyName { get; }
    string Description { get; }
    string StrategyTypeIdentifier { get; }

    // Schema para generar formulario dinámico en la UI
    object GetConfigurationSchema();

    // Manejo de configuración
    Configuracion CreateDefaultConfiguration();
    Configuracion CreateConfigurationFromJson(string json);
    string SerializeConfiguration(Configuracion config);
    bool ValidateConfiguration(Configuracion config);

    // Creación del algoritmo
    IScoringAlgorithm CreateAlgorithm(IServiceProvider serviceProvider);
}
