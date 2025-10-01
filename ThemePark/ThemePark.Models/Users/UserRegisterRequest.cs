using ThemePark.Entities;

namespace ThemePark.Models.Users;

public class UserRegisterRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Contraseña { get; set; } = string.Empty;
    public string FechaNacimiento { get; set; } = string.Empty;

    public User ToEntity()
    {
        return new User
        {
            Id = Guid.NewGuid(),
            Nombre = Nombre,
            Apellido = Apellido,
            Email = Email,
            Contraseña = Contraseña,
            FechaNacimiento = User.ParseFechaNacimiento(FechaNacimiento),
            FechaRegistro = System.DateTime.Now
        };
    }
}
