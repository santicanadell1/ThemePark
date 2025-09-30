namespace ThemePark.Exceptions;

public sealed class ForbiddenException : BaseCustomException
{
    public ForbiddenException(string message)
        : base(message, message)
    {
    }
}
