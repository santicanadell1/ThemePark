using ThemePark.Exceptions;

namespace ThemePark.IBusinessLogic.Exceptions;

public sealed class TicketNotValidForDateException : BaseCustomException
{
    public TicketNotValidForDateException(DateTime validDate)
        : base($"El ticket no es válido para la fecha actual. Fecha válida: {validDate:dd/MM/yyyy}",
               $"Ticket is not valid for current date. Valid date: {validDate:dd/MM/yyyy}")
    {
    }

    public TicketNotValidForDateException(string ticketId, DateTime validDate, DateTime currentDate)
        : base($"El ticket '{ticketId}' no es válido para la fecha {currentDate:dd/MM/yyyy}. Fecha válida: {validDate:dd/MM/yyyy}",
               $"Ticket '{ticketId}' is not valid for date {currentDate:dd/MM/yyyy}. Valid date: {validDate:dd/MM/yyyy}")
    {
    }
}
