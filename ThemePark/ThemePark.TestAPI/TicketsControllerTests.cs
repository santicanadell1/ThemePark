using Microsoft.AspNetCore.Mvc;
using Moq;
using ThemePark.Entities.Tickets;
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
    private Guid _usuarioId;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockTicketsService = new Mock<ITicketsBusinessLogic>(MockBehavior.Strict);
        _controller = new TicketsController(_mockTicketsService.Object);

        _usuarioId = Guid.NewGuid();

        _validRequest = new CreateTicketRequest
        {
            FechaVisita = "2025-01-15",
            TipoEntrada = "general",
            UsuarioId = _usuarioId
        };

        _expectedTicket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoQR = Guid.NewGuid(),
            FechaVisita = DateTime.Parse("2025-01-15"),
            UsuarioId = _usuarioId,
            FechaCompra = DateTime.Parse("2025-01-10T10:30:00")
        };
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _controller = null!;
        _mockTicketsService = null!;
        _validRequest = null!;
        _expectedTicket = null!;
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
        Assert.AreEqual(_expectedTicket.Id, responseModel.Id);
        Assert.AreEqual(_expectedTicket.CodigoQR, responseModel.CodigoQR);
        Assert.AreEqual(_expectedTicket.UsuarioId, responseModel.UsuarioId);

        _mockTicketsService.Verify(s => s.CreateTicket(It.IsAny<Ticket>()), Times.Once);
    }
}
