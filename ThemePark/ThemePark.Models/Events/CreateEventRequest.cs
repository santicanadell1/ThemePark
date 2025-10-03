using System.Text.Json.Serialization;
using ThemePark.Exceptions;

namespace ThemePark.Models.Events;

public class CreateEventRequest
{
    public string Nombre { get; set; } = string.Empty;
    public System.DateTime Fecha { get; set; }

    private string _horaString = string.Empty;

    [JsonPropertyName("hora")]
    public string HoraString
    {
        get => _horaString;
        set
        {
            _horaString = value;
            if (!string.IsNullOrEmpty(value))
            {
                if (!System.TimeSpan.TryParse(value, out var timeSpan))
                {
                    throw new InvalidTimeFormatException(value);
                }

                Hora = timeSpan;
            }
        }
    }

    [JsonIgnore]
    public System.TimeSpan Hora { get; set; }

    public int Aforo { get; set; }
    public decimal CostoAdicional { get; set; }
    public List<string> AtraccionesIncluidas { get; set; } = [];
}
