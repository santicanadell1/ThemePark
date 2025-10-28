using ThemePark.Entities;
using ThemePark.IBusinessLogic;

namespace ScoringStrategyPlugins;

public class PuntuacionPorHoraAlgorithm : IScoringAlgorithm
{
    public int CalculatePoints(Visit visit, Configuracion configuracion, List<Visit> userVisits)
    {
        if (configuracion is not ConfiguracionPorHora config)
        {
            throw new ArgumentException("La configuración debe ser de tipo ConfiguracionPorHora");
        }

        var basePoints = visit.Attraction!.Points;
        var visitHour = visit.EntryTime.Hour;
        var multiplier = config.GetMultiplierForHour(visitHour);

        return (int)(basePoints * multiplier);
    }
}
