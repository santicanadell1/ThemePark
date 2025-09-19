namespace ThemePark.Models.Users;

public class UserRegisterRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Contraseña { get; set; } = string.Empty;
    public string FechaNacimiento { get; set; } = string.Empty;
}
