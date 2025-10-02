using ThemePark.Entities;
using ThemePark.IBusinessLogic;
using ThemePark.IBusinessLogic.Exceptions;

namespace ThemePark.BusinessLogic.Algorithms;

public class PuntuacionPorAtraccionAlgorithm : IScoringAlgorithm
{
    public int CalculatePoints(Visit visit, Configuracion configuration, List<Visit> userVisits)
    {
        if(configuration is not ConfiguracionPorAtraccion atraccionConfig)
        {
            throw ScoringStrategyException.InvalidConfigurationType("ConfiguracionPorAtraccion");
        }

        var attractionType = visit.AttractionName.ToLower();
        if(atraccionConfig.Valores.TryGetValue(attractionType, out var points))
        {
            return points;
        }

        return visit.Attraction!.Points;
    }
}
