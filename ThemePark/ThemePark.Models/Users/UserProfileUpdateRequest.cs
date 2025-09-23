using ThemePark.Entities;

namespace ThemePark.Models.Users;

public class UserProfileUpdateRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Contraseña { get; set; } = string.Empty;
    public string FechaNacimiento { get; set; } = string.Empty;

    public User ToEntity(Guid userId)
    {
        return new User
        {
            Id = userId,
            Nombre = Nombre,
            Apellido = Apellido,
            Email = Email,
            Contraseña = Contraseña,
            FechaNacimiento = System.DateTime.Parse(FechaNacimiento)
        };
    }
}
