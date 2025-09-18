namespace ThemePark.Models;

public class DateTimePostResponse
{
    public string FechaHora { get; set; }
    public string Mensaje { get; set; }

    public DateTimePostResponse(string fechaHora, string mensaje)
    {
        FechaHora = fechaHora;
        Mensaje = mensaje;
    }
}