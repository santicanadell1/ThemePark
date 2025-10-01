using ThemePark.Exceptions;

namespace ThemePark.IDataAccess.Exceptions;

public sealed class EventNotFoundException : BaseCustomException
{
    public EventNotFoundException(Guid eventId)
        : base($"Evento con ID {eventId} no encontrado",
               $"Event with ID {eventId} not found")
    {
    }
}
