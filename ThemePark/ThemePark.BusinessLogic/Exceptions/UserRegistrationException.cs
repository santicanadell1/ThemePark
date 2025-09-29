using ThemePark.Exceptions;

namespace ThemePark.BusinessLogic.Exceptions;

public sealed class UserRegistrationException : BaseCustomException
{
    public UserRegistrationException(string email)
        : base($"Ya existe un usuario registrado con el email: {email}", $"User with email '{email}' already exists")
    {
    }

    public static UserRegistrationException EmailInUse(string email)
        => new($"El email {email} ya está en uso por otro usuario");

    private UserRegistrationException(string clientMessage, string technicalMessage)
        : base(clientMessage, technicalMessage)
    {
    }
}