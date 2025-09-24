using ThemePark.Entities.Tickets;

namespace ThemePark.TestDomain.TicketsTests;

[TestClass]
public class EventTicketTests
{
    [TestMethod]
    public void EventTicket_ShouldInheritFromTicket()
    {
        var ticket = new EventTicket();
        Assert.IsInstanceOfType(ticket, typeof(Ticket));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void EventTicket_ShouldThrowException_WhenEventoIdIsEmpty()
    {
        var ticket = new EventTicket();
        ticket.EventoId = Guid.Empty;
    }
}
