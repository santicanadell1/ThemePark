using Microsoft.AspNetCore.Mvc;
using Moq;
using ThemePark.IBusinessLogic;
using ThemeParkApi.Controllers;
using ThemeParkApi.Filters;

namespace ThemePark.TestAPI;

[TestClass]
public class DateTimeControllerTests
{
    private Mock<IDateTimeBusinessLogic> _mockDateTimeBusinessLogic = null!;
    private DateTimeController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockDateTimeBusinessLogic = new Mock<IDateTimeBusinessLogic>(MockBehavior.Strict);
        _controller = new DateTimeController(_mockDateTimeBusinessLogic.Object);
    }

    [TestMethod]
    public void GetDateTime_ShouldReturnCurrentDateTime_WhenCalledForFirstTime()
    {
        var expectedDateTime = "2025-09-17T14:30";
        _mockDateTimeBusinessLogic.Setup(x => x.GetCurrentDateTime())
            .Returns(expectedDateTime);

        var result = _controller.GetDateTime();

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        _mockDateTimeBusinessLogic.Verify(x => x.GetCurrentDateTime(), Times.Once);
    }

    [TestMethod]
    public void PostDateTime_ShouldUpdateDateTime_WhenValidDateTimeProvided()
    {
        var newDateTime = "2025-09-17T15:45";
        var request = new { fechaHora = newDateTime };
        _mockDateTimeBusinessLogic.Setup(x => x.SetCurrentDateTime(request))
            .Returns(newDateTime);

        var result = _controller.PostDateTime(request);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        _mockDateTimeBusinessLogic.Verify(x => x.SetCurrentDateTime(request), Times.Once);
    }

    [TestMethod]
    public void PostDateTime_ShouldThrowArgumentException_WhenInvalidDateTimeProvided()
    {
        var request = new { fechaHora = "invalid-date" };
        _mockDateTimeBusinessLogic.Setup(x => x.SetCurrentDateTime(request))
            .Throws(new ArgumentException("Invalid date format"));

        Assert.ThrowsException<ArgumentException>(() => _controller.PostDateTime(request));
        _mockDateTimeBusinessLogic.Verify(x => x.SetCurrentDateTime(request), Times.Once);
    }

    [TestMethod]
    public void PostDateTime_ShouldThrowFormatException_WhenIncorrectFormatProvided()
    {
        var request = new { fechaHora = "2025-13-45T25:70" };
        _mockDateTimeBusinessLogic.Setup(x => x.SetCurrentDateTime(request))
            .Throws(new FormatException("Invalid datetime format"));

        Assert.ThrowsException<FormatException>(() => _controller.PostDateTime(request));
        _mockDateTimeBusinessLogic.Verify(x => x.SetCurrentDateTime(request), Times.Once);
    }
}
