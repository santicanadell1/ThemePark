namespace ThemePark.Models.Attractions;

public class IncidentResponseModel
{
    public string Id { get; set; } = string.Empty;
    public string Atraccion { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string FechaCreacion { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;

    public static IncidentResponseModel FromIncidentData(string incidentId, string atraccionNombre, string descripcion, System.DateTime fechaCreacion)
    {
        return new IncidentResponseModel
        {
            Id = incidentId,
            Atraccion = atraccionNombre,
            Descripcion = descripcion,
            FechaCreacion = fechaCreacion.ToString("yyyy-MM-ddTHH:mm:ss"),
            Estado = "Activa"
        };
    }
}
