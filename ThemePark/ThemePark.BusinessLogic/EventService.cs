using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic;

public class EventService(IEventRepository repository) : IEventsService
{
    public object CreateEvent(string nombre, DateTime fecha, TimeSpan hora, int aforo, decimal costoAdicional, List<string> atraccionesIncluidas)
    {
        throw new NotImplementedException();
    }

    public void DeleteEvent(string id)
    {
        throw new NotImplementedException();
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
