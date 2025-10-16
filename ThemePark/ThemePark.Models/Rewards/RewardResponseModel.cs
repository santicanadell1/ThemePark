namespace ThemePark.Models.Rewards;

public class RewardResponseModel
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int CostoPuntos { get; set; }
    public int CantidadDisponible { get; set; }
    public string NivelMembresiaRequerido { get; set; } = string.Empty;

    public static RewardResponseModel FromReward(object reward)
    {
        dynamic r = reward;
        return new RewardResponseModel
        {
            Id = r.Id,
            Nombre = r.Nombre,
            Descripcion = r.Descripcion,
            CostoPuntos = r.CostoPuntos,
            CantidadDisponible = r.CantidadDisponible,
            NivelMembresiaRequerido = r.NivelMembresiaRequerido.ToString()
        };
    }
}
