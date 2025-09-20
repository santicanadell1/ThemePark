using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Moq;
using ThemePark.Exceptions;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Enums;
using ThemePark.Models.ScoringStrategy;
using ThemeParkApi.Controllers;
using ThemeParkApi.Filters;

namespace ThemePark.TestAPI.Controllers;

[TestClass]
public class ScoringStrategyControllerTest
{
    private Mock<IScoringStrategyService> _mockService = null!;
    private ScoringStrategyController _controller = null!;
    [TestInitialize]
    public void TestInitialize()
    {
        _mockService = new Mock<IScoringStrategyService>(MockBehavior.Strict);
        _controller = new ScoringStrategyController(_mockService.Object);
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _mockService.VerifyAll();
    }

    [TestMethod]
    public void GetStrategies_Should_Return_OkResult_With_All_Strategies()
    {
        var expectedStrategies = new List<ScoringStrategyDto>
        {
            new ScoringStrategyDto
            {
                Name = "PuntuacionPorAtraccion",
                Description = "Otorga puntos fijos por tipo de atracción",
                Active = true
            },
            new ScoringStrategyDto
            {
                Name = "PuntuacionCombo",
                Description = "Bonifica cadenas de atracciones diferentes",
                Active = false
            }
        };
        _mockService.Setup(x => x.GetAllStrategies())
            .Returns(expectedStrategies);
        var result = _controller.GetStrategies();
        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(expectedStrategies, okResult.Value);
    }

    [TestMethod]
    public void GetStrategy_Should_Return_OkResult_With_Specific_Strategy()
    {
        const string strategyName = "PuntuacionPorAtraccion";
        var expectedStrategy = new ScoringStrategyDto
        {
            Name = "PuntuacionPorAtraccion",
            Description = "Otorga puntos fijos por tipo de atracción",
            Active = true
        };
        _mockService.Setup(x => x.GetByName(strategyName))
                   .Returns(expectedStrategy);
        var result = _controller.GetStrategy(strategyName);
        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(expectedStrategy, okResult.Value);
    }

    [TestMethod]
    public void CreateStrategy_Should_Return_CreatedResult_With_New_Strategy()
    {
        var createDto = new CreateScoringStrategyDto
        {
            Name = "PuntuacionCombo",
            Description = "Bonifica cadenas de atracciones diferentes",
            Algorithm = TipoAlgoritmoDto.PuntuacionCombo,
            Configuration = "{\"multiplier\": 1.5, \"minChain\": 3}"
        };
        var expectedStrategy = new ScoringStrategyDto
        {
            Id = Guid.NewGuid(),
            Name = "PuntuacionCombo",
            Description = "Bonifica cadenas de atracciones diferentes",
            Active = false,
            Algorithm = TipoAlgoritmoDto.PuntuacionCombo,
            Configuration = "{\"multiplier\": 1.5, \"minChain\": 3}"
        };
        _mockService.Setup(x => x.Create(createDto))
                   .Returns(expectedStrategy);
        var result = _controller.CreateStrategy(createDto);
        Assert.IsInstanceOfType(result, typeof(CreatedAtActionResult));
        var createdResult = result as CreatedAtActionResult;
        Assert.IsNotNull(createdResult);
        Assert.AreEqual("GetStrategy", createdResult.ActionName);
        Assert.AreEqual(expectedStrategy.Name, createdResult.RouteValues!["nombre"]);
        Assert.AreEqual(expectedStrategy, createdResult.Value);
    }

    [TestMethod]
    public void ToggleActiveStrategy_Should_Return_OkResult_With_Updated_Strategy()
    {
        const string strategyName = "PuntuacionPorAtraccion";
        var expectedStrategy = new ScoringStrategyDto
        {
            Id = Guid.NewGuid(),
            Name = "PuntuacionPorAtraccion",
            Description = "Otorga puntos fijos por tipo de atracción",
            Active = true,
            Algorithm = TipoAlgoritmoDto.PuntuacionPorAtraccion,
            Configuration = "{\"montanaRusa\": 50, \"carrusel\": 20}"
        };
        _mockService.Setup(x => x.ToggleActive(strategyName))
                   .Returns(expectedStrategy);
        var result = _controller.ToggleActiveStrategy(strategyName);
        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(expectedStrategy, okResult.Value);
    }

