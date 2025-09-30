using Microsoft.AspNetCore.Mvc;
using Moq;
using ThemePark.DataAccess.Exceptions;
using ThemePark.Entities.Tickets;
using ThemePark.Exceptions;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Tickets;
using ThemeParkApi.Controllers;

namespace ThemePark.TestAPI;

[TestClass]
public class TicketsControllerTests
{
    private TicketsController _controller = null!;
    private Mock<ITicketsBusinessLogic> _mockTicketsService = null!;
    private CreateTicketRequest _validRequest = null!;
    private GeneralTicket _expectedTicket = null!;
    private string _codigoIdentificacionUsuario = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockTicketsService = new Mock<ITicketsBusinessLogic>(MockBehavior.Strict);
        _controller = new TicketsController(_mockTicketsService.Object);

        _codigoIdentificacionUsuario = "USER123";

        var fechaFutura = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");

        _validRequest = new CreateTicketRequest
        {
            FechaVisita = fechaFutura,
            TipoEntrada = "general",
            CodigoIdentificacionUsuario = _codigoIdentificacionUsuario
        };

        _expectedTicket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoQR = Guid.NewGuid(),
            FechaVisita = DateTime.Parse(fechaFutura),
            CodigoIdentificacionUsuario = _codigoIdentificacionUsuario,
            FechaCompra = DateTime.Now
        };
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _controller = null!;
        _mockTicketsService = null!;
        _validRequest = null!;
        _expectedTicket = null!;
        _codigoIdentificacionUsuario = null!;
    }

    [TestMethod]
    public void TicketsController_ShouldInitializeCorrectly()
    {
        Assert.IsNotNull(_controller);
        Assert.IsInstanceOfType(_controller, typeof(ControllerBase));
    }

    [TestMethod]
    public void CreateTicket_WithValidRequest_ShouldReturnCreatedResult()
    {
        _mockTicketsService.Setup(s => s.CreateTicket(It.IsAny<Ticket>()))
                          .Returns(_expectedTicket);

        var result = _controller.CreateTicket(_validRequest);

        Assert.IsInstanceOfType(result, typeof(CreatedResult));
        var createdResult = (CreatedResult)result;

        var responseModel = (TicketResponseModel)createdResult.Value!;
        Assert.AreEqual(_expectedTicket.CodigoQR, responseModel.CodigoQR);
        Assert.AreEqual(_expectedTicket.CodigoIdentificacionUsuario, responseModel.CodigoIdentificacionUsuario);

        _mockTicketsService.Verify(s => s.CreateTicket(It.IsAny<Ticket>()), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidTicketException))]
    public void CreateTicket_ShouldThrowInvalidTicketException_WhenDateIsInPast()
    {
        var pastDateRequest = new CreateTicketRequest
        {
            FechaVisita = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"),
            TipoEntrada = "general",
            CodigoIdentificacionUsuario = _codigoIdentificacionUsuario
        };

        _mockTicketsService.Setup(s => s.CreateTicket(It.IsAny<Ticket>()))
                          .Throws(new InvalidTicketException("La fecha de visita no puede ser en el pasado"));

        _controller.CreateTicket(pastDateRequest);
    }
}
