namespace ThemePark.Models.Attractions;

public class RegisterExitRequest
{
    public string CodigoIdentificacion { get; set; } = string.Empty;

    public string ToEntity() => CodigoIdentificacion;
}