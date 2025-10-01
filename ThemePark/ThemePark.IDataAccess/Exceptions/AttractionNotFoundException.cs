using ThemePark.Exceptions;

namespace ThemePark.IDataAccess.Exceptions;

public sealed class AttractionNotFoundException : BaseCustomException
{
    public AttractionNotFoundException(string nombre)
        : base($"Atracción '{nombre}' no encontrada",
               $"Attraction '{nombre}' not found")
    {
    }
}