    [TestMethod]
    public void UpdateStrategy_Should_Return_OkResult_With_Updated_Strategy()
    {
        const string strategyName = "PuntuacionCombo";
        var updateDto = new UpdateScoringStrategyDto
        {
            Description = "Nueva descripción actualizada",
            Algorithm = TipoAlgoritmoDto.PuntuacionCombo,
            Configuration = "{\"multiplier\": 2.0, \"minChain\": 2}"
        };
        var expectedStrategy = new ScoringStrategyDto
        {
            Id = Guid.NewGuid(),
            Name = "PuntuacionCombo",
            Description = "Nueva descripción actualizada",
            Active = false,
            Algorithm = TipoAlgoritmoDto.PuntuacionCombo,
            Configuration = "{\"multiplier\": 2.0, \"minChain\": 2}"
        };
        _mockService.Setup(x => x.Update(strategyName, updateDto))
                   .Returns(expectedStrategy);
        var result = _controller.UpdateStrategy(strategyName, updateDto);
        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(expectedStrategy, okResult.Value);
    }

    [TestMethod]
    public void DeleteStrategy_Should_Return_NoContentResult()
    {
        const string strategyName = "PuntuacionPorAtraccion";
        _mockService.Setup(x => x.Delete(strategyName));
        var result = _controller.DeleteStrategy(strategyName);
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
    }

    [TestMethod]
    public void ExceptionFilter_Should_Return_NotFound_When_KeyNotFoundException_Occurs()
    {
        var exception = new KeyNotFoundException("Strategy not found");
        var exceptionFilter = new ExceptionFilter();
        var exceptionContext = new ExceptionContext(
            new ActionContext(
                new Mock<HttpContext>().Object,
                new RouteData(),
                new ActionDescriptor()),
            [])
        {
            Exception = exception
        };

        exceptionFilter.OnException(exceptionContext);

        var response = exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual(404, response.StatusCode);
        Assert.AreEqual("NotFound", GetInnerCode(response.Value!));
        Assert.AreEqual("The requested resource was not found", GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_Should_Return_Conflict_When_InvalidOperationException_Occurs()
    {
        var exception = new InvalidOperationException("Cannot activate strategy, another is already active");
        var exceptionFilter = new ExceptionFilter();
        var exceptionContext = new ExceptionContext(
            new ActionContext(
                new Mock<HttpContext>().Object,
                new RouteData(),
                new ActionDescriptor()),
            [])
        {
            Exception = exception
        };

        exceptionFilter.OnException(exceptionContext);

        var response = exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual(409, response.StatusCode);
        Assert.AreEqual("Conflict", GetInnerCode(response.Value!));
        Assert.AreEqual("The operation conflicts with the current state", GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_Should_Return_Unauthorized_When_UnauthorizedAccessException_Occurs()
    {
        var exception = new UnauthorizedAccessException("Authentication token is required");
        var exceptionFilter = new ExceptionFilter();
        var exceptionContext = new ExceptionContext(
            new ActionContext(
                new Mock<HttpContext>().Object,
                new RouteData(),
                new ActionDescriptor()),
            [])
        {
            Exception = exception
        };

        exceptionFilter.OnException(exceptionContext);

        var response = exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual(401, response.StatusCode);
        Assert.AreEqual("Unauthorized", GetInnerCode(response.Value!));
        Assert.AreEqual("Authentication is required to access this resource", GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_Should_Return_Forbidden_When_ForbiddenException_Occurs()
    {
        var exception = new ForbiddenException("User does not have permission to perform this action");
        var exceptionFilter = new ExceptionFilter();
        var exceptionContext = new ExceptionContext(
            new ActionContext(
                new Mock<HttpContext>().Object,
                new RouteData(),
                new ActionDescriptor()),
            [])
        {
            Exception = exception
        };

        exceptionFilter.OnException(exceptionContext);

        var response = exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual(403, response.StatusCode);
        Assert.AreEqual("Forbidden", GetInnerCode(response.Value!));
        Assert.AreEqual("Access to this resource is forbidden", GetMessage(response.Value!));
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
