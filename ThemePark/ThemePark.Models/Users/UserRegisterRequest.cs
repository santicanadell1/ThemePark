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
            Nombre = this.Nombre,
            Apellido = this.Apellido,
            Email = this.Email,
            Contraseña = this.Contraseña,
            FechaNacimiento = System.DateTime.Parse(this.FechaNacimiento),
            FechaRegistro = System.DateTime.Now
        };
    }
}
