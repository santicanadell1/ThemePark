using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ThemePark.Models.Attractions;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public class CreateMaintenanceRequest
{
    [Required(ErrorMessage = "El campo 'fecha' es requerido")]
    public string Fecha { get; set; } = string.Empty;

    [Required(ErrorMessage = "El campo 'horaInicio' es requerido")]
    public string HoraInicio { get; set; } = string.Empty;

    [Required(ErrorMessage = "El campo 'duracionMinutos' es requerido")]
    public int? DuracionMinutos { get; set; }

    [Required(ErrorMessage = "El campo 'descripcion' es requerido")]
    public string Descripcion { get; set; } = string.Empty;

    public (System.DateTime fecha, System.TimeSpan horaInicio) ParseDates()
    {
        var fecha = System.DateTime.Parse(Fecha);
        var horaInicio = System.TimeSpan.Parse(HoraInicio);
        return (fecha, horaInicio);
    }
}
