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
    private Mock<IRewardExchangeRepository> _mockRewardExchangeRepository = null!;
    private Mock<IUserRepository> _mockUserRepository = null!;
    private Mock<ISessionRepository> _mockSessionRepository = null!;
    private IRewardsBusinessLogic _rewardsBusinessLogic = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockRewardRepository = new Mock<IRewardRepository>(MockBehavior.Strict);
        _mockRewardExchangeRepository = new Mock<IRewardExchangeRepository>(MockBehavior.Strict);
        _mockUserRepository = new Mock<IUserRepository>(MockBehavior.Strict);
        _mockSessionRepository = new Mock<ISessionRepository>(MockBehavior.Strict);

        _rewardsBusinessLogic = new RewardsBusinessLogic(
            _mockRewardRepository.Object,
            _mockRewardExchangeRepository.Object,
            _mockUserRepository.Object,
            _mockSessionRepository.Object);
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
}
