using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using ThemePark.BusinessLogic;
using ThemePark.Entities.Tickets;
using ThemePark.IDataAccess;

namespace ThemePark.TestBusinessLogic;

[TestClass]
public class TicketsBusinessLogicTests
{
    private Mock<ITicketsRepository> _mockTicketsRepository = null!;
    private TicketsBusinessLogic _ticketsBusinessLogic = null!;
    private string _fechaVisita = null!;
    private GeneralTicket _expectedTicket = null!;
    private Guid _usuarioId;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockTicketsRepository = new Mock<ITicketsRepository>(MockBehavior.Strict);
        _ticketsBusinessLogic = new TicketsBusinessLogic(_mockTicketsRepository.Object);

        _fechaVisita = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
        _usuarioId = Guid.NewGuid();

        _expectedTicket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoQR = Guid.NewGuid(),
            FechaVisita = DateTime.Parse(_fechaVisita),
            UsuarioId = _usuarioId,
            FechaCompra = DateTime.Now
        };
    }

    [TestMethod]
    public void CreateTicket_ShouldReturnTicket_WhenValidTicket()
    {
        var inputTicket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoQR = Guid.NewGuid(),
            FechaVisita = DateTime.Parse(_fechaVisita),
            UsuarioId = _usuarioId,
            FechaCompra = DateTime.Now
        };

        _mockTicketsRepository.Setup(r => r.Create(inputTicket))
            .Returns(_expectedTicket);

        var result = _ticketsBusinessLogic.CreateTicket(inputTicket);

        Assert.IsNotNull(result);
        Assert.AreEqual(_expectedTicket.Id, result.Id);
        Assert.AreEqual(_expectedTicket.CodigoQR, result.CodigoQR);
        _mockTicketsRepository.Verify(r => r.Create(inputTicket), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CreateTicket_ShouldThrowArgumentNullException_WhenTicketIsNull()
    {
        _ticketsBusinessLogic.CreateTicket(null!);
    }

    [TestMethod]
    public void GetTicketById_ShouldReturnTicket_WhenValidId()
    {
        var ticketId = Guid.NewGuid();

        _mockTicketsRepository.Setup(r => r.GetById(ticketId))
            .Returns(_expectedTicket);

        var result = _ticketsBusinessLogic.GetTicketById(ticketId);

        Assert.IsNotNull(result);
        Assert.AreEqual(_expectedTicket.Id, result.Id);
        _mockTicketsRepository.Verify(r => r.GetById(ticketId), Times.Once);
    }
}