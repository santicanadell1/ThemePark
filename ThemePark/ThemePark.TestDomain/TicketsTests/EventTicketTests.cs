using ThemePark.Entities;

namespace ThemePark.TestDomain;

[TestClass]
public class EventTicketTests
{
    [TestMethod]
    public void EventTicket_ShouldInheritFromTicket()
    {
        var ticket = new EventTicket();
        Assert.IsInstanceOfType(ticket, typeof(Ticket));
    }
}