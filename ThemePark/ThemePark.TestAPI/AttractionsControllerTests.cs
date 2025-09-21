using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Primitives;
using Moq;
using ThemePark.IBusinessLogic;
using ThemeParkApi.Controllers;
using ThemeParkApi.Filters;

namespace ThemePark.TestAPI;

[TestClass]
public class AttractionsControllerTests
{
    private Mock<IAttractionsBusinessLogic> _mockAttractionsBusinessLogic = null!;
    private AttractionsController _controller = null!;
    private ExceptionFilter _exceptionFilter = null!;
    private ExceptionContext _exceptionContext = null!;
    private AuthenticationFilter _authenticationFilter = null!;
    private Mock<HttpContext> _httpContextMock = null!;
    private AuthorizationFilterContext _authorizationContext = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockAttractionsBusinessLogic = new Mock<IAttractionsBusinessLogic>(MockBehavior.Strict);
        _controller = new AttractionsController(_mockAttractionsBusinessLogic.Object);
        _exceptionFilter = new ExceptionFilter();
        _authenticationFilter = new AuthenticationFilter();
        _httpContextMock = new Mock<HttpContext>(MockBehavior.Strict);
        _authorizationContext = new AuthorizationFilterContext(
            new ActionContext(_httpContextMock.Object, new RouteData(), new ActionDescriptor()),
            []);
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
    public void CreateAttraction_ShouldReturnCreated_WhenValidRequestProvided()
    {
        var request = new
        {
            nombre = "Montaña Rusa T-Rex",
            tipo = "montaña rusa",
            edadMinima = 12,
            capacidadMaxima = 50,
            descripcion = "Emocionante montaña rusa temática de dinosaurios"
        };

        var expectedResponse = new
        {
            nombre = "Montaña Rusa T-Rex",
            tipo = "montaña rusa",
            edadMinima = 12,
            capacidadMaxima = 50,
            descripcion = "Emocionante montaña rusa temática de dinosaurios",
            fechaCreacion = "2025-09-18T14:30:00"
        };

        _mockAttractionsBusinessLogic.Setup(x => x.CreateAttraction(request))
            .Returns(expectedResponse);

        var result = _controller.CreateAttraction(request);

        Assert.IsInstanceOfType(result, typeof(CreatedResult));
        var createdResult = result as CreatedResult;
        Assert.AreEqual(201, createdResult!.StatusCode);
        _mockAttractionsBusinessLogic.Verify(x => x.CreateAttraction(request), Times.Once);
    }

    [TestMethod]
    public void CreateAttraction_ShouldThrowArgumentException_WhenAttractionNameAlreadyExists()
    {
        var request = new
        {
            nombre = "Montaña Rusa T-Rex",
            tipo = "montaña rusa",
            edadMinima = 12,
            capacidadMaxima = 50,
            descripcion = "Emocionante montaña rusa temática de dinosaurios"
        };

        _mockAttractionsBusinessLogic.Setup(x => x.CreateAttraction(request))
            .Throws(new ArgumentException("Attraction name already exists"));

        Assert.ThrowsException<ArgumentException>(() => _controller.CreateAttraction(request));
        _mockAttractionsBusinessLogic.Verify(x => x.CreateAttraction(request), Times.Once);
    }

    [TestMethod]
    public void DeleteAttraction_ShouldReturnNoContent_WhenValidNameProvided()
    {
        var nombre = "Montaña Rusa T-Rex";

        _mockAttractionsBusinessLogic.Setup(x => x.DeleteAttraction(nombre));

        var result = _controller.DeleteAttraction(nombre);

        Assert.IsInstanceOfType(result, typeof(NoContentResult));
        _mockAttractionsBusinessLogic.Verify(x => x.DeleteAttraction(nombre), Times.Once);
    }

    [TestMethod]
    public void DeleteAttraction_ShouldThrowArgumentException_WhenAttractionNotFound()
    {
        var nombre = "Atraccion Inexistente";

        _mockAttractionsBusinessLogic.Setup(x => x.DeleteAttraction(nombre))
            .Throws(new ArgumentException("Attraction not found"));

        Assert.ThrowsException<ArgumentException>(() => _controller.DeleteAttraction(nombre));
        _mockAttractionsBusinessLogic.Verify(x => x.DeleteAttraction(nombre), Times.Once);
    }

