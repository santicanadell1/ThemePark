using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Moq;
using ThemePark.IBusinessLogic;
using ThemePark.Models.DateTime;
using ThemeParkApi.Controllers;
using ThemeParkApi.Filters;

namespace ThemePark.TestAPI;

[TestClass]
public class DateTimeControllerTests
{
    private Mock<IDateTimeBusinessLogic> _mockDateTimeBusinessLogic = null!;
    private DateTimeController _controller = null!;
    private ExceptionFilter _exceptionFilter = null!;
    private ExceptionContext _exceptionContext = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockDateTimeBusinessLogic = new Mock<IDateTimeBusinessLogic>(MockBehavior.Strict);
        _controller = new DateTimeController(_mockDateTimeBusinessLogic.Object);
        _exceptionFilter = new ExceptionFilter();
    }

    private void SetupExceptionContext(Exception exception)
    {
        _exceptionContext = new ExceptionContext(
            new ActionContext(
                new Mock<HttpContext>().Object,
                new RouteData(),
                new ActionDescriptor()),
            [])
        {
            Exception = exception
        };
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
        var request = new DateTimeRequest { FechaHora = newDateTime };
        _mockDateTimeBusinessLogic.Setup(x => x.SetCurrentDateTime(newDateTime))
            .Returns(newDateTime);

        var result = _controller.PostDateTime(request);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        _mockDateTimeBusinessLogic.Verify(x => x.SetCurrentDateTime(newDateTime), Times.Once);
    }

    [TestMethod]
    public void PostDateTime_ShouldReturn400BadRequest_WhenInvalidDateTimeProvided()
    {
        var exception = new ArgumentException("Invalid date format");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.BadRequest, response.StatusCode);
        Assert.AreEqual("BadRequest", GetInnerCode(response.Value!));
        Assert.AreEqual("Invalid argument provided", GetMessage(response.Value!));
    }

    [TestMethod]
    public void PostDateTime_ShouldReturn422UnprocessableEntity_WhenIncorrectFormatProvided()
    {
        var exception = new FormatException("Invalid datetime format");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.AreEqual("UnprocessableEntity", GetInnerCode(response.Value!));
        Assert.AreEqual("Invalid format provided", GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn500InternalServerError_WhenUnknownExceptionOccurs()
    {
        var exception = new InvalidOperationException("Unknown error");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.AreEqual("InternalError", GetInnerCode(response.Value!));
        Assert.AreEqual("There was an error when processing the request", GetMessage(response.Value!));
    }

    private string GetInnerCode(object value)
    {
        return value.GetType().GetProperty("InnerCode")?.GetValue(value)?.ToString() ?? string.Empty;
    }

    private string GetMessage(object value)
    {
        return value.GetType().GetProperty("Message")?.GetValue(value)?.ToString() ?? string.Empty;
    }
}
