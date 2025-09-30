namespace ThemePark.Exceptions;

public sealed class ForbiddenException(string message) : BaseCustomException(message, message)
{
}
