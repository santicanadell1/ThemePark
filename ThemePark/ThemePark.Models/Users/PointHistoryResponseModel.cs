namespace ThemePark.Models.Users;

public class PointHistoryResponseModel
{
    public string Fecha { get; set; } = string.Empty;
    public string Origen { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public int Puntos { get; set; }
    public string EstrategiaPuntaje { get; set; } = string.Empty;
}
