using ThemePark.Exceptions;

namespace ThemePark.IBusinessLogic.Exceptions;

public sealed class TicketAlreadyUsedException : BaseCustomException
{
    public TicketAlreadyUsedException(string attractionName)
        : base($"El ticket ya fue utilizado para acceder a la atracción '{attractionName}'",
               $"Ticket has already been used to access attraction '{attractionName}'")
    {
    }

    public TicketAlreadyUsedException(string ticketId, string attractionName)
        : base($"El ticket '{ticketId}' ya fue utilizado para acceder a la atracción '{attractionName}'",
               $"Ticket '{ticketId}' has already been used to access attraction '{attractionName}'")
    {
    }
}
