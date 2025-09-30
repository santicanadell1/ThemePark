using ThemePark.Exceptions;

namespace ThemePark.IDataAccess.Exceptions;

public sealed class EventNotFoundException : BaseCustomException
{
    public EventNotFoundException(Guid eventId)
        : base($"Evento con ID {eventId} no encontrado",
               $"Event with ID {eventId} not found")
    {
    }

    public EventNotFoundException(string clientMessage, string technicalDetails, Exception innerException)
        : base(clientMessage, technicalDetails, innerException)
    {
    }
}
