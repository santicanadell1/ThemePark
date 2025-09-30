using ThemePark.Exceptions;

namespace ThemePark.IBusinessLogic.Exceptions;

public sealed class EventCapacityExceededException : BaseCustomException
{
    public EventCapacityExceededException(string eventName, int maxCapacity)
        : base($"El evento '{eventName}' ha alcanzado su capacidad máxima de {maxCapacity} personas",
               $"Event '{eventName}' has reached its maximum capacity of {maxCapacity} people")
    {
    }

    public EventCapacityExceededException(string eventName, int maxCapacity, int currentCapacity)
        : base($"El evento '{eventName}' ha alcanzado su capacidad máxima. Capacidad: {currentCapacity}/{maxCapacity}",
               $"Event '{eventName}' has reached its maximum capacity. Capacity: {currentCapacity}/{maxCapacity}")
    {
    }
}
