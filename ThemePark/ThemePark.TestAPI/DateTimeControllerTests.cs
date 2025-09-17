using Microsoft.AspNetCore.Mvc;
using Moq;
using ThemePark.IBusinessLogic;
using ThemeParkApi.Controllers;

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
        _mockDateTimeBusinessLogic.Setup(x => x.SetCurrentDateTime(newDateTime))
            .Returns(newDateTime);

        var result = _controller.PostDateTime(new { fechaHora = newDateTime });

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        _mockDateTimeBusinessLogic.Verify(x => x.SetCurrentDateTime(newDateTime), Times.Once);
    }
}