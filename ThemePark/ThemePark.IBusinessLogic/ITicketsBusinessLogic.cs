using ThemePark.Entities.Tickets;

namespace ThemePark.IBusinessLogic;

public interface ITicketsBusinessLogic
{
    Ticket CreateTicket(Ticket ticket);
}
