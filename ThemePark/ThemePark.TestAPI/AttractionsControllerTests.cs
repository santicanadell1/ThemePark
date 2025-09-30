using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Primitives;
using Moq;
using ThemePark.BusinessLogic.Exceptions;
using ThemePark.DataAccess.Exceptions;
using ThemePark.Entities;
using ThemePark.Exceptions;
using ThemePark.IBusinessLogic;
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
            Tipo = "montaña rusa",
            EdadMinima = 12,
            CapacidadMaxima = 50,
            Descripcion = "Emocionante montaña rusa temática de dinosaurios"
        };

        var domainAttraction = new Attraction("Montaña Rusa T-Rex", "montaña rusa", 12, 50,
            "Emocionante montaña rusa temática de dinosaurios", new DateTime(2025, 9, 18, 14, 30, 0));

        var expectedResponse = new AttractionResponseModel
        {
            Nombre = "Montaña Rusa T-Rex",
            Tipo = "montaña rusa",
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
            Tipo = "montaña rusa",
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
    public void GetCapacity_ShouldReturnOkWithCapacityData_WhenValidNameProvided()
    {
        var nombre = "Montaña Rusa T-Rex";

        var domainAttraction = new Attraction("Montaña Rusa T-Rex", "montaña rusa", 12, 50,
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
    }

    [TestMethod]
    public void GetCapacity_ShouldReturnCorrectCalculations_WhenValidNameProvided()
    {
        var nombre = "Montaña Rusa T-Rex";

        var domainAttraction = new Attraction("Montaña Rusa T-Rex", "montaña rusa", 12, 50,
            "Descripción", new DateTime(2025, 9, 18, 14, 30, 0));
        domainAttraction.IncrementarAforo();
        domainAttraction.IncrementarAforo();
        domainAttraction.IncrementarAforo();

        _mockAttractionsBusinessLogic.Setup(x => x.GetCapacity(nombre))
            .Returns(domainAttraction);

        var result = _controller.GetCapacity(nombre);

        var okResult = result as OkObjectResult;
        var response = okResult!.Value as CapacityInfoModel;
        Assert.AreEqual(47, response!.EspaciosDisponibles);
        Assert.AreEqual(6.0, response.PorcentajeOcupacion);
    }

    [TestMethod]
    public void CreateIncident_ShouldReturnCreatedWithId_WhenValidRequestProvided()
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
    }

    [TestMethod]
    public void CreateIncident_ShouldReturnIncidentData_WhenValidRequestProvided()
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

        var createdResult = result as CreatedResult;
        var response = createdResult!.Value as IncidentResponseModel;
        Assert.AreEqual(nombre, response!.Atraccion);
        Assert.AreEqual(request.Descripcion, response.Descripcion);
        Assert.AreEqual("Activa", response.Estado);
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
    public void UpdateAttraction_ShouldReturnOkWithBasicProperties_WhenValidRequestProvided()
    {
        var nombre = "Montaña Rusa T-Rex";
        var request = new UpdateAttractionRequest
        {
            Descripcion = "Emocionante simulador temático de dinosaurios",
            EdadMinima = 8,
            CapacidadMaxima = 30
        };

        var domainAttraction = new Attraction("Montaña Rusa T-Rex", "simulador", 8, 30,
            "Emocionante simulador temático de dinosaurios", new DateTime(2025, 9, 18, 14, 30, 0));

        _mockAttractionsBusinessLogic.Setup(x => x.UpdateAttraction(nombre, request.Descripcion, request.CapacidadMaxima, request.EdadMinima))
            .Returns(domainAttraction);

        var result = _controller.UpdateAttraction(nombre, request);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        var response = okResult!.Value as AttractionResponseModel;
        Assert.AreEqual("Montaña Rusa T-Rex", response!.Nombre);
        Assert.AreEqual("simulador", response.Tipo);
    }

    [TestMethod]
    public void UpdateAttraction_ShouldReturnUpdatedProperties_WhenValidRequestProvided()
    {
        var nombre = "Montaña Rusa T-Rex";
        var request = new UpdateAttractionRequest
        {
            Descripcion = "Emocionante simulador temático de dinosaurios",
            EdadMinima = 8,
            CapacidadMaxima = 30
        };

        var domainAttraction = new Attraction("Montaña Rusa T-Rex", "simulador", 8, 30,
            "Emocionante simulador temático de dinosaurios", new DateTime(2025, 9, 18, 14, 30, 0));

        _mockAttractionsBusinessLogic.Setup(x => x.UpdateAttraction(nombre, request.Descripcion, request.CapacidadMaxima, request.EdadMinima))
            .Returns(domainAttraction);

        var result = _controller.UpdateAttraction(nombre, request);

        var okResult = result as OkObjectResult;
        var response = okResult!.Value as AttractionResponseModel;
        Assert.AreEqual(8, response!.EdadMinima);
        Assert.AreEqual(30, response.CapacidadMaxima);
        Assert.AreEqual("Emocionante simulador temático de dinosaurios", response.Descripcion);
    }

    [TestMethod]
    public void UpdateAttraction_ShouldReturnOkWithBasicProperties_WhenDescripcionIsNull()
    {
        var nombre = "Carrusel Clásico";
        var request = new UpdateAttractionRequest
        {
            Descripcion = null, // Descripcion nula para probar rama ??
            EdadMinima = 5,
            CapacidadMaxima = 25
        };

        var domainAttraction = new Attraction("Carrusel Clásico", "familiar", 5, 25,
            string.Empty, new DateTime(2025, 9, 18, 14, 30, 0));

        _mockAttractionsBusinessLogic.Setup(x => x.UpdateAttraction(nombre, string.Empty, request.CapacidadMaxima, request.EdadMinima))
            .Returns(domainAttraction);

        var result = _controller.UpdateAttraction(nombre, request);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        var response = okResult!.Value as AttractionResponseModel;
        Assert.AreEqual("Carrusel Clásico", response!.Nombre);
        Assert.AreEqual("familiar", response.Tipo);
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

        var domainAttraction = new Attraction("Carrusel Clásico", "familiar", 5, 25,
            string.Empty, new DateTime(2025, 9, 18, 14, 30, 0));

        _mockAttractionsBusinessLogic.Setup(x => x.UpdateAttraction(nombre, string.Empty, request.CapacidadMaxima, request.EdadMinima))
            .Returns(domainAttraction);

        var result = _controller.UpdateAttraction(nombre, request);

        var okResult = result as OkObjectResult;
        var response = okResult!.Value as AttractionResponseModel;
        Assert.AreEqual(5, response!.EdadMinima);
        Assert.AreEqual(25, response.CapacidadMaxima);
        Assert.AreEqual(string.Empty, response.Descripcion);
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnBadRequestResponse_WhenInvalidAttractionDataExceptionOccurs()
    {
        var exception = new InvalidAttractionDataException("Nombre", "vacío");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.BadRequest, response.StatusCode);
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnCorrectTitleAndMessage_WhenInvalidAttractionDataExceptionOccurs()
    {
        var exception = new InvalidAttractionDataException("Nombre", "vacío");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.AreEqual("Datos de Atracción Inválidos", GetTitle(response!.Value!));
        Assert.AreEqual(exception.Message, GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnNotFoundResponse_WhenAttractionNotFoundExceptionOccurs()
    {
        var attractionName = "Montaña Rusa";
        var exception = new AttractionNotFoundException(attractionName);
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.NotFound, response.StatusCode);
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnCorrectTitleAndMessage_WhenAttractionNotFoundExceptionOccurs()
    {
        var attractionName = "Montaña Rusa";
        var exception = new AttractionNotFoundException(attractionName);
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.AreEqual("Atracción No Encontrada", GetTitle(response!.Value!));
        Assert.AreEqual(exception.Message, GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnInternalServerErrorResponse_WhenUnknownExceptionOccurs()
    {
        var exception = new Exception("Unknown error");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.InternalServerError, response.StatusCode);
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnCorrectTitleAndMessage_WhenUnknownExceptionOccurs()
    {
        var exception = new Exception("Unknown error");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.AreEqual("Error Interno del Servidor", GetTitle(response!.Value!));
        Assert.AreEqual("Ocurrió un error inesperado", GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnBadRequestResponse_WhenBusinessLogicExceptionOccurs()
    {
        var exception = BusinessLogicException.AttractionAlreadyExists("Montaña Rusa");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.BadRequest, response.StatusCode);
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnCorrectTitleAndMessage_WhenBusinessLogicExceptionOccurs()
    {
        var exception = BusinessLogicException.AttractionAlreadyExists("Montaña Rusa");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.AreEqual("Error de Lógica de Negocio", GetTitle(response!.Value!));
        Assert.AreEqual(exception.Message, GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnBadRequestResponse_WhenUserRegistrationExceptionOccurs()
    {
        var exception = new UserRegistrationException("test@test.com");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.BadRequest, response.StatusCode);
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnCorrectTitleAndMessage_WhenUserRegistrationExceptionOccurs()
    {
        var exception = new UserRegistrationException("test@test.com");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.AreEqual("Error de Registro de Usuario", GetTitle(response!.Value!));
        Assert.AreEqual(exception.Message, GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnNotFoundResponse_WhenEventNotFoundExceptionOccurs()
    {
        var exception = new EventNotFoundException(Guid.NewGuid());
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.NotFound, response.StatusCode);
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnCorrectTitleAndMessage_WhenEventNotFoundExceptionOccurs()
    {
        var exception = new EventNotFoundException(Guid.NewGuid());
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.AreEqual("Evento No Encontrado", GetTitle(response!.Value!));
        Assert.AreEqual(exception.Message, GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnNotFoundResponse_WhenIncidentNotFoundExceptionOccurs()
    {
        var exception = new IncidentNotFoundException(Guid.NewGuid().ToString());
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.NotFound, response.StatusCode);
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnCorrectTitleAndMessage_WhenIncidentNotFoundExceptionOccurs()
    {
        var exception = new IncidentNotFoundException(Guid.NewGuid().ToString());
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.AreEqual("Incidencia No Encontrada", GetTitle(response!.Value!));
        Assert.AreEqual(exception.Message, GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnBadRequestResponse_WhenInvalidIncidentDataExceptionOccurs()
    {
        var exception = new InvalidIncidentDataException("Descripcion");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.BadRequest, response.StatusCode);
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnCorrectTitleAndMessage_WhenInvalidIncidentDataExceptionOccurs()
    {
        var exception = new InvalidIncidentDataException("Descripcion");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.AreEqual("Datos de Incidencia Inválidos", GetTitle(response!.Value!));
        Assert.AreEqual(exception.Message, GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnNotFoundResponse_WhenTicketNotFoundExceptionOccurs()
    {
        var exception = new TicketNotFoundException(Guid.NewGuid());
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.NotFound, response.StatusCode);
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnCorrectTitleAndMessage_WhenTicketNotFoundExceptionOccurs()
    {
        var exception = new TicketNotFoundException(Guid.NewGuid());
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.AreEqual("Ticket No Encontrado", GetTitle(response!.Value!));
        Assert.AreEqual(exception.Message, GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnNotFoundResponse_WhenUserNotFoundExceptionOccurs()
    {
        var exception = new UserNotFoundException(Guid.NewGuid());
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.NotFound, response.StatusCode);
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnCorrectTitleAndMessage_WhenUserNotFoundExceptionOccurs()
    {
        var exception = new UserNotFoundException(Guid.NewGuid());
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.AreEqual("Usuario No Encontrado", GetTitle(response!.Value!));
        Assert.AreEqual(exception.Message, GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnNotFoundResponse_WhenVisitNotFoundExceptionOccurs()
    {
        var exception = new VisitNotFoundException(Guid.NewGuid());
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.NotFound, response.StatusCode);
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnCorrectTitleAndMessage_WhenVisitNotFoundExceptionOccurs()
    {
        var exception = new VisitNotFoundException(Guid.NewGuid());
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.AreEqual("Visita No Encontrada", GetTitle(response!.Value!));
        Assert.AreEqual(exception.Message, GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnConflictResponse_WhenActiveIncidentExceptionOccurs()
    {
        var exception = new ActiveIncidentException("Montaña Rusa");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.Conflict, response.StatusCode);
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnCorrectTitleAndMessage_WhenActiveIncidentExceptionOccurs()
    {
        var exception = new ActiveIncidentException("Montaña Rusa");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.AreEqual("Incidencia Activa", GetTitle(response!.Value!));
        Assert.AreEqual(exception.Message, GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnConflictResponse_WhenCapacityExceededExceptionOccurs()
    {
        var exception = new CapacityExceededException("Montaña Rusa", 50, 50);
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.Conflict, response.StatusCode);
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnCorrectTitleAndMessage_WhenCapacityExceededExceptionOccurs()
    {
        var exception = new CapacityExceededException("Montaña Rusa", 50, 50);
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.AreEqual("Capacidad Excedida", GetTitle(response!.Value!));
        Assert.AreEqual(exception.Message, GetMessage(response.Value!));
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnBadRequestResponse_WhenInvalidEventDataExceptionOccurs()
    {
        var exception = new InvalidEventDataException("Nombre", "vacío");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.BadRequest, response.StatusCode);
    }

    [TestMethod]
    public void ExceptionFilter_ShouldReturnCorrectTitleAndMessage_WhenInvalidEventDataExceptionOccurs()
    {
        var exception = new InvalidEventDataException("Nombre", "vacío");
        SetupExceptionContext(exception);

        _exceptionFilter.OnException(_exceptionContext);

        var response = _exceptionContext.Result as ObjectResult;
        Assert.AreEqual("Datos de Evento Inválidos", GetTitle(response!.Value!));
        Assert.AreEqual(exception.Message, GetMessage(response.Value!));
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

        var response = _authorizationContext.Result;
        _httpContextMock.VerifyAll();
        response.Should().NotBeNull();
        var concreteResponse = response as ObjectResult;
        concreteResponse!.StatusCode.Should().Be((int)HttpStatusCode.Unauthorized);
        GetInnerCode(concreteResponse.Value!).Should().Be("InvalidToken");
        GetMessage(concreteResponse.Value!).Should().Be("Invalid or expired token");
    }

    [TestMethod]
    public void AuthenticationFilter_ShouldReturn401InvalidToken_WhenGetUserByTokenReturnsNull()
    {
        var mockAuthService = new Mock<IAuthService>();
        var mockServiceProvider = new Mock<IServiceProvider>();

        mockServiceProvider.Setup(sp => sp.GetService(typeof(IAuthService)))
                          .Returns(mockAuthService.Object);
        mockAuthService.Setup(auth => auth.GetUserByToken("invalid_token_456"))
                      .Returns((ThemePark.Entities.User?)null);

        _httpContextMock.Setup(h => h.Request.Headers).Returns(new HeaderDictionary(
            new Dictionary<string, StringValues> { { "Authorization", "Bearer invalid_token_456" } }));
        _httpContextMock.Setup(h => h.RequestServices).Returns(mockServiceProvider.Object);

        _authenticationFilter.OnAuthorization(_authorizationContext);

        var response = _authorizationContext.Result;
        _httpContextMock.VerifyAll();
        response.Should().NotBeNull();
        var concreteResponse = response as ObjectResult;
        concreteResponse!.StatusCode.Should().Be((int)HttpStatusCode.Unauthorized);
        GetInnerCode(concreteResponse.Value!).Should().Be("InvalidToken");
        GetMessage(concreteResponse.Value!).Should().Be("Invalid or expired token");
    }

    private string GetInnerCode(object value)
    {
        return value.GetType().GetProperty("innerCode")?.GetValue(value)?.ToString() ??
               value.GetType().GetProperty("InnerCode")?.GetValue(value)?.ToString() ?? string.Empty;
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
    public void GetUsageReport_ShouldReturnOkResponse_WhenValidDatesProvided()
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
    }

    [TestMethod]
    public void GetUsageReport_ShouldReturnCorrectCountAndFirstAttraction_WhenValidDatesProvided()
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

        var okResult = result as OkObjectResult;
        var response = okResult!.Value as List<UsageReportModel>;
        Assert.AreEqual(3, response!.Count);
        Assert.IsTrue(response.Any(r => r.AtraccionNombre == "Montaña Rusa" && r.CantidadVisitas == 50));
    }

    [TestMethod]
    public void GetUsageReport_ShouldReturnAllAttractions_WhenValidDatesProvided()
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

        var okResult = result as OkObjectResult;
        var response = okResult!.Value as List<UsageReportModel>;
        Assert.IsTrue(response!.Any(r => r.AtraccionNombre == "Torre de Caída" && r.CantidadVisitas == 30));
        Assert.IsTrue(response!.Any(r => r.AtraccionNombre == "Carrusel" && r.CantidadVisitas == 20));
    }
}
