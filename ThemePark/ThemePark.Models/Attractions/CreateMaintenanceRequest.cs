using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using ThemePark.Entities;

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

    public (System.DateTime Fecha, System.TimeSpan HoraInicio) ParseDates()
    {
        var fecha = System.DateTime.Parse(Fecha);
        var horaInicio = System.TimeSpan.Parse(HoraInicio);
        return (fecha, horaInicio);
    }

    public Maintenance ToEntity(string attractionName)
    {
        var (fecha, horaInicio) = ParseDates();
        return new Maintenance(attractionName, fecha, horaInicio, DuracionMinutos!.Value, Descripcion);
    }
}
