using ThemePark.Exceptions;

namespace ThemePark.IDataAccess.Exceptions;

public sealed class VisitNotFoundException : BaseCustomException
{
    public VisitNotFoundException(Guid visitId)
        : base($"Visita con ID {visitId} no encontrada",
               $"Visit with ID {visitId} not found")
    {
    }

    public VisitNotFoundException(Guid userId, string attractionName)
        : base($"Visita activa del usuario {userId} en atracción '{attractionName}' no encontrada",
               $"Active visit for user {userId} in attraction '{attractionName}' not found")
    {
    }

    public VisitNotFoundException(string clientMessage, string technicalDetails, Exception innerException)
        : base(clientMessage, technicalDetails, innerException)
    {
    }
}
