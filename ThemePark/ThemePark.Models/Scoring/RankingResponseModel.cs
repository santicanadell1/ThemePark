namespace ThemePark.Models.Scoring;

public class RankingResponseModel
{
    public int Posicion { get; set; }
    public UserRankingModel Usuario { get; set; } = new();
    public int Puntos { get; set; }
}

public class UserRankingModel
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
