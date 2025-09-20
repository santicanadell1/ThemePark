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
            Id = this.Id,
            Nombre = this.Nombre,
            Apellido = this.Apellido,
            FechaNacimiento = System.DateTime.Parse(this.FechaNacimiento)
        };
    }
}
