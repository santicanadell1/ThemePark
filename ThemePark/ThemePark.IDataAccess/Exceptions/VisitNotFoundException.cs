using ThemePark.Exceptions;

namespace ThemePark.IDataAccess.Exceptions;

public sealed class VisitNotFoundException : BaseCustomException
{
    public VisitNotFoundException(Guid visitId)
        : base($"Visita con ID {visitId} no encontrada",
               $"Visit with ID {visitId} not found")
    {
    }
}
