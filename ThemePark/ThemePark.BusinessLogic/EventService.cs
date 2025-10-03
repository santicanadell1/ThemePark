using ThemePark.Entities;
using ThemePark.IBusinessLogic;
using ThemePark.IBusinessLogic.Exceptions;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic;

public class EventService(IEventRepository repository, IAttractionRepository attractionRepository) : IEventsService
{
    public object CreateEvent(string nombre, DateTime fecha, TimeSpan hora, int aforo, decimal costoAdicional, List<string> atraccionesIncluidas)
    {
        if(repository.ExistsByName(nombre))
        {
            throw BusinessLogicException.EventAlreadyExists(nombre);
        }

        var atraccionesNoExistentes = atraccionesIncluidas
            .Where(nombreAtraccion => !attractionRepository.ExistsByName(nombreAtraccion))
            .ToList();

        if(atraccionesNoExistentes.Count != 0)
        {
            throw BusinessLogicException.AttractionsNotFound(atraccionesNoExistentes);
        }

        var newEvent = new Event
        {
            Id = Guid.NewGuid(),
            Name = nombre,
            Fecha = fecha,
            Hora = hora,
            Aforo = aforo,
            CostoAdicional = costoAdicional,
            Atracciones = atraccionesIncluidas
                .Select(attractionRepository.GetByName)
                .ToList()
        };

        return repository.Add(newEvent);
    }

    public void DeleteEvent(string id)
    {
        var eventId = Guid.Parse(id);

        repository.GetById(eventId);

        repository.Delete(eventId);
    }

    public List<object> GetAllEvents()
    {
        var events = repository.GetAll();
        return events.Cast<object>().ToList();
    }

    public object GetEventById(string id)
    {
        var eventId = Guid.Parse(id);
        return repository.GetById(eventId);
    }
}
