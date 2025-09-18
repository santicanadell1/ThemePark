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
    public void GetCurrentDateTime_ShouldReturnSystemDateTime_WhenNoCustomDateTimeSet()
    {
        var expectedDateTime = DateTime.Now.ToString("yyyy-MM-ddTHH:mm");
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime())
            .Returns(expectedDateTime);

        var result = _dateTimeBusinessLogic.GetCurrentDateTime();

        Assert.AreEqual(expectedDateTime, result);
        _mockDateTimeRepository.Verify(x => x.GetCurrentDateTime(), Times.Once);
    }
}