    [TestMethod]
    public void RegisterVisit_ShouldReturnCreated_WhenValidNFCRequestProvided()
    {
        var nombre = "Montaña Rusa T-Rex";
        var request = new
        {
            metodoAcceso = "NFC",
            codigoIdentificacion = "123e4567-e89b-12d3-a456-426614174000"
        };

        var expectedResponse = new
        {
            id = "987fcdeb-51a2-43d7-8f9e-123456789abc",
            atraccion = "Montaña Rusa T-Rex",
            usuario = new { id = "guid", nombre = "Juan", apellido = "Pérez" },
            metodoAcceso = "NFC",
            fechaIngreso = "2025-09-18T15:30:00",
            puntos = 50
        };

        _mockAttractionsBusinessLogic.Setup(x => x.RegisterVisitByNFC(nombre, request))
            .Returns(expectedResponse);

        var result = _controller.RegisterVisit(nombre, request);

        Assert.IsInstanceOfType(result, typeof(CreatedResult));
        var createdResult = result as CreatedResult;
        Assert.AreEqual(201, createdResult!.StatusCode);
        _mockAttractionsBusinessLogic.Verify(x => x.RegisterVisitByNFC(nombre, request), Times.Once);
    }

    [TestMethod]
    public void RegisterVisit_ShouldThrowArgumentException_WhenAttractionNotFound()
    {
        var nombre = "Atraccion Inexistente";
        var request = new
        {
            metodoAcceso = "NFC",
            codigoIdentificacion = "123e4567-e89b-12d3-a456-426614174000"
        };

        _mockAttractionsBusinessLogic.Setup(x => x.RegisterVisitByNFC(nombre, request))
            .Throws(new ArgumentException("Attraction not found"));

        Assert.ThrowsException<ArgumentException>(() => _controller.RegisterVisit(nombre, request));
        _mockAttractionsBusinessLogic.Verify(x => x.RegisterVisitByNFC(nombre, request), Times.Once);
    }

    [TestMethod]
    public void ValidateTicketAndAccess_ShouldReturnCreated_WhenValidTicketProvided()
    {
        var nombre = "Montaña Rusa T-Rex";
        var request = new
        {
            codigo = "123e4567-e89b-12d3-a456-426614174000",
            tipo = "QR"
        };

        var expectedResponse = new
        {
            registroId = "987fcdeb-51a2-43d7-8f9e-123456789abc",
            usuario = new { nombre = "Juan", apellido = "Pérez", edad = 25 },
            fechaIngreso = "2025-09-18T16:00:00",
            puntos = 50,
            ticket = new { tipo = "general", fechaVisita = "2025-09-18" }
        };

        _mockAttractionsBusinessLogic.Setup(x => x.ValidateTicketAndRegisterAccess(nombre, request))
            .Returns(expectedResponse);

        var result = _controller.ValidateTicketAndAccess(nombre, request);

        Assert.IsInstanceOfType(result, typeof(CreatedResult));
        var createdResult = result as CreatedResult;
        Assert.AreEqual(201, createdResult!.StatusCode);
        _mockAttractionsBusinessLogic.Verify(x => x.ValidateTicketAndRegisterAccess(nombre, request), Times.Once);
    }

    [TestMethod]
    public void RegisterExit_ShouldReturnOk_WhenValidRequestProvided()
    {
        var nombre = "Montaña Rusa T-Rex";
        var request = new
        {
            codigo = "123e4567-e89b-12d3-a456-426614174000",
            tipo = "QR"
        };

        var expectedResponse = new
        {
            registroId = "987fcdeb-51a2-43d7-8f9e-123456789abc",
            fechaSalida = "2025-09-18T16:30:00"
        };

        _mockAttractionsBusinessLogic.Setup(x => x.RegisterExit(nombre, request))
            .Returns(expectedResponse);

        var result = _controller.RegisterExit(nombre, request);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.AreEqual(expectedResponse, okResult!.Value);
        _mockAttractionsBusinessLogic.Verify(x => x.RegisterExit(nombre, request), Times.Once);
    }

