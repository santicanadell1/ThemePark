namespace ThemePark.Exceptions;

public sealed class ActiveIncidentException : BaseCustomException
{
    public ActiveIncidentException(string attractionName)
        : base($"La atracción '{attractionName}' no está disponible debido a una incidencia activa",
               $"Attraction '{attractionName}' is not available due to an active incident")
    {
    }

    public ActiveIncidentException(string clientMessage, string technicalDetails, Exception innerException)
        : base(clientMessage, technicalDetails, innerException)
    {
    }
}
