namespace ThemePark.Exceptions;

public sealed class CapacityExceededException : BaseCustomException
{
    public CapacityExceededException(string attractionName, int currentCapacity, int maxCapacity)
        : base($"La atracción '{attractionName}' ha alcanzado su capacidad máxima ({currentCapacity}/{maxCapacity})",
               $"Attraction '{attractionName}' has reached maximum capacity ({currentCapacity}/{maxCapacity})")
    {
    }

    public CapacityExceededException(string clientMessage, string technicalDetails, Exception innerException)
        : base(clientMessage, technicalDetails, innerException)
    {
    }
}
