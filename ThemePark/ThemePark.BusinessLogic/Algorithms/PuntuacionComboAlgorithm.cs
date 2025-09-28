using System.Text.Json;
using ThemePark.Entities;
using ThemePark.IBusinessLogic;

namespace ThemePark.BusinessLogic.Algorithms;

public class PuntuacionComboAlgorithm : IScoringAlgorithm
{
    public int CalculatePoints(Visit visit, string configuration, List<Visit> userVisits)
    {
        var config = JsonDocument.Parse(configuration);
        var timeWindowMinutes = config.RootElement.GetProperty("timeWindowMinutes").GetInt32();
        var bonusPoints = config.RootElement.GetProperty("bonusPoints").GetInt32();
        var minimumAttractions = config.RootElement.GetProperty("minimumAttractions").GetInt32();

        var currentTime = visit.EntryTime;
        var timeWindow = TimeSpan.FromMinutes(timeWindowMinutes);

        var recentVisits = userVisits.Where(v =>
            currentTime - v.EntryTime <= timeWindow &&
            v.AttractionName != visit.AttractionName)
            .ToList();

        if(recentVisits.Count + 1 >= minimumAttractions)
        {
            return bonusPoints + visit.Attraction!.Points;
        }

        return visit.Attraction!.Points;
    }

    public int CalculatePoints(Visit visit, Configuracion configuration, List<Visit> userVisits)
    {
        if (configuration is not ConfiguracionPorCombo comboConfig)
        {
            throw new ArgumentException("Configuration must be ConfiguracionPorCombo for this algorithm");
        }

        var currentTime = visit.EntryTime;
        var timeWindow = TimeSpan.FromMinutes(comboConfig.VentanaTemporalMinutos);

        var recentVisits = userVisits.Where(v =>
            currentTime - v.EntryTime <= timeWindow &&
            v.AttractionName != visit.AttractionName)
            .ToList();

        if(recentVisits.Count + 1 >= comboConfig.MinimoAtracciones)
        {
            return comboConfig.BonusMultiplicador + visit.Attraction!.Points;
        }

        return visit.Attraction!.Points;
    }
}
