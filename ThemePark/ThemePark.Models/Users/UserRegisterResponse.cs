namespace ThemePark.Models.Users;

public class UserRegisterResponse
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FechaNacimiento { get; set; } = string.Empty;
    public string NivelMembresia { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public string FechaRegistro { get; set; } = string.Empty;
}
