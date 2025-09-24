using Microsoft.AspNetCore.Mvc;
using Moq;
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
    private TicketResponseModel _expectedResponse = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockTicketsService = new Mock<ITicketsBusinessLogic>(MockBehavior.Strict);
        _controller = new TicketsController(_mockTicketsService.Object);

        _validRequest = new CreateTicketRequest
        {
            FechaVisita = "2025-01-15",
            TipoEntrada = "general"
        };

        _expectedResponse = new TicketResponseModel
        {
            Id = Guid.NewGuid(),
            CodigoQR = Guid.NewGuid(),
            FechaVisita = "2025-01-15",
            TipoEntrada = "general",
            UsuarioId = Guid.NewGuid(),
            FechaCompra = "2025-01-10T10:30:00"
        };
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _controller = null!;
        _mockTicketsService = null!;
        _validRequest = null!;
        _expectedResponse = null!;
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
        _mockTicketsService.Setup(s => s.CreateTicket(It.IsAny<CreateTicketRequest>()))
                          .Returns(_expectedResponse);

        var result = _controller.CreateTicket(_validRequest);

        Assert.IsInstanceOfType(result, typeof(CreatedResult));
        var createdResult = (CreatedResult)result;
        Assert.AreEqual(_expectedResponse, createdResult.Value);
        _mockTicketsService.Verify(s => s.CreateTicket(_validRequest), Times.Once);
    }
}
