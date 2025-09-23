namespace ThemePark.Models.Events;

public class CreateEventRequest
{
    public string Nombre { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public TimeSpan Hora { get; set; }
    public int Aforo { get; set; }
    public decimal CostoAdicional { get; set; }
    public List<string> AtraccionesIncluidas { get; set; } = new();
}