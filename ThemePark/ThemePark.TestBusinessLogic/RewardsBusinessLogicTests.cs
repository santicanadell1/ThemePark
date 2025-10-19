using Moq;
using ThemePark.BusinessLogic;
using ThemePark.Entities;
using ThemePark.Enums;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.TestBusinessLogic;

[TestClass]
public class RewardsBusinessLogicTests
{
    private Mock<IRewardRepository> _mockRewardRepository = null!;
    private IRewardsBusinessLogic _rewardsBusinessLogic = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockRewardRepository = new Mock<IRewardRepository>(MockBehavior.Strict);

        _rewardsBusinessLogic = new RewardsBusinessLogic(_mockRewardRepository.Object);
    }

    [TestMethod]
    public void CreateReward_ShouldCreateAndSaveReward_WhenValidDataProvided()
    {
        var nombre = "Entrada VIP";
        var descripcion = "Acceso prioritario a todas las atracciones";
        var costoPuntos = 500;
        var cantidadDisponible = 10;
        int? nivelMembresiaRequerido = (int)NivelMembresia.Premium;

        _mockRewardRepository.Setup(x => x.ExistsByName(nombre)).Returns(false);
        _mockRewardRepository.Setup(x => x.Save(It.IsAny<Reward>()));

        var result = _rewardsBusinessLogic.CreateReward(nombre, descripcion, costoPuntos, cantidadDisponible, nivelMembresiaRequerido);

        _mockRewardRepository.Verify(x => x.Save(It.Is<Reward>(r =>
            r.Nombre == nombre &&
            r.Descripcion == descripcion &&
            r.CostoPuntos == costoPuntos &&
            r.CantidadDisponible == cantidadDisponible &&
            r.NivelMembresiaRequerido == (NivelMembresia)nivelMembresiaRequerido)), Times.Once);
    }

    [TestMethod]
    public void DeleteReward_ShouldDeleteReward_WhenIdExists()
    {
        var rewardId = 1;
        var existingReward = new Reward("Entrada VIP", "Descripción", 500, 10, null);

        _mockRewardRepository.Setup(x => x.GetById(rewardId)).Returns(existingReward);
        _mockRewardRepository.Setup(x => x.Delete(rewardId));

        _rewardsBusinessLogic.DeleteReward(rewardId);

        _mockRewardRepository.Verify(x => x.Delete(rewardId), Times.Once);
    }

    [TestMethod]
    public void GetAllRewards_ShouldReturnAllRewards_WhenCalled()
    {
        var rewards = new List<Reward>
        {
            new Reward("Entrada VIP", "Descripción 1", 500, 10, null),
            new Reward("Descuento Combo", "Descripción 2", 300, 20, NivelMembresia.Premium)
        };

        _mockRewardRepository.Setup(x => x.GetAll()).Returns(rewards);

        var result = _rewardsBusinessLogic.GetAllRewards();

        Assert.IsInstanceOfType(result, typeof(List<Reward>));
        _mockRewardRepository.Verify(x => x.GetAll(), Times.Once);
    }

    [TestMethod]
    public void GetRewardById_ShouldReturnReward_WhenIdExists()
    {
        var rewardId = 1;
        var reward = new Reward("Entrada VIP", "Descripción", 500, 10, null);

        _mockRewardRepository.Setup(x => x.GetById(rewardId)).Returns(reward);

        var result = _rewardsBusinessLogic.GetRewardById(rewardId);

        Assert.IsInstanceOfType(result, typeof(Reward));
        _mockRewardRepository.Verify(x => x.GetById(rewardId), Times.Once);
    }

    [TestMethod]
    public void UpdateReward_ShouldUpdateAndSaveReward_WhenValidDataProvided()
    {
        var rewardId = 1;
        var reward = new Reward("Entrada VIP", "Descripción original", 500, 10, NivelMembresia.Premium);
        var nuevaDescripcion = "Nueva descripción";
        int? nuevoCosto = 600;
        int? nuevaCantidad = 20;
        int? nuevoNivel = (int)NivelMembresia.VIP;

        _mockRewardRepository.Setup(x => x.GetById(rewardId)).Returns(reward);
        _mockRewardRepository.Setup(x => x.Save(reward));

        var result = _rewardsBusinessLogic.UpdateReward(rewardId, nuevaDescripcion, nuevoCosto, nuevaCantidad, nuevoNivel);

        _mockRewardRepository.Verify(x => x.Save(reward), Times.Once);
        Assert.IsInstanceOfType(result, typeof(Reward));
    }
}
