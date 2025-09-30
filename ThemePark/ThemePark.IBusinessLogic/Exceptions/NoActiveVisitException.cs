using ThemePark.Exceptions;

namespace ThemePark.IBusinessLogic.Exceptions;

public sealed class NoActiveVisitException : BaseCustomException
{
    public NoActiveVisitException(string attractionName)
        : base($"No hay ninguna visita activa en la atracción '{attractionName}' para registrar salida",
               $"No active visit exists at attraction '{attractionName}' to register exit")
    {
    }

    public NoActiveVisitException(string attractionName, string userIdentification)
        : base($"No hay ninguna visita activa para el usuario '{userIdentification}' en la atracción '{attractionName}'",
               $"No active visit exists for user '{userIdentification}' at attraction '{attractionName}'")
    {
    }
}
