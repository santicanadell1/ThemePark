namespace ThemePark.Models.Attractions;

public class CreateIncidentRequest
{
    public string Descripcion { get; set; } = string.Empty;
    public string Prioridad { get; set; } = string.Empty;
}
