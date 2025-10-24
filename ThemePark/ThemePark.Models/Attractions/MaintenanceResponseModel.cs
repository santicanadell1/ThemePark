using System;

namespace ThemePark.Models.Attractions;

public class MaintenanceResponseModel
{
    public string Id { get; set; } = string.Empty;
    public string Atraccion { get; set; } = string.Empty;
    public string Fecha { get; set; } = string.Empty;
    public string HoraInicio { get; set; } = string.Empty;
    public int DuracionMinutos { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string? IncidentId { get; set; }

    public static MaintenanceResponseModel FromMaintenanceData(
        string maintenanceId,
        string atraccionNombre,
        System.DateTime fecha,
        System.TimeSpan horaInicio,
        int duracionMinutos,
        string descripcion,
        string estado,
        string? incidentId = null)
    {
        return new MaintenanceResponseModel
        {
            Id = maintenanceId,
            Atraccion = atraccionNombre,
            Fecha = fecha.ToString("yyyy-MM-dd"),
            HoraInicio = horaInicio.ToString(@"hh\:mm"),
            DuracionMinutos = duracionMinutos,
            Descripcion = descripcion,
            Estado = estado,
            IncidentId = incidentId
        };
    }
}