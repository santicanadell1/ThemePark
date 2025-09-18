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
        var customDateTime = new DateTime(2025, 9, 18, 15, 30, 0);
        var expectedString = "2025-09-18T15:30";
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime())
            .Returns(customDateTime);

        var result = _dateTimeBusinessLogic.GetCurrentDateTime();

        Assert.AreEqual(expectedString, result);
        _mockDateTimeRepository.Verify(x => x.GetCurrentDateTime(), Times.Once);
    }

    [TestMethod]
    public void SetCurrentDateTime_ShouldUpdateDateTime_WhenValidDateTimeProvided()
    {
        var newDateTime = "2025-09-18T15:30";
        var expectedDateTime = new DateTime(2025, 9, 18, 15, 30, 0);
        var request = new { fechaHora = newDateTime };
        _mockDateTimeRepository.Setup(x => x.SetCurrentDateTime(expectedDateTime));

        var result = _dateTimeBusinessLogic.SetCurrentDateTime(request);

        Assert.AreEqual(newDateTime, result);
        _mockDateTimeRepository.Verify(x => x.SetCurrentDateTime(expectedDateTime), Times.Once);
    }

    [TestMethod]
    public void SetCurrentDateTime_ShouldThrowFormatException_WhenInvalidDateTimeFormatProvided()
    {
        var invalidDateTime = "2025-13-45T25:70";
        var request = new { fechaHora = invalidDateTime };

        Assert.ThrowsException<FormatException>(() => _dateTimeBusinessLogic.SetCurrentDateTime(request));
    }
}
