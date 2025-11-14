using ThemePark.Entities;

namespace ThemePark.Models.Events;

public class EventResponseModel
{
    public string Id { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Fecha { get; set; } = string.Empty;
    public string Hora { get; set; } = string.Empty;
    public int Aforo { get; set; }
    public decimal CostoAdicional { get; set; }
    public List<string> AtraccionesIncluidas { get; set; } = [];

    public static EventResponseModel FromEvent(Event eventEntity)
    {
        return new EventResponseModel
        {
            Id = eventEntity.Id.ToString(),
            Nombre = eventEntity.Name,
            Fecha = eventEntity.Fecha.ToString("yyyy-MM-dd"),
            Hora = eventEntity.Hora.ToString(@"hh\:mm"),
            Aforo = eventEntity.Aforo,
            CostoAdicional = eventEntity.CostoAdicional,
            AtraccionesIncluidas = eventEntity.Atracciones?.Select(a => a.Nombre).ToList() ?? []
        };
    }
}