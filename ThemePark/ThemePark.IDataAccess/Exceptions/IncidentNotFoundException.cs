using ThemePark.Exceptions;

namespace ThemePark.IDataAccess.Exceptions;

public sealed class IncidentNotFoundException : BaseCustomException
{
    public IncidentNotFoundException(string id)
        : base($"Incidente con ID '{id}' no encontrado",
               $"Incident with ID '{id}' not found")
    {
    }

    public IncidentNotFoundException(string clientMessage, string technicalDetails, Exception innerException)
        : base(clientMessage, technicalDetails, innerException)
    {
    }
}
