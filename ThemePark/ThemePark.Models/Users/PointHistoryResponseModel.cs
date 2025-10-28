namespace ThemePark.Models.Users;

public class PointHistoryResponseModel
{
    public string Fecha { get; set; } = string.Empty;
    public string Origen { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public int Puntos { get; set; }
    public string EstrategiaPuntaje { get; set; } = string.Empty;

    public static PointHistoryResponseModel FromDynamic(object item)
    {
        var type = item.GetType();
        return new PointHistoryResponseModel
        {
            Fecha = type.GetProperty("Fecha")?.GetValue(item)?.ToString() ?? string.Empty,
            Origen = type.GetProperty("Origen")?.GetValue(item)?.ToString() ?? string.Empty,
            Tipo = type.GetProperty("Tipo")?.GetValue(item)?.ToString() ?? string.Empty,
            Puntos = (int)(type.GetProperty("Puntos")?.GetValue(item) ?? 0),
            EstrategiaPuntaje = type.GetProperty("EstrategiaPuntaje")?.GetValue(item)?.ToString() ?? string.Empty
        };
    }
}
