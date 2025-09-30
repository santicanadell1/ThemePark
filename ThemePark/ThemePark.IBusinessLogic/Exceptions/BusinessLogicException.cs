using ThemePark.Exceptions;

namespace ThemePark.IBusinessLogic.Exceptions;

public sealed class BusinessLogicException(string message) : BaseCustomException(message, $"Business logic error: {message}")
{
    // Atracción exceptions
    public static BusinessLogicException AttractionAlreadyExists(string name)
        => new($"Ya existe una atracción con el nombre '{name}'");

    public static BusinessLogicException AttractionNotFound(string name)
        => new($"No existe una atracción con el nombre '{name}'");

    public static BusinessLogicException AttractionOutOfService()
        => new("La atracción está fuera de servicio");

    public static BusinessLogicException AttractionCapacityReached()
        => new("La atracción ha alcanzado su capacidad máxima");

    public static BusinessLogicException InvalidAttractionType(string tipo)
        => new($"Tipo de atracción inválido: '{tipo}'. Los tipos válidos son: 0=MontañaRusa, 1=Simulador, 2=Espectaculo, 3=ZonaInteractiva");

    public static BusinessLogicException InvalidQRCode()
        => new("Código QR inválido");

    public static BusinessLogicException InvalidEntryType()
        => new("Tipo de entrada debe ser 'NFC' o 'QR'");

    public static BusinessLogicException AgeRestriction(int minimumAge)
        => new($"Edad mínima requerida: {minimumAge} años");

    public static BusinessLogicException InvalidTicketDate()
        => new("El ticket no es válido para la fecha actual");

    public static BusinessLogicException ActiveVisitExists()
        => new("El usuario ya tiene una visita activa en esta atracción");

    public static BusinessLogicException NoActiveVisit()
        => new("No se encontró una visita activa para este usuario en esta atracción");

    public static BusinessLogicException NoValidTickets()
        => new("El usuario no tiene tickets válidos para la fecha actual");

    public static BusinessLogicException NoValidTicketForAttraction()
        => new("El usuario no tiene un ticket válido para esta atracción");

    // Incidente exceptions
    public static BusinessLogicException ActiveIncidentAlreadyExists(string attractionName)
        => new($"Ya existe una incidencia activa para la atracción '{attractionName}'");

    public static BusinessLogicException IncidentNotFound(string incidentId)
        => new($"No se encontró una incidencia con el ID '{incidentId}'");

    // Evento exceptions
    public static BusinessLogicException EventAlreadyExists(string name)
        => new($"Ya existe un evento con el nombre '{name}'");

    // Ticket exceptions
    public static BusinessLogicException UserNotExists()
        => new("Usuario no existe");

    public static BusinessLogicException EventNotExists()
        => new("Evento no existe");
}
