using System;

namespace ThemePark.Models.Events;

public class CreateEventRequest
{
    public string Nombre { get; set; } = string.Empty;
    public System.DateTime Fecha { get; set; }
    public System.TimeSpan Hora { get; set; }
    public int Aforo { get; set; }
    public decimal CostoAdicional { get; set; }
    public List<string> AtraccionesIncluidas { get; set; } = new();
}