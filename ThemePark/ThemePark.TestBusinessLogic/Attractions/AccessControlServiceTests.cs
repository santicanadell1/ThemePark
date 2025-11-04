using Moq;
using ThemePark.BusinessLogic.Attractions;
using ThemePark.Enums;
using ThemePark.IBusinessLogic;
using ThemePark.IBusinessLogic.Exceptions;
using ThemePark.IDataAccess;
using ThemePark.IDataAccess.Exceptions;
using AttractionEntity = ThemePark.Entities.Attraction;

namespace ThemePark.TestBusinessLogic.Attractions;

[TestClass]
public class AccessControlServiceTests
{
    private Mock<IAttractionRepository> _mockAttractionRepo = null!;
    private Mock<IDateTimeRepository> _mockDateTimeRepo = null!;
    private Mock<IUserRepository> _mockUserRepo = null!;
    private Mock<IVisitRepository> _mockVisitRepo = null!;
    private Mock<ITicketsRepository> _mockTicketsRepo = null!;
    private Mock<IEventRepository> _mockEventRepo = null!;
    private Mock<IScoringStrategyService> _mockScoringStrategyService = null!;
    private Mock<IScoringAlgorithmFactory> _mockAlgorithmFactory = null!;
    private AccessControlService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockAttractionRepo = new Mock<IAttractionRepository>();
        _mockDateTimeRepo = new Mock<IDateTimeRepository>();
        _mockUserRepo = new Mock<IUserRepository>();
        _mockVisitRepo = new Mock<IVisitRepository>();
        _mockTicketsRepo = new Mock<ITicketsRepository>();
        _mockEventRepo = new Mock<IEventRepository>();
        _mockScoringStrategyService = new Mock<IScoringStrategyService>();
        _mockAlgorithmFactory = new Mock<IScoringAlgorithmFactory>();

        _service = new AccessControlService(
            _mockAttractionRepo.Object,
            _mockDateTimeRepo.Object,
            _mockUserRepo.Object,
            _mockVisitRepo.Object,
            _mockTicketsRepo.Object,
            _mockEventRepo.Object,
            _mockScoringStrategyService.Object,
            _mockAlgorithmFactory.Object);
    }

    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void ValidateTicketAndRegisterAccess_WhenInvalidEntryType_ShouldThrowException()
    {
        var attraction = new AttractionEntity("Test", TipoAtraccion.MontañaRusa, 10, 100, "Test", DateTime.Now, 100);
        _mockAttractionRepo.Setup(r => r.ExistsByName("Test")).Returns(true);
        _mockAttractionRepo.Setup(r => r.GetByName("Test")).Returns(attraction);

        _service.ValidateTicketAndRegisterAccess("Test", "INVALID", "123");
    }

    [TestMethod]
    [ExpectedException(typeof(AttractionNotFoundException))]
    public void RegisterExit_WhenAttractionNotFound_ShouldThrowException()
    {
        _mockAttractionRepo.Setup(r => r.ExistsByName("NonExistent")).Returns(false);

        _service.RegisterExit("NonExistent", "NFC", "123");
    }

    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void RegisterExit_WhenInvalidQRCode_ShouldThrowException()
    {
        var attraction = new AttractionEntity("Test", TipoAtraccion.MontañaRusa, 10, 100, "Test", DateTime.Now, 100);
        _mockAttractionRepo.Setup(r => r.ExistsByName("Test")).Returns(true);
        _mockAttractionRepo.Setup(r => r.GetByName("Test")).Returns(attraction);

        _service.RegisterExit("Test", "QR", "invalid-guid");
    }

    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void RegisterExit_WhenInvalidEntryType_ShouldThrowException()
    {
        var attraction = new AttractionEntity("Test", TipoAtraccion.MontañaRusa, 10, 100, "Test", DateTime.Now, 100);
        _mockAttractionRepo.Setup(r => r.ExistsByName("Test")).Returns(true);
        _mockAttractionRepo.Setup(r => r.GetByName("Test")).Returns(attraction);

        _service.RegisterExit("Test", "INVALID", "123");
    }
}