    [TestMethod]
    public void GetCapacity_ShouldReturnOk_WhenValidNameProvided()
    {
        var nombre = "Montaña Rusa T-Rex";

        var expectedResponse = new
        {
            capacidadMaxima = 50,
            aforoActual = 35,
            capacidadRestante = 15,
            completo = false
        };

        _mockAttractionsBusinessLogic.Setup(x => x.GetCapacity(nombre))
            .Returns(expectedResponse);

        var result = _controller.GetCapacity(nombre);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.AreEqual(expectedResponse, okResult!.Value);
        _mockAttractionsBusinessLogic.Verify(x => x.GetCapacity(nombre), Times.Once);
    }

    [TestMethod]
    public void CreateIncident_ShouldReturnCreated_WhenValidRequestProvided()
    {
        var nombre = "Montaña Rusa T-Rex";
        var request = new
        {
            descripcion = "Fuera de servicio por mantenimiento",
            tipo = "mantenimiento"
        };

        var expectedResponse = new
        {
            id = "987fcdeb-51a2-43d7-8f9e-123456789abc",
            descripcion = "Fuera de servicio por mantenimiento",
            tipo = "mantenimiento",
            fechaCreacion = "2025-09-18T17:00:00",
            activa = true
        };

        _mockAttractionsBusinessLogic.Setup(x => x.CreateIncident(nombre, request))
            .Returns(expectedResponse);

        var result = _controller.CreateIncident(nombre, request);

        Assert.IsInstanceOfType(result, typeof(CreatedResult));
        var createdResult = result as CreatedResult;
        Assert.AreEqual(201, createdResult!.StatusCode);
        _mockAttractionsBusinessLogic.Verify(x => x.CreateIncident(nombre, request), Times.Once);
    }

    [TestMethod]
    public void ResolveIncident_ShouldReturnNoContent_WhenValidIdProvided()
    {
        var nombre = "Montaña Rusa T-Rex";
        var id = "987fcdeb-51a2-43d7-8f9e-123456789abc";

        _mockAttractionsBusinessLogic.Setup(x => x.ResolveIncident(nombre, id));

        var result = _controller.ResolveIncident(nombre, id);

        Assert.IsInstanceOfType(result, typeof(NoContentResult));
        _mockAttractionsBusinessLogic.Verify(x => x.ResolveIncident(nombre, id), Times.Once);
    }

