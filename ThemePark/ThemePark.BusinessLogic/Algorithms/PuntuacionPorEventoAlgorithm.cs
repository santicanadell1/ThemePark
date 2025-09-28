using System.Text.Json;
using ThemePark.Entities;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic.Algorithms;

public class PuntuacionPorEventoAlgorithm(IEventRepository eventRepository) : IScoringAlgorithm
{
    private readonly IEventRepository _eventRepository = eventRepository;

    public int CalculatePoints(Visit visit, string configuration, List<Visit> userVisits)
    {
        var config = JsonDocument.Parse(configuration);
        var eventMultiplier = config.RootElement.GetProperty("eventMultiplier").GetDouble();
        var eventName = config.RootElement.GetProperty("eventName").GetString();

        var events = _eventRepository.Get(e => e.Name == eventName);
        var activeEvent = events.FirstOrDefault();

        if(activeEvent != null && visit.Attraction != null)
        {
            var eventStart = activeEvent.Fecha.Date + activeEvent.Hora;
            var eventEnd = eventStart.AddHours(4);

            var isDuringEvent = visit.EntryTime >= eventStart && visit.EntryTime <= eventEnd;
            var isAttractionInEvent = activeEvent.Atracciones.Any(a => a.Nombre == visit.Attraction.Nombre);

            if(isDuringEvent && isAttractionInEvent)
            {
                return (int)(visit.Attraction.Points * eventMultiplier);
            }
        }

        return visit.Attraction!.Points;
    }

    public int CalculatePoints(Visit visit, Configuracion configuration, List<Visit> userVisits)
    {
        if (configuration is not ConfiguracionPorEvento eventoConfig)
        {
            throw new ArgumentException("Configuration must be ConfiguracionPorEvento for this algorithm");
        }

        var events = _eventRepository.Get(e => e.Name == eventoConfig.Evento);
        var activeEvent = events.FirstOrDefault();

        if(activeEvent != null && visit.Attraction != null)
        {
            var eventStart = activeEvent.Fecha.Date + activeEvent.Hora;
            var eventEnd = eventStart.AddHours(4);

            var isDuringEvent = visit.EntryTime >= eventStart && visit.EntryTime <= eventEnd;
            var isAttractionInEvent = activeEvent.Atracciones.Any(a => a.Nombre == visit.Attraction.Nombre);

            if(isDuringEvent && isAttractionInEvent)
            {
                return eventoConfig.Puntos + visit.Attraction!.Points;
            }
        }

        return visit.Attraction!.Points;
    }
}
