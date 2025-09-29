namespace ThemePark.Exceptions;

public sealed class InvalidTicketException : BaseCustomException
{
    public InvalidTicketException(string reason)
        : base($"El ticket no es válido: {reason}",
               $"Ticket is invalid: {reason}")
    {
    }

    public InvalidTicketException(string ticketId, string reason)
        : base($"El ticket '{ticketId}' no es válido: {reason}",
               $"Ticket '{ticketId}' is invalid: {reason}")
    {
    }

    public InvalidTicketException(string clientMessage, string technicalDetails, Exception innerException)
        : base(clientMessage, technicalDetails, innerException)
    {
    }
}
