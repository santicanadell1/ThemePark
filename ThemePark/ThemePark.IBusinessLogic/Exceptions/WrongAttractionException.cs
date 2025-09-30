using ThemePark.Exceptions;

namespace ThemePark.IBusinessLogic.Exceptions;

public sealed class WrongAttractionException : BaseCustomException
{
    public WrongAttractionException(string attractionName)
        : base($"Este ticket no es válido para la atracción '{attractionName}'",
               $"This ticket is not valid for attraction '{attractionName}'")
    {
    }

    public WrongAttractionException(string ticketId, string attractionName, string validAttraction)
        : base($"El ticket '{ticketId}' no es válido para la atracción '{attractionName}'. Es válido para: {validAttraction}",
               $"Ticket '{ticketId}' is not valid for attraction '{attractionName}'. Valid for: {validAttraction}")
    {
    }
}
