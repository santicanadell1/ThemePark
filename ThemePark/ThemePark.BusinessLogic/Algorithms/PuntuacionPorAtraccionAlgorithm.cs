using System.Text.Json;
using ThemePark.Entities;
using ThemePark.IBusinessLogic;

namespace ThemePark.BusinessLogic.Algorithms;

public class PuntuacionPorAtraccionAlgorithm : IScoringAlgorithm
{
    public int CalculatePoints(Visit visit, string configuration, List<Visit> userVisits)
    {
        var config = JsonDocument.Parse(configuration);
        var attractionPoints = config.RootElement.GetProperty("attractionPoints");
        var attractionType = visit.AttractionName.ToLower();
        try
        {
            var pointsElement = attractionPoints.GetProperty(attractionType);
            return pointsElement.GetInt32();
        }
        catch(KeyNotFoundException)
        {
            return visit.Attraction!.Points;
        }
    }

    public int CalculatePoints(Visit visit, Configuracion configuration, List<Visit> userVisits)
    {
        throw new NotImplementedException();
    }
}
