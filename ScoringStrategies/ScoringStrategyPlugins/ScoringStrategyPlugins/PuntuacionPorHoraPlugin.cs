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
        return new
        {
            type = "object",
            properties = new
            {
                HourMultipliers = new
                {
                    type = "object",
                    description = "Multiplicadores de puntuación por hora del día (0-23)",
                    additionalProperties = new
                    {
                        type = "number",
                        minimum = 0.0
                    }
                }
            },
            required = new[] { "HourMultipliers" }
        };
    }

    public Configuracion CreateDefaultConfiguration()
    {
        var defaultMultipliers = new Dictionary<int, double>
        {
            { 18, 1.5 },
            { 19, 2.0 },
            { 20, 2.0 },
            { 21, 1.5 }
        };

        return new ConfiguracionPorHora(defaultMultipliers);
    }

    public Configuracion CreateConfigurationFromJson(string json)
    {
        var data = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json);
        if (data == null || !data.ContainsKey("HourMultipliers"))
        {
            throw new ArgumentException("El JSON debe contener 'HourMultipliers'");
        }

        var multipliers = new Dictionary<int, double>();
        var hourMultipliers = data["HourMultipliers"];

        foreach (var prop in hourMultipliers.EnumerateObject())
        {
            if (int.TryParse(prop.Name, out int hour))
            {
                multipliers[hour] = prop.Value.GetDouble();
            }
        }

        return new ConfiguracionPorHora(multipliers);
    }

    public string SerializeConfiguration(Configuracion config)
    {
        if (config is not ConfiguracionPorHora porHoraConfig)
        {
            throw new ArgumentException("La configuración debe ser de tipo ConfiguracionPorHora");
        }

        var data = new Dictionary<string, Dictionary<int, double>>
        {
            { "HourMultipliers", porHoraConfig.HourMultipliers }
        };

        return JsonSerializer.Serialize(data);
    }

    public bool ValidateConfiguration(Configuracion config)
    {
        if (config is not ConfiguracionPorHora porHoraConfig)
        {
            return false;
        }

        foreach (var hour in porHoraConfig.HourMultipliers.Keys)
        {
            if (hour < 0 || hour > 23)
            {
                return false;
            }
        }

        return true;
    }

    public IScoringAlgorithm CreateAlgorithm(IServiceProvider serviceProvider)
    {
        return new PuntuacionPorHoraAlgorithm();
    }
}
