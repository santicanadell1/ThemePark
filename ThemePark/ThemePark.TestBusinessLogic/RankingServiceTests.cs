using Moq;
using ThemePark.BusinessLogic;
using ThemePark.Entities;
using ThemePark.Enums;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.TestBusinessLogic;

[TestClass]
public class RankingServiceTests
{
    private Mock<IVisitRepository> _mockVisitRepository = null!;
    private Mock<IScoringStrategyRepository> _mockScoringRepository = null!;
    private Mock<IUserRepository> _mockUserRepository = null!;
    private Mock<IDateTimeRepository> _mockDateTimeRepository = null!;
    private Mock<IScoringAlgorithmFactory> _mockAlgorithmFactory = null!;
    private Mock<IUserRankingRepository> _mockUserRankingRepository = null!;
    private IRankingService _rankingService = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockVisitRepository = new Mock<IVisitRepository>(MockBehavior.Strict);
        _mockScoringRepository = new Mock<IScoringStrategyRepository>(MockBehavior.Strict);
        _mockUserRepository = new Mock<IUserRepository>(MockBehavior.Strict);
        _mockDateTimeRepository = new Mock<IDateTimeRepository>(MockBehavior.Strict);
        _mockAlgorithmFactory = new Mock<IScoringAlgorithmFactory>(MockBehavior.Strict);
        _mockUserRankingRepository = new Mock<IUserRankingRepository>(MockBehavior.Strict);
        _rankingService = new RankingService(_mockVisitRepository.Object, _mockScoringRepository.Object, _mockUserRepository.Object, _mockDateTimeRepository.Object, _mockAlgorithmFactory.Object, _mockUserRankingRepository.Object);
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _mockVisitRepository.VerifyAll();
        _mockScoringRepository.VerifyAll();
        _mockUserRepository.VerifyAll();
        _mockDateTimeRepository.VerifyAll();
        _mockAlgorithmFactory.VerifyAll();
        _mockUserRankingRepository.VerifyAll();
    }

    [TestMethod]
    public void GetDailyRanking_ShouldReturnCorrectResultAndCount_WhenVisitsExistForToday()
    {
        var today = DateTime.Today;
        var user1 = new User { Id = Guid.NewGuid(), Nombre = "Juan", Apellido = "Pérez", Email = "juan@email.com" };
        var user2 = new User { Id = Guid.NewGuid(), Nombre = "María", Apellido = "López", Email = "maria@email.com" };

        var visits = new List<Visit>
        {
            new Visit(user1.Id, "Montaña Rusa", today.AddHours(10)),
            new Visit(user2.Id, "Carrusel", today.AddHours(11)),
            new Visit(user1.Id, "Simulador", today.AddHours(12))
        };

        var configuracion = new ConfiguracionPorAtraccion(new Dictionary<string, int> { ["default"] = 10 });
        var activeStrategy = new Entities.ScoringStrategy("Puntuación Por Atracción", TipoEstrategia.PuntuacionPorAtraccion, "Descripción", configuracion);
        var mockAlgorithm = new Mock<IScoringAlgorithm>(MockBehavior.Strict);

        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(today);
        _mockUserRankingRepository.Setup(x => x.GetByDate(today.Date)).Returns([]);
        _mockVisitRepository.Setup(x => x.GetVisitsByDate(today.Date)).Returns(visits);
        _mockScoringRepository.Setup(x => x.GetActiveStrategy()).Returns(activeStrategy);
        _mockAlgorithmFactory.Setup(x => x.CreateAlgorithm(TipoEstrategia.PuntuacionPorAtraccion)).Returns(mockAlgorithm.Object);

        mockAlgorithm.Setup(x => x.CalculatePoints(It.IsAny<Visit>(), It.IsAny<Configuracion>(), It.IsAny<List<Visit>>())).Returns(10);

        _mockUserRepository.Setup(x => x.GetById(user1.Id)).Returns(user1);
        _mockUserRepository.Setup(x => x.GetById(user2.Id)).Returns(user2);
        _mockUserRankingRepository.Setup(x => x.Save(It.IsAny<UserRanking>())).Returns((UserRanking ur) => ur);

        var result = _rankingService.GetDailyRanking();

        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(1, result[0].Posicion);
    }

    [TestMethod]
    public void GetDailyRanking_ShouldReturnFirstUserCorrectly_WhenVisitsExistForToday()
    {
        var today = DateTime.Today;
        var user1 = new User { Id = Guid.NewGuid(), Nombre = "Juan", Apellido = "Pérez", Email = "juan@email.com" };
        var user2 = new User { Id = Guid.NewGuid(), Nombre = "María", Apellido = "López", Email = "maria@email.com" };

        var visits = new List<Visit>
        {
            new Visit(user1.Id, "Montaña Rusa", today.AddHours(10)),
            new Visit(user2.Id, "Carrusel", today.AddHours(11)),
            new Visit(user1.Id, "Simulador", today.AddHours(12))
        };

        var configuracion = new ConfiguracionPorAtraccion(new Dictionary<string, int> { ["default"] = 10 });
        var activeStrategy = new Entities.ScoringStrategy("Puntuación Por Atracción", TipoEstrategia.PuntuacionPorAtraccion, "Descripción", configuracion);
        var mockAlgorithm = new Mock<IScoringAlgorithm>(MockBehavior.Strict);

        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(today);
        _mockUserRankingRepository.Setup(x => x.GetByDate(today.Date)).Returns([]);
        _mockVisitRepository.Setup(x => x.GetVisitsByDate(today.Date)).Returns(visits);
        _mockScoringRepository.Setup(x => x.GetActiveStrategy()).Returns(activeStrategy);
        _mockAlgorithmFactory.Setup(x => x.CreateAlgorithm(TipoEstrategia.PuntuacionPorAtraccion)).Returns(mockAlgorithm.Object);

        mockAlgorithm.Setup(x => x.CalculatePoints(It.IsAny<Visit>(), It.IsAny<Configuracion>(), It.IsAny<List<Visit>>())).Returns(10);

        _mockUserRepository.Setup(x => x.GetById(user1.Id)).Returns(user1);
        _mockUserRepository.Setup(x => x.GetById(user2.Id)).Returns(user2);
        _mockUserRankingRepository.Setup(x => x.Save(It.IsAny<UserRanking>())).Returns((UserRanking ur) => ur);

        var result = _rankingService.GetDailyRanking();

        Assert.AreEqual("Juan", result[0].Usuario.Nombre);
        Assert.AreEqual(20, result[0].Puntos);
    }

    [TestMethod]
    public void GetDailyRanking_ShouldReturnSecondUserCorrectly_WhenVisitsExistForToday()
    {
        var today = DateTime.Today;
        var user1 = new User { Id = Guid.NewGuid(), Nombre = "Juan", Apellido = "Pérez", Email = "juan@email.com" };
        var user2 = new User { Id = Guid.NewGuid(), Nombre = "María", Apellido = "López", Email = "maria@email.com" };

        var visits = new List<Visit>
        {
            new Visit(user1.Id, "Montaña Rusa", today.AddHours(10)),
            new Visit(user2.Id, "Carrusel", today.AddHours(11)),
            new Visit(user1.Id, "Simulador", today.AddHours(12))
        };

        var configuracion = new ConfiguracionPorAtraccion(new Dictionary<string, int> { ["default"] = 10 });
        var activeStrategy = new Entities.ScoringStrategy("Puntuación Por Atracción", TipoEstrategia.PuntuacionPorAtraccion, "Descripción", configuracion);
        var mockAlgorithm = new Mock<IScoringAlgorithm>(MockBehavior.Strict);

        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(today);
        _mockUserRankingRepository.Setup(x => x.GetByDate(today.Date)).Returns([]);
        _mockVisitRepository.Setup(x => x.GetVisitsByDate(today.Date)).Returns(visits);
        _mockScoringRepository.Setup(x => x.GetActiveStrategy()).Returns(activeStrategy);
        _mockAlgorithmFactory.Setup(x => x.CreateAlgorithm(TipoEstrategia.PuntuacionPorAtraccion)).Returns(mockAlgorithm.Object);

        mockAlgorithm.Setup(x => x.CalculatePoints(It.IsAny<Visit>(), It.IsAny<Configuracion>(), It.IsAny<List<Visit>>())).Returns(10);

        _mockUserRepository.Setup(x => x.GetById(user1.Id)).Returns(user1);
        _mockUserRepository.Setup(x => x.GetById(user2.Id)).Returns(user2);
        _mockUserRankingRepository.Setup(x => x.Save(It.IsAny<UserRanking>())).Returns((UserRanking ur) => ur);

        var result = _rankingService.GetDailyRanking();

        Assert.AreEqual(2, result[1].Posicion);
        Assert.AreEqual("María", result[1].Usuario.Nombre);
        Assert.AreEqual(10, result[1].Puntos);
    }

    [TestMethod]
    public void GetDailyRanking_ShouldReturnExistingRanking_WhenRankingAlreadyCalculated()
    {
        var today = DateTime.Today;
        var user1 = new User { Id = Guid.NewGuid(), Nombre = "Juan", Apellido = "Pérez", Email = "juan@email.com" };
        var existingRanking = new List<UserRanking>
        {
            new UserRanking(1, user1, 100, today.Date)
        };

        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(today);
        _mockUserRankingRepository.Setup(x => x.GetByDate(today.Date)).Returns(existingRanking);

        var result = _rankingService.GetDailyRanking();

        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(100, result[0].Puntos);
    }

    [TestMethod]
    public void GetDailyRanking_ShouldReturnEmptyList_WhenNoActiveScoringStrategy()
    {
        var today = DateTime.Today;

        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(today);
        _mockUserRankingRepository.Setup(x => x.GetByDate(today.Date)).Returns([]);
        _mockVisitRepository.Setup(x => x.GetVisitsByDate(today.Date)).Returns([]);
        _mockScoringRepository.Setup(x => x.GetActiveStrategy()).Returns((Entities.ScoringStrategy?)null);

        var result = _rankingService.GetDailyRanking();

        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public void GetDailyRanking_ShouldUseCurrentDateTime_WhenRepositoryReturnsNull()
    {
        var user1 = new User { Id = Guid.NewGuid(), Nombre = "Juan", Apellido = "Pérez", Email = "juan@email.com" };
        var visits = new List<Visit>
        {
            new Visit(user1.Id, "Montaña Rusa", DateTime.Now)
        };
        var configuracion = new ConfiguracionPorAtraccion(new Dictionary<string, int> { ["default"] = 10 });
        var activeStrategy = new Entities.ScoringStrategy("Puntuación Por Atracción", TipoEstrategia.PuntuacionPorAtraccion, "Descripción", configuracion);
        var mockAlgorithm = new Mock<IScoringAlgorithm>(MockBehavior.Strict);

        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns((DateTime?)null);
        _mockUserRankingRepository.Setup(x => x.GetByDate(It.IsAny<DateTime>())).Returns([]);
        _mockVisitRepository.Setup(x => x.GetVisitsByDate(It.IsAny<DateTime>())).Returns(visits);
        _mockScoringRepository.Setup(x => x.GetActiveStrategy()).Returns(activeStrategy);
        _mockAlgorithmFactory.Setup(x => x.CreateAlgorithm(TipoEstrategia.PuntuacionPorAtraccion)).Returns(mockAlgorithm.Object);
        mockAlgorithm.Setup(x => x.CalculatePoints(It.IsAny<Visit>(), It.IsAny<Configuracion>(), It.IsAny<List<Visit>>())).Returns(10);
        _mockUserRepository.Setup(x => x.GetById(user1.Id)).Returns(user1);
        _mockUserRankingRepository.Setup(x => x.Save(It.IsAny<UserRanking>())).Returns((UserRanking ur) => ur);

        var result = _rankingService.GetDailyRanking();

        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.Count);
    }
}
