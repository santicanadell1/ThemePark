using ThemePark.Exceptions;

namespace ThemePark.DataAccess.Exceptions;

public sealed class AttractionNotFoundException : BaseCustomException
{
    public AttractionNotFoundException(string nombre)
        : base($"Atracción '{nombre}' no encontrada",
               $"Attraction '{nombre}' not found")
    {
    }

    public AttractionNotFoundException(string clientMessage, string technicalDetails, Exception innerException)
        : base(clientMessage, technicalDetails, innerException)
    {
    }
}