    [TestMethod]
    public void UpdateAttraction_ShouldReturnOk_WhenValidRequestProvided()
    {
        var nombre = "Montaña Rusa T-Rex";
        var request = new
        {
            nombre = "Montaña Rusa T-Rex",
            tipo = "simulador",
            edadMinima = 8,
            capacidadMaxima = 30,
            descripcion = "Emocionante simulador temático de dinosaurios"
        };

        var expectedResponse = new
        {
            nombre = "Montaña Rusa T-Rex",
            tipo = "simulador",
            edadMinima = 8,
            capacidadMaxima = 30,
            descripcion = "Emocionante simulador temático de dinosaurios",
            fechaModificacion = "2025-09-18T17:30:00"
        };

        _mockAttractionsBusinessLogic.Setup(x => x.UpdateAttraction(nombre, request))
            .Returns(expectedResponse);

        var result = _controller.UpdateAttraction(nombre, request);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.AreEqual(expectedResponse, okResult!.Value);
        _mockAttractionsBusinessLogic.Verify(x => x.UpdateAttraction(nombre, request), Times.Once);
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn400BadRequest_WhenArgumentExceptionOccurs()
    {
        var exception = new ArgumentException("Invalid argument provided");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.BadRequest, response.StatusCode);
        Assert.AreEqual("BadRequest", GetInnerCode(response.Value!));
        Assert.AreEqual("Invalid argument provided", GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn422UnprocessableEntity_WhenFormatExceptionOccurs()
    {
        var exception = new FormatException("Invalid format provided");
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
        var exception = new Exception("Unknown error");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.AreEqual("InternalError", GetInnerCode(response.Value!));
        Assert.AreEqual("There was an error when processing the request", GetMessage(response.Value!));
    }

    [TestMethod]
    public void AuthenticationFilter_ShouldReturn401Unauthenticated_WhenEmptyHeaders()
    {
        _httpContextMock.Setup(h => h.Request.Headers).Returns(new HeaderDictionary());

        _authenticationFilter.OnAuthorization(_authorizationContext);

        var response = _authorizationContext.Result;
        _httpContextMock.VerifyAll();
        response.Should().NotBeNull();
        var concreteResponse = response as ObjectResult;
        concreteResponse!.StatusCode.Should().Be((int)HttpStatusCode.Unauthorized);
        GetInnerCode(concreteResponse.Value!).Should().Be("Unauthenticated");
        GetMessage(concreteResponse.Value!).Should().Be("Authentication required");
    }

    [TestMethod]
    public void AuthenticationFilter_ShouldReturn401Unauthenticated_WhenEmptyAuthorizationHeader()
    {
        _httpContextMock.Setup(h => h.Request.Headers).Returns(new HeaderDictionary(
            new Dictionary<string, StringValues> { { "Authorization", string.Empty } }));

        _authenticationFilter.OnAuthorization(_authorizationContext);

        var response = _authorizationContext.Result;
        _httpContextMock.VerifyAll();
        response.Should().NotBeNull();
        var concreteResponse = response as ObjectResult;
        concreteResponse!.StatusCode.Should().Be((int)HttpStatusCode.Unauthorized);
        GetInnerCode(concreteResponse.Value!).Should().Be("Unauthenticated");
        GetMessage(concreteResponse.Value!).Should().Be("Authentication required");
    }

    [TestMethod]
    public void AuthenticationFilter_ShouldReturn401InvalidAuthorization_WhenInvalidTokenFormat()
    {
        _httpContextMock.Setup(h => h.Request.Headers).Returns(new HeaderDictionary(
            new Dictionary<string, StringValues> { { "Authorization", "InvalidToken" } }));

        _authenticationFilter.OnAuthorization(_authorizationContext);

        var response = _authorizationContext.Result;
        _httpContextMock.VerifyAll();
        response.Should().NotBeNull();
        var concreteResponse = response as ObjectResult;
        concreteResponse!.StatusCode.Should().Be((int)HttpStatusCode.Unauthorized);
        GetInnerCode(concreteResponse.Value!).Should().Be("InvalidAuthorization");
        GetMessage(concreteResponse.Value!).Should().Be("Invalid token format");
    }

    [TestMethod]
    public void AuthenticationFilter_ShouldSetUserInContext_WhenValidToken()
    {
        var mockItems = new Mock<IDictionary<object, object?>>();
        var mockAuthService = new Mock<IAuthService>();
        var mockServiceProvider = new Mock<IServiceProvider>();

        mockServiceProvider.Setup(sp => sp.GetService(typeof(IAuthService)))
                          .Returns(mockAuthService.Object);
        mockAuthService.Setup(auth => auth.GetUserByToken("valid_token_123"))
                      .Returns(new ThemePark.Entities.User { Id = Guid.NewGuid(), Nombre = "Test" });

        _httpContextMock.Setup(h => h.Request.Headers).Returns(new HeaderDictionary(
            new Dictionary<string, StringValues> { { "Authorization", "Bearer valid_token_123" } }));
        _httpContextMock.Setup(h => h.Items).Returns(mockItems.Object);
        _httpContextMock.Setup(h => h.RequestServices).Returns(mockServiceProvider.Object);

        _authenticationFilter.OnAuthorization(_authorizationContext);

        var response = _authorizationContext.Result;
        _httpContextMock.VerifyAll();
        response.Should().BeNull();
        mockItems.VerifySet(m => m["User"] = It.IsAny<object>(), Times.Once);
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
