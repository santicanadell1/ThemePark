using ThemePark.Exceptions;

namespace ThemePark.IBusinessLogic.Exceptions;

public sealed class InvalidAuthenticationException : BaseCustomException
{
    public InvalidAuthenticationException(string field)
        : base($"{field} no puede estar vacío o nulo", $"{field} cannot be empty or null")
    {
    }
}
