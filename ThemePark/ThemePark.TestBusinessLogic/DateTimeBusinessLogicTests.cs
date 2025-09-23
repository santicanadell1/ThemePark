using Moq;
using ThemePark.BusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.TestBusinessLogic;

[TestClass]
public class DateTimeBusinessLogicTests
{
    private Mock<IDateTimeRepository> _mockDateTimeRepository = null!;
    private DateTimeBusinessLogic _dateTimeBusinessLogic = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockDateTimeRepository = new Mock<IDateTimeRepository>(MockBehavior.Strict);

        // Configurar mock para la inicialización automática en el constructor
        // Simular que ya existe una fecha en la base de datos
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime())
            .Returns(new DateTime(2025, 9, 18, 15, 30, 0));

        _dateTimeBusinessLogic = new DateTimeBusinessLogic(_mockDateTimeRepository.Object);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _mockDateTimeRepository = null!;
        _dateTimeBusinessLogic = null!;
    }

    [TestMethod]
    public void GetCurrentDateTime_ShouldReturnFormattedDateTime_WhenCustomDateTimeSet()
    {
        var expectedString = "2025-09-18T15:30";

        var result = _dateTimeBusinessLogic.GetCurrentDateTime();

        Assert.AreEqual(expectedString, result);
        _mockDateTimeRepository.Verify(x => x.GetCurrentDateTime(), Times.AtLeastOnce);
    }

    [TestMethod]
    public void SetCurrentDateTime_ShouldUpdateDateTime_WhenValidDateTimeProvided()
    {
        var newDateTime = "2025-09-18T15:30";
        var expectedDateTime = new DateTime(2025, 9, 18, 15, 30, 0);
        _mockDateTimeRepository.Setup(x => x.SetCurrentDateTime(expectedDateTime));

        var result = _dateTimeBusinessLogic.SetCurrentDateTime(newDateTime);

        Assert.AreEqual(newDateTime, result);
        _mockDateTimeRepository.Verify(x => x.SetCurrentDateTime(expectedDateTime), Times.Once);
    }

    [TestMethod]
    public void SetCurrentDateTime_ShouldThrowFormatException_WhenInvalidDateTimeFormatProvided()
    {
        var invalidDateTime = "2025-13-45T25:70";

        Assert.ThrowsException<FormatException>(() => _dateTimeBusinessLogic.SetCurrentDateTime(invalidDateTime));
    }

    [TestMethod]
    public void Constructor_ShouldInitializeSystemDateTime_WhenNoDateTimeExistsInDatabase()
    {
        var mockRepository = new Mock<IDateTimeRepository>(MockBehavior.Strict);

        // Simular que no existe fecha en la base de datos (retorna null)
        mockRepository.Setup(x => x.GetCurrentDateTime()).Returns((DateTime?)null);
        mockRepository.Setup(x => x.SetCurrentDateTime(It.IsAny<DateTime>()));

        // El constructor debe inicializar automáticamente
        var businessLogic = new DateTimeBusinessLogic(mockRepository.Object);

        // Verificar que se llamó GetCurrentDateTime para verificar existencia
        mockRepository.Verify(x => x.GetCurrentDateTime(), Times.Once);

        // Verificar que se llamó SetCurrentDateTime para inicializar
        mockRepository.Verify(x => x.SetCurrentDateTime(It.IsAny<DateTime>()), Times.Once);
    }
}
