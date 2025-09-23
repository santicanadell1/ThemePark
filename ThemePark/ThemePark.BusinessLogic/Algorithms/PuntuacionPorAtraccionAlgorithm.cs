using System.Text.Json;
using ThemePark.BusinessLogic.ScoringStrategy;
using ThemePark.Entities;

namespace ThemePark.BusinessLogic.Algorithms;

public class PuntuacionPorAtraccionAlgorithm : IScoringAlgorithm
{
    public int CalculatePoints(Visit visit, string configuration, List<Visit> userVisits)
    {
        var config = JsonDocument.Parse(configuration);
        var attractionPoints = config.RootElement.GetProperty("attractionPoints");

        var attractionType = visit.AttractionName.ToLower();

        if (attractionPoints.TryGetProperty(attractionType, out var pointsElement))
        {
            return pointsElement.GetInt32();
        }

        throw new KeyNotFoundException($"Attraction type '{attractionType}' not found in configuration");
    }
}
