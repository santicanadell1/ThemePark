using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Primitives;
using Moq;
using ThemePark.Entities;
using ThemePark.Enums;
using ThemePark.Exceptions;
using ThemePark.IBusinessLogic;
using ThemePark.IBusinessLogic.Exceptions;
using ThemePark.IDataAccess.Exceptions;
using ThemePark.Models.Attractions;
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
        var request = new CreateAttractionRequest
        {
            Nombre = "Montaña Rusa T-Rex",
            Tipo = 0,
            EdadMinima = 12,
            CapacidadMaxima = 50,
            Descripcion = "Emocionante montaña rusa temática de dinosaurios"
        };

        var domainAttraction = new Attraction("Montaña Rusa T-Rex", TipoAtraccion.MontañaRusa, 12, 50,
            "Emocionante montaña rusa temática de dinosaurios", new DateTime(2025, 9, 18, 14, 30, 0));

        var expectedResponse = new AttractionResponseModel
        {
            Nombre = "Montaña Rusa T-Rex",
            Tipo = "MontañaRusa",
            EdadMinima = 12,
            CapacidadMaxima = 50,
            Descripcion = "Emocionante montaña rusa temática de dinosaurios",
            FechaCreacion = "2025-09-18T14:30:00"
        };

        _mockAttractionsBusinessLogic.Setup(x => x.CreateAttraction(
            request.Nombre, request.Tipo, request.EdadMinima, request.CapacidadMaxima, request.Descripcion))
            .Returns(domainAttraction);

        var result = _controller.CreateAttraction(request);

        Assert.IsInstanceOfType(result, typeof(CreatedResult));
        var createdResult = result as CreatedResult;
        Assert.AreEqual(201, createdResult!.StatusCode);
        _mockAttractionsBusinessLogic.Verify(x => x.CreateAttraction(
            request.Nombre, request.Tipo, request.EdadMinima, request.CapacidadMaxima, request.Descripcion), Times.Once);
    }

    [TestMethod]
    public void CreateAttraction_ShouldThrowArgumentException_WhenAttractionNameAlreadyExists()
    {
        var request = new CreateAttractionRequest
        {
            Nombre = "Montaña Rusa T-Rex",
            Tipo = 0,
            EdadMinima = 12,
            CapacidadMaxima = 50,
            Descripcion = "Emocionante montaña rusa temática de dinosaurios"
        };

        _mockAttractionsBusinessLogic.Setup(x => x.CreateAttraction(
            request.Nombre, request.Tipo, request.EdadMinima, request.CapacidadMaxima, request.Descripcion))
            .Throws(new ArgumentException("Attraction name already exists"));

        Assert.ThrowsException<ArgumentException>(() => _controller.CreateAttraction(request));
        _mockAttractionsBusinessLogic.Verify(x => x.CreateAttraction(
            request.Nombre, request.Tipo, request.EdadMinima, request.CapacidadMaxima, request.Descripcion), Times.Once);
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
        var request = new RegisterVisitByNFCRequest
        {
            CodigoIdentificacion = "123e4567-e89b-12d3-a456-426614174000"
        };

        var expectedVisit = new Visit(Guid.NewGuid(), nombre, DateTime.Now);

        _mockAttractionsBusinessLogic.Setup(x => x.ValidateTicketAndRegisterAccess(nombre, "NFC", request.CodigoIdentificacion))
            .Returns(expectedVisit);

        var result = _controller.ValidateTicketAndAccess(nombre, new AccessAttractionRequest { TipoEntrada = "NFC", Codigo = request.CodigoIdentificacion });

        Assert.IsInstanceOfType(result, typeof(CreatedResult));
        var createdResult = result as CreatedResult;
        Assert.AreEqual(201, createdResult!.StatusCode);
        _mockAttractionsBusinessLogic.Verify(x => x.ValidateTicketAndRegisterAccess(nombre, "NFC", request.CodigoIdentificacion), Times.Once);
    }

    [TestMethod]
    public void RegisterVisit_ShouldThrowArgumentException_WhenAttractionNotFound()
    {
        var nombre = "Atraccion Inexistente";
        var request = new RegisterVisitByNFCRequest
        {
            CodigoIdentificacion = "123e4567-e89b-12d3-a456-426614174000"
        };

        _mockAttractionsBusinessLogic.Setup(x => x.ValidateTicketAndRegisterAccess(nombre, "NFC", request.CodigoIdentificacion))
            .Throws(new ArgumentException("Attraction not found"));

        Assert.ThrowsException<ArgumentException>(() => _controller.ValidateTicketAndAccess(nombre, new AccessAttractionRequest { TipoEntrada = "NFC", Codigo = request.CodigoIdentificacion }));
        _mockAttractionsBusinessLogic.Verify(x => x.ValidateTicketAndRegisterAccess(nombre, "NFC", request.CodigoIdentificacion), Times.Once);
    }

    [TestMethod]
    public void ValidateTicketAndAccess_ShouldReturnCreated_WhenValidTicketProvided()
    {
        var nombre = "Montaña Rusa T-Rex";
        var request = new ValidateTicketAndRegisterAccessRequest
        {
            CodigoIdentificacion = "123e4567-e89b-12d3-a456-426614174000"
        };

        var expectedVisit = new Visit(Guid.NewGuid(), nombre, DateTime.Now);

        _mockAttractionsBusinessLogic.Setup(x => x.ValidateTicketAndRegisterAccess(nombre, "QR", request.CodigoIdentificacion))
            .Returns(expectedVisit);

        var result = _controller.ValidateTicketAndAccess(nombre, new AccessAttractionRequest { TipoEntrada = "QR", Codigo = request.CodigoIdentificacion });

        Assert.IsInstanceOfType(result, typeof(CreatedResult));
        var createdResult = result as CreatedResult;
        Assert.AreEqual(201, createdResult!.StatusCode);
        _mockAttractionsBusinessLogic.Verify(x => x.ValidateTicketAndRegisterAccess(nombre, "QR", request.CodigoIdentificacion), Times.Once);
    }

    [TestMethod]
    public void RegisterExit_ShouldReturnOk_WhenValidRequestProvided()
    {
        var nombre = "Montaña Rusa T-Rex";
        var request = new AccessAttractionRequest
        {
            TipoEntrada = "NFC",
            Codigo = "123e4567-e89b-12d3-a456-426614174000"
        };

        var expectedVisit = new Visit(Guid.NewGuid(), nombre, DateTime.Now.AddHours(-1));
        expectedVisit.MarkExit(DateTime.Now);

        _mockAttractionsBusinessLogic.Setup(x => x.RegisterExit(nombre, request.TipoEntrada, request.Codigo))
            .Returns(expectedVisit);

        var result = _controller.RegisterExit(nombre, request);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult!.Value);
        _mockAttractionsBusinessLogic.Verify(x => x.RegisterExit(nombre, request.TipoEntrada, request.Codigo), Times.Once);
    }

    [TestMethod]
    public void GetCapacity_ShouldReturnOk_WhenValidNameProvided()
    {
        var nombre = "Montaña Rusa T-Rex";

        var domainAttraction = new Attraction("Montaña Rusa T-Rex", TipoAtraccion.MontañaRusa, 12, 50,
            "Descripción", new DateTime(2025, 9, 18, 14, 30, 0));
        domainAttraction.IncrementarAforo();
        domainAttraction.IncrementarAforo();
        domainAttraction.IncrementarAforo();

        _mockAttractionsBusinessLogic.Setup(x => x.GetCapacity(nombre))
            .Returns(domainAttraction);

        var result = _controller.GetCapacity(nombre);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        var response = okResult!.Value as CapacityInfoModel;
        Assert.AreEqual(50, response!.CapacidadMaxima);
        Assert.AreEqual(3, response.AforoActual);
        Assert.AreEqual(47, response.EspaciosDisponibles);
        Assert.AreEqual(6.0, response.PorcentajeOcupacion);
        _mockAttractionsBusinessLogic.Verify(x => x.GetCapacity(nombre), Times.Once);
    }

    [TestMethod]
    public void CreateIncident_ShouldReturnCreated_WhenValidRequestProvided()
    {
        var nombre = "Montaña Rusa T-Rex";
        var request = new CreateIncidentRequest
        {
            Descripcion = "Fuera de servicio por mantenimiento",
            Prioridad = "mantenimiento"
        };

        var incidentId = "987fcdeb-51a2-43d7-8f9e-123456789abc";

        _mockAttractionsBusinessLogic.Setup(x => x.CreateIncident(nombre, request.Descripcion))
            .Returns(incidentId);

        var result = _controller.CreateIncident(nombre, request);

        Assert.IsInstanceOfType(result, typeof(CreatedResult));
        var createdResult = result as CreatedResult;
        Assert.AreEqual(201, createdResult!.StatusCode);

        var response = createdResult.Value as IncidentResponseModel;
        Assert.AreEqual(incidentId, response!.Id);
        Assert.AreEqual(nombre, response.Atraccion);
        Assert.AreEqual(request.Descripcion, response.Descripcion);
        Assert.AreEqual("Activa", response.Estado);

        _mockAttractionsBusinessLogic.Verify(x => x.CreateIncident(nombre, request.Descripcion), Times.Once);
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
        var request = new UpdateAttractionRequest
        {
            Descripcion = "Emocionante simulador temático de dinosaurios",
            EdadMinima = 8,
            CapacidadMaxima = 30
        };

        var domainAttraction = new Attraction("Montaña Rusa T-Rex", TipoAtraccion.Simulador, 8, 30,
            "Emocionante simulador temático de dinosaurios", new DateTime(2025, 9, 18, 14, 30, 0));

        _mockAttractionsBusinessLogic.Setup(x => x.UpdateAttraction(nombre, request.Descripcion, request.CapacidadMaxima, request.EdadMinima))
            .Returns(domainAttraction);

        var result = _controller.UpdateAttraction(nombre, request);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        var response = okResult!.Value as AttractionResponseModel;
        Assert.AreEqual("Montaña Rusa T-Rex", response!.Nombre);
        Assert.AreEqual("Simulador", response.Tipo);
        Assert.AreEqual(8, response.EdadMinima);
        Assert.AreEqual(30, response.CapacidadMaxima);
        Assert.AreEqual("Emocionante simulador temático de dinosaurios", response.Descripcion);
        _mockAttractionsBusinessLogic.Verify(x => x.UpdateAttraction(nombre, request.Descripcion, request.CapacidadMaxima, request.EdadMinima), Times.Once);
    }

    [TestMethod]
    public void UpdateAttraction_ShouldUseEmptyString_WhenDescripcionIsNull()
    {
        var nombre = "Carrusel Clásico";
        var request = new UpdateAttractionRequest
        {
            Descripcion = null, // Descripcion nula para probar rama ??
            EdadMinima = 5,
            CapacidadMaxima = 25
        };

        var domainAttraction = new Attraction("Carrusel Clásico", TipoAtraccion.Simulador, 5, 25,
            string.Empty, new DateTime(2025, 9, 18, 14, 30, 0));

        _mockAttractionsBusinessLogic.Setup(x => x.UpdateAttraction(nombre, string.Empty, request.CapacidadMaxima, request.EdadMinima))
            .Returns(domainAttraction);

        var result = _controller.UpdateAttraction(nombre, request);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        var response = okResult!.Value as AttractionResponseModel;
        Assert.AreEqual("Carrusel Clásico", response!.Nombre);
        Assert.AreEqual("Simulador", response.Tipo);
        Assert.AreEqual(5, response.EdadMinima);
        Assert.AreEqual(25, response.CapacidadMaxima);
        Assert.AreEqual(string.Empty, response.Descripcion);
        _mockAttractionsBusinessLogic.Verify(x => x.UpdateAttraction(nombre, string.Empty, request.CapacidadMaxima, request.EdadMinima), Times.Once);
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn400BadRequest_WhenInvalidAttractionDataExceptionOccurs()
    {
        var exception = new InvalidAttractionDataException("Nombre", "vacío");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.BadRequest, response.StatusCode);
        Assert.AreEqual("Datos de Atracción Inválidos", GetTitle(response.Value!));
        Assert.AreEqual(exception.Message, GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn404NotFound_WhenAttractionNotFoundExceptionOccurs()
    {
        var attractionName = "Montaña Rusa";
        var exception = new AttractionNotFoundException(attractionName);
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.NotFound, response.StatusCode);
        Assert.AreEqual("Atracción No Encontrada", GetTitle(response.Value!));
        Assert.AreEqual(exception.Message, GetMessage(response.Value!));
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
        Assert.AreEqual("Error Interno del Servidor", GetTitle(response.Value!));
        Assert.AreEqual("Ocurrió un error inesperado", GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn400BadRequest_WhenBusinessLogicExceptionOccurs()
    {
        var exception = BusinessLogicException.AttractionAlreadyExists("Montaña Rusa");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.BadRequest, response.StatusCode);
        Assert.AreEqual("Error de Lógica de Negocio", GetTitle(response.Value!));
        Assert.AreEqual(exception.Message, GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn404NotFound_WhenIncidentNotFoundExceptionOccurs()
    {
        var exception = new IncidentNotFoundException(Guid.NewGuid().ToString());
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.NotFound, response.StatusCode);
        Assert.AreEqual("Incidencia No Encontrada", GetTitle(response.Value!));
        Assert.AreEqual(exception.Message, GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn400BadRequest_WhenInvalidIncidentDataExceptionOccurs()
    {
        var exception = new InvalidIncidentDataException("Descripcion");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.BadRequest, response.StatusCode);
        Assert.AreEqual("Datos de Incidencia Inválidos", GetTitle(response.Value!));
        Assert.AreEqual(exception.Message, GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn404NotFound_WhenUserNotFoundExceptionOccurs()
    {
        var exception = new UserNotFoundException(Guid.NewGuid());
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.NotFound, response.StatusCode);
        Assert.AreEqual("Usuario No Encontrado", GetTitle(response.Value!));
        Assert.AreEqual(exception.Message, GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn404NotFound_WhenVisitNotFoundExceptionOccurs()
    {
        var exception = new VisitNotFoundException(Guid.NewGuid());
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.NotFound, response.StatusCode);
        Assert.AreEqual("Visita No Encontrada", GetTitle(response.Value!));
        Assert.AreEqual(exception.Message, GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn409Conflict_WhenCapacityExceededExceptionOccurs()
    {
        var exception = new CapacityExceededException("Montaña Rusa", 50, 50);
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.Conflict, response.StatusCode);
        Assert.AreEqual("Capacidad Excedida", GetTitle(response.Value!));
        Assert.AreEqual(exception.Message, GetMessage(response.Value!));
    }

    [TestMethod]
    public void AuthenticationFilter_ShouldReturn401Unauthenticated_WhenEmptyHeaders()
    {
        _httpContextMock.Setup(h => h.Request.Headers).Returns(new HeaderDictionary());

        _authenticationFilter.OnAuthorization(_authorizationContext);

        var response = _authorizationContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual(401, response.StatusCode);
        Assert.AreEqual("Token Faltante", GetTitle(response.Value!));
    }

    [TestMethod]
    public void AuthenticationFilter_ShouldReturn401InvalidToken_WhenAuthServiceIsNull()
    {
        var mockServiceProvider = new Mock<IServiceProvider>();

        mockServiceProvider.Setup(sp => sp.GetService(typeof(IAuthService)))
                          .Returns((IAuthService?)null);

        _httpContextMock.Setup(h => h.Request.Headers).Returns(new HeaderDictionary(
            new Dictionary<string, StringValues> { { "Authorization", "Bearer valid_token_123" } }));
        _httpContextMock.Setup(h => h.RequestServices).Returns(mockServiceProvider.Object);

        _authenticationFilter.OnAuthorization(_authorizationContext);

        var response = _authorizationContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual(401, response.StatusCode);
        Assert.AreEqual("Token Inválido", GetTitle(response.Value!));
    }

    private string GetMessage(object value)
    {
        return value.GetType().GetProperty("message")?.GetValue(value)?.ToString() ??
               value.GetType().GetProperty("Message")?.GetValue(value)?.ToString() ?? string.Empty;
    }

    private string GetTitle(object value)
    {
        return value.GetType().GetProperty("title")?.GetValue(value)?.ToString() ??
               value.GetType().GetProperty("Title")?.GetValue(value)?.ToString() ?? string.Empty;
    }

    [TestMethod]
    public void GetUsageReport_ShouldReturnOkWithReport_WhenValidDatesProvided()
    {
        var fechaInicio = new DateTime(2025, 9, 1);
        var fechaFin = new DateTime(2025, 9, 30);

        var usageData = new Dictionary<string, int>
        {
            { "Montaña Rusa", 50 },
            { "Torre de Caída", 30 },
            { "Carrusel", 20 }
        };

        _mockAttractionsBusinessLogic.Setup(x => x.GetUsageReport(fechaInicio, fechaFin))
            .Returns(usageData);

        var result = _controller.GetUsageReport(fechaInicio, fechaFin);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.AreEqual(200, okResult!.StatusCode);

        var response = okResult.Value as List<UsageReportModel>;
        Assert.IsNotNull(response);
        Assert.AreEqual(3, response.Count);
        Assert.IsTrue(response.Any(r => r.AtraccionNombre == "Montaña Rusa" && r.CantidadVisitas == 50));
        Assert.IsTrue(response.Any(r => r.AtraccionNombre == "Torre de Caída" && r.CantidadVisitas == 30));
        Assert.IsTrue(response.Any(r => r.AtraccionNombre == "Carrusel" && r.CantidadVisitas == 20));

        _mockAttractionsBusinessLogic.Verify(x => x.GetUsageReport(fechaInicio, fechaFin), Times.Once);
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn401_WhenInvalidTokenFormatExceptionOccurs()
    {
        var exception = new InvalidTokenFormatException();
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual(401, response.StatusCode);
        Assert.AreEqual("Formato de Token Inválido", GetTitle(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn401_WhenInvalidTokenExceptionOccurs()
    {
        var exception = new InvalidTokenException();
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual(401, response.StatusCode);
        Assert.AreEqual("Token Inválido", GetTitle(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn401_WhenInvalidCredentialsExceptionOccurs()
    {
        var exception = new InvalidCredentialsException();
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual(401, response.StatusCode);
        Assert.AreEqual("Credenciales Inválidas", GetTitle(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn401_WhenInvalidAuthenticationExceptionOccurs()
    {
        var exception = new InvalidAuthenticationException("Auth failed");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual(401, response.StatusCode);
        Assert.AreEqual("Error de Autenticación", GetTitle(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn403_WhenMissingRoleExceptionOccurs()
    {
        var requiredRoles = new[] { "Admin", "Operator" };
        var currentRoles = new[] { "Visitor" };
        var exception = new MissingRoleException(requiredRoles, currentRoles);
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual(403, response.StatusCode);
        Assert.AreEqual("Rol Faltante", GetTitle(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn409_WhenVisitAlreadyActiveExceptionOccurs()
    {
        var exception = new VisitAlreadyActiveException("Visit already active");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual(409, response.StatusCode);
        Assert.AreEqual("Visita Ya Activa", GetTitle(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn400_WhenInvalidTicketExceptionOccurs()
    {
        var exception = new InvalidTicketException("Ticket is invalid");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual(400, response.StatusCode);
        Assert.AreEqual("Ticket Inválido", GetTitle(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn410_WhenExpiredTicketExceptionOccurs()
    {
        var ticketId = "TICKET123";
        var expirationDate = new DateTime(2025, 9, 30);
        var exception = new ExpiredTicketException(ticketId, expirationDate);
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual(410, response.StatusCode);
        Assert.AreEqual("Ticket Expirado", GetTitle(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn410_WhenTicketAlreadyUsedExceptionOccurs()
    {
        var ticketId = "TICKET123";
        var attractionName = "Montaña Rusa";
        var exception = new TicketAlreadyUsedException(ticketId, attractionName);
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual(410, response.StatusCode);
        Assert.AreEqual("Ticket Ya Utilizado", GetTitle(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn422_WhenWrongAttractionExceptionOccurs()
    {
        var exception = new WrongAttractionException("Wrong attraction");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual(422, response.StatusCode);
        Assert.AreEqual("Ticket para Otra Atracción", GetTitle(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn422_WhenTicketNotValidForDateExceptionOccurs()
    {
        var ticketId = "TICKET123";
        var validDate = new DateTime(2025, 10, 1);
        var currentDate = new DateTime(2025, 10, 2);
        var exception = new TicketNotValidForDateException(ticketId, validDate, currentDate);
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual(422, response.StatusCode);
        Assert.AreEqual("Ticket No Válido para la Fecha", GetTitle(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn422_WhenAgeLimitExceptionOccurs()
    {
        var exception = new AgeLimitException("Montaña Rusa", 12, 10);
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual(422, response.StatusCode);
        Assert.AreEqual("Edad Mínima No Cumplida", GetTitle(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn422_WhenNoActiveVisitExceptionOccurs()
    {
        var attractionName = "Montaña Rusa";
        var userIdentification = "USER123";
        var exception = new NoActiveVisitException(attractionName, userIdentification);
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual(422, response.StatusCode);
        Assert.AreEqual("Sin Visita Activa", GetTitle(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn400_WhenInvalidUserDataExceptionOccurs()
    {
        var exception = new InvalidUserDataException("Invalid user data");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual(400, response.StatusCode);
        Assert.AreEqual("Datos de Usuario Inválidos", GetTitle(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn400_WhenDateTimeBusinessLogicExceptionOccurs()
    {
        var exception = new DateTimeBusinessLogicException("DateTime validation error");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual(400, response.StatusCode);
        Assert.AreEqual("Error de Validación de Fecha", GetTitle(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturn400_WhenScoringStrategyExceptionOccurs()
    {
        var exception = new ScoringStrategyException("Scoring error");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual(400, response.StatusCode);
        Assert.AreEqual("Error de Estrategia de Puntuación", GetTitle(response.Value!));
    }
}
