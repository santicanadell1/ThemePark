namespace ThemePark.Exceptions;

public sealed class MissingRoleException : BaseCustomException
{
    public MissingRoleException(string requiredRole)
        : base($"El usuario no tiene los permisos necesarios. Se requiere rol: {requiredRole}",
               $"User does not have required permissions. Required role: {requiredRole}")
    {
    }

    public MissingRoleException(string[] requiredRoles, string[] currentRoles)
        : base($"El usuario no tiene los permisos necesarios. Roles requeridos: {string.Join(", ", requiredRoles)}. Roles actuales: {string.Join(", ", currentRoles)}",
               $"User does not have required permissions. Required roles: {string.Join(", ", requiredRoles)}. Current roles: {string.Join(", ", currentRoles)}")
    {
    }
}
