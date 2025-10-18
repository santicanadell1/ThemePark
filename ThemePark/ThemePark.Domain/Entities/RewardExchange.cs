namespace ThemePark.Entities;

public class RewardExchange
{
    public int Id { get; private set; }
    public int RewardId { get; private set; }
    public Guid UserId { get; private set; }
    public int PuntosDescontados { get; private set; }
    public int PuntosRestantesUsuario { get; private set; }
    public DateTime FechaCanje { get; private set; }
    public string Estado { get; private set; }

    public RewardExchange(int rewardId, Guid userId, int puntosDescontados, int puntosRestantesUsuario)
    {
        RewardId = rewardId;
        UserId = userId;
        PuntosDescontados = puntosDescontados;
        PuntosRestantesUsuario = puntosRestantesUsuario;
        Estado = "Confirmado";
        FechaCanje = DateTime.Now;
    }
}
