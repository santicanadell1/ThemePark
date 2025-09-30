namespace ThemePark.Exceptions;

public sealed class InvalidCredentialsException : BaseCustomException
{
    public InvalidCredentialsException()
        : base("Las credenciales proporcionadas son inválidas",
               "Invalid credentials provided")
    {
    }

    public InvalidCredentialsException(string field)
        : base($"{field} no puede estar vacío o nulo",
               $"{field} cannot be empty or null")
    {
    }
}
