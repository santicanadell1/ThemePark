using ThemePark.Entities;

namespace ThemePark.Models.Users;

public class UserProfileUpdateRequest
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string FechaNacimiento { get; set; } = string.Empty;

    public User ToEntity()
    {
        return new User
        {
            Id = Id,
            Nombre = Nombre,
            Apellido = Apellido,
            FechaNacimiento = System.DateTime.Parse(FechaNacimiento)
        };
    }
}
