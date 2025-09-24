using ThemePark.Models.Tickets;

namespace ThemePark.IBusinessLogic;

public interface ITicketsBusinessLogic
{
    TicketResponseModel CreateTicket(CreateTicketRequest request);
}
