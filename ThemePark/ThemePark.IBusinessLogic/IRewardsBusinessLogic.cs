namespace ThemePark.IBusinessLogic;

public interface IRewardsBusinessLogic
{
    object CreateReward(string nombre, string descripcion, int costoPuntos, int cantidadDisponible, int? nivelMembresiaRequerido);
    void DeleteReward(int id);
    object GetAllRewards();
    object GetRewardById(int id);
    object UpdateReward(int id, string? descripcion, int? costoPuntos, int? cantidadDisponible, int? nivelMembresiaRequerido);
    object GetAvailableRewardsForUser();
    object ExchangeReward(int id);
    object GetUserExchanges();
}
