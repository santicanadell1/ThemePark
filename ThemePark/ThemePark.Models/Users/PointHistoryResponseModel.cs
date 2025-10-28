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
            Tipo = "Ganancia", // Las visitas siempre son ganancias de puntos
            Puntos = visit.Points,
            // TODO: Visit no guarda la estrategia usada. Considerar agregar ScoringStrategyId a Visit entity
            EstrategiaPuntaje = "Por Tiempo" // Valor por defecto, la estrategia real se usó al calcular Points
        };
    }
}
