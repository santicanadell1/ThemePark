namespace ThemePark.Models;

public class DateTimeResponse
{
    public string FechaHora { get; set; }

    public DateTimeResponse(string fechaHora)
    {
        FechaHora = fechaHora;
    }
}