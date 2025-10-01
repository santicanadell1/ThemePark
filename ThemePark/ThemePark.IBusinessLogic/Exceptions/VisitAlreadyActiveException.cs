using ThemePark.Exceptions;

namespace ThemePark.IBusinessLogic.Exceptions;

public sealed class VisitAlreadyActiveException : BaseCustomException
{
    public VisitAlreadyActiveException(string attractionName)
        : base($"Ya existe una visita activa en la atracción '{attractionName}'. Debe registrar la salida antes de ingresar nuevamente",
               $"An active visit already exists at attraction '{attractionName}'. Must register exit before entering again")
    {
    }
}
