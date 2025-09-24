using ThemePark.Entities.Tickets;

namespace ThemePark.TestDomain.TicketsTests;

[TestClass]
public class TicketTests
{
    [TestMethod]
    public void Ticket_ShouldBeAbstractClass()
    {
        var ticketType = typeof(Ticket);

        Assert.IsTrue(ticketType.IsAbstract);
    }

    [TestMethod]
    public void Ticket_ShouldHaveRequiredProperties()
    {
        var ticketType = typeof(Ticket);

        Assert.IsNotNull(ticketType.GetProperty("Id"));
        Assert.IsNotNull(ticketType.GetProperty("CodigoQR"));
        Assert.IsNotNull(ticketType.GetProperty("FechaVisita"));
        Assert.IsNotNull(ticketType.GetProperty("UsuarioId"));
        Assert.IsNotNull(ticketType.GetProperty("FechaCompra"));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Ticket_ShouldThrowException_WhenUsuarioIdIsEmpty()
    {
        var ticket = new GeneralTicket();
        ticket.UsuarioId = Guid.Empty;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Ticket_ShouldThrowException_WhenFechaVisitaIsInPast()
    {
        var ticket = new GeneralTicket();
        ticket.FechaVisita = DateTime.Now.AddDays(-1);
    }
}
