using ThemePark.Exceptions;

namespace ThemePark.IBusinessLogic.Exceptions;

public sealed class EventNotStartedException : BaseCustomException
{
    public EventNotStartedException(string eventName, DateTime startDate)
        : base($"El evento '{eventName}' aún no ha comenzado. Inicia el: {startDate:dd/MM/yyyy HH:mm}",
               $"Event '{eventName}' has not started yet. Starts on: {startDate:dd/MM/yyyy HH:mm}")
    {
    }

    public EventNotStartedException(string eventName, DateTime startDate, DateTime currentDate)
        : base($"El evento '{eventName}' aún no ha comenzado. Inicia el: {startDate:dd/MM/yyyy HH:mm}. Fecha actual: {currentDate:dd/MM/yyyy HH:mm}",
               $"Event '{eventName}' has not started yet. Starts on: {startDate:dd/MM/yyyy HH:mm}. Current date: {currentDate:dd/MM/yyyy HH:mm}")
    {
    }
}
