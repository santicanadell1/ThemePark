namespace ThemePark.Models.Users;

public class UserProfileUpdateRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string FechaNacimiento { get; set; } = string.Empty;
}
