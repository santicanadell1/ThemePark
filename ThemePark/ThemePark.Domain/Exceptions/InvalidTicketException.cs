namespace ThemePark.Exceptions;

public sealed class InvalidTicketException : BaseCustomException
{
    public InvalidTicketException(string reason)
        : base($"El ticket no es válido: {reason}",
               $"Ticket is invalid: {reason}")
    {
    }
}
