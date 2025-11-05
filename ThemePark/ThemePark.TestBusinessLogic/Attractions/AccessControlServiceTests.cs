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

    [TestMethod]
    [ExpectedException(typeof(UserAlreadyInAttractionException))]
    public void ValidateTicketAndRegisterAccess_ShouldThrowException_WhenUserHasActiveVisitInAnotherAttraction()
    {
        var attractionName = "Montaña Rusa";
        var otherAttractionName = "Carrusel";
        var userId = Guid.NewGuid();
        var qrCode = Guid.NewGuid();

        var attraction = new AttractionEntity(attractionName, TipoAtraccion.MontañaRusa, 10, 100, "Test", DateTime.Now, 100);
        var otherAttraction = new AttractionEntity(otherAttractionName, TipoAtraccion.Simulador, 5, 50, "Test", DateTime.Now, 50);
        var user = new ThemePark.Entities.User
        {
            Id = userId,
            CodigoIdentificacion = "USER123",
            Nombre = "Test",
            Apellido = "User",
            Email = "test@test.com",
            Contraseña = "pass",
            FechaNacimiento = DateTime.Now.AddYears(-20)
        };
        var ticket = new ThemePark.Entities.Tickets.GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoQR = qrCode,
            CodigoIdentificacionUsuario = "USER123",
            FechaVisita = DateTime.Now.Date,
            FechaCompra = DateTime.Now.AddDays(-1)
        };
        var activeVisitInOtherAttraction = new ThemePark.Entities.Visit(userId, otherAttraction, DateTime.Now.AddHours(-1));

        _mockAttractionRepo.Setup(r => r.ExistsByName(attractionName)).Returns(true);
        _mockAttractionRepo.Setup(r => r.GetByName(attractionName)).Returns(attraction);
        _mockTicketsRepo.Setup(r => r.GetByQRCode(qrCode)).Returns(ticket);
        _mockUserRepo.Setup(r => r.GetByCodigoIdentificacion("USER123")).Returns(user);
        _mockDateTimeRepo.Setup(r => r.GetCurrentDateTime()).Returns(DateTime.Now);
        _mockVisitRepo.Setup(r => r.GetActiveVisitByUserAndAttraction(userId, attractionName)).Returns((ThemePark.Entities.Visit?)null);
        _mockVisitRepo.Setup(r => r.GetActiveVisitByUser(userId)).Returns(activeVisitInOtherAttraction);

        _service.ValidateTicketAndRegisterAccess(attractionName, "QR", qrCode.ToString());
    }
}
