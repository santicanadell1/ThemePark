using System.Text.Json;
using ThemePark.BusinessLogic.ScoringStrategy;
using ThemePark.Entities;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic.Algorithms;

public class PuntuacionPorEventoAlgorithm : IScoringAlgorithm
{
    private readonly IEventRepository _eventRepository;

    public PuntuacionPorEventoAlgorithm(IEventRepository eventRepository)
    {
        _eventRepository = eventRepository;
    }

    public int CalculatePoints(Visit visit, string configuration, List<Visit> userVisits)
    {
        var config = JsonDocument.Parse(configuration);
        var eventMultiplier = config.RootElement.GetProperty("eventMultiplier").GetDouble();
        var eventName = config.RootElement.GetProperty("eventName").GetString();

        var events = _eventRepository.Get(e => e.Name == eventName);
        var activeEvent = events.FirstOrDefault();

        if (activeEvent != null && visit.Attraction != null)
        {
            var eventStart = activeEvent.Fecha.Date + activeEvent.Hora;
            var eventEnd = eventStart.AddHours(4);

            var isDuringEvent = visit.EntryTime >= eventStart && visit.EntryTime <= eventEnd;
            var isAttractionInEvent = activeEvent.Atracciones.Any(a => a.Nombre == visit.Attraction.Nombre);

            if (isDuringEvent && isAttractionInEvent)
            {
                return (int)(visit.Attraction.Points * eventMultiplier);
            }
        }

        return visit.Attraction!.Points;
    }
}
