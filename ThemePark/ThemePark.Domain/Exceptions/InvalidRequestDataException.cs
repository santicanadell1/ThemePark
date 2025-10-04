namespace ThemePark.Exceptions;

public sealed class InvalidRequestDataException : BaseCustomException
{
    public InvalidRequestDataException(string message)
        : base(message, $"Invalid request data: {message}")
    {
    }
}
