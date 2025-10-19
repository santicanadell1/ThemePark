using ThemePark.Entities;
using ThemePark.Enums;
using ThemePark.Exceptions;
using ThemePark.IBusinessLogic;
using ThemePark.IBusinessLogic.Exceptions;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic;

public class RewardsBusinessLogic(
    IRewardRepository rewardRepository,
    IRewardExchangeRepository rewardExchangeRepository,
    IUserRepository userRepository,
    ISessionRepository sessionRepository) : IRewardsBusinessLogic
{
    private readonly IRewardRepository _rewardRepository = rewardRepository;
    private readonly IRewardExchangeRepository _rewardExchangeRepository = rewardExchangeRepository;
    private readonly IUserRepository _userRepository = userRepository;
    private readonly ISessionRepository _sessionRepository = sessionRepository;

    public object CreateReward(string nombre, string descripcion, int costoPuntos, int cantidadDisponible, int? nivelMembresiaRequerido)
    {
        if (_rewardRepository.ExistsByName(nombre))
        {
            throw BusinessLogicException.RewardAlreadyExists(nombre);
        }

        NivelMembresia? nivelMembresia = nivelMembresiaRequerido.HasValue
            ? (NivelMembresia)nivelMembresiaRequerido.Value
            : null;

        var reward = new Reward(nombre, descripcion, costoPuntos, cantidadDisponible, nivelMembresia);
        _rewardRepository.Save(reward);

        return reward;
    }

    public void DeleteReward(int id)
    {
        var reward = _rewardRepository.GetById(id);
        if (reward == null)
        {
            throw BusinessLogicException.RewardNotFound(id);
        }

        _rewardRepository.Delete(id);
    }

    public object GetAllRewards()
    {
        return _rewardRepository.GetAll();
    }

    public object GetRewardById(int id)
    {
        var reward = _rewardRepository.GetById(id);
        if (reward == null)
        {
            throw BusinessLogicException.RewardNotFound(id);
        }

        return reward;
    }

    public object UpdateReward(int id, string? descripcion, int? costoPuntos, int? cantidadDisponible, int? nivelMembresiaRequerido)
    {
        var reward = _rewardRepository.GetById(id);
        if (reward == null)
        {
            throw BusinessLogicException.RewardNotFound(id);
        }

        var descripcionFinal = descripcion ?? reward.Descripcion;
        var costoFinal = costoPuntos ?? reward.CostoPuntos;
        var cantidadFinal = cantidadDisponible ?? reward.CantidadDisponible;
        NivelMembresia? nivelFinal = nivelMembresiaRequerido.HasValue
            ? (NivelMembresia)nivelMembresiaRequerido.Value
            : reward.NivelMembresiaRequerido;

        reward.UpdateInfo(descripcionFinal, costoFinal, cantidadFinal, nivelFinal);
        _rewardRepository.Save(reward);

        return reward;
    }

    public object GetAvailableRewardsForUser()
    {
        throw new NotImplementedException();
    }

    public object ExchangeReward(int id)
    {
        throw new NotImplementedException();
    }

    public object GetUserExchanges()
    {
        var userId = _sessionRepository.GetCurrentUserId();
        return _rewardExchangeRepository.GetByUserId(userId);
    }
}
