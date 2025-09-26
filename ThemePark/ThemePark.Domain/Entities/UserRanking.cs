namespace ThemePark.Entities;

public class UserRanking
{
    public int Posicion { get; set; }
    public User Usuario { get; set; } = null!;
    public int Puntos { get; set; }

    public UserRanking()
    {
    }

    public UserRanking(int posicion, User usuario, int puntos)
    {
        Posicion = posicion;
        Usuario = usuario;
        Puntos = puntos;
    }
}