namespace ThemePark.IBusinessLogic;

public interface IRewardsBusinessLogic
{
    object CreateReward(string nombre, string descripcion, int costoPuntos, int cantidadDisponible, int? nivelMembresiaRequerido);
    void DeleteReward(int id);
}
