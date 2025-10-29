using ThemePark.Entities;
using ThemePark.Enums;

namespace ScoringStrategyPlugins;

public class ConfiguracionPorHora : Configuracion
{
    public override TipoEstrategia? Tipo => null;
    public Dictionary<int, double> HourMultipliers { get; set; }

    public ConfiguracionPorHora(Dictionary<int, double> hourMultipliers)
    {
        HourMultipliers = hourMultipliers;
    }

    public ConfiguracionPorHora()
    {
        HourMultipliers = new Dictionary<int, double>();
    }

    public double GetMultiplierForHour(int hour)
    {
        return HourMultipliers.TryGetValue(hour, out var multiplier) ? multiplier : 1.0;
    }
}
