using ThemePark.Entities;

namespace ThemePark.Models.Users;

public class PointHistoryResponseModel
{
    public string Fecha { get; set; } = string.Empty;
    public string Origen { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public int Puntos { get; set; }
    public string EstrategiaPuntaje { get; set; } = string.Empty;

    public static PointHistoryResponseModel FromDynamic(Visit visit)
    {
        return new PointHistoryResponseModel
        {
            Fecha = visit.EntryTime.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ"),
            Origen = visit.AttractionName,
            Tipo = "Ganancia",
            Puntos = visit.Points,
            EstrategiaPuntaje = "Por Tiempo"
        };
    }
}
