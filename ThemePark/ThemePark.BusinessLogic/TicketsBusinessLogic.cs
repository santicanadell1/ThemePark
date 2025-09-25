using ThemePark.Entities.Tickets;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic;

public class TicketsBusinessLogic : ITicketsBusinessLogic
{
    private readonly ITicketsRepository _ticketsRepository;

    public TicketsBusinessLogic(ITicketsRepository ticketsRepository)
    {
        _ticketsRepository = ticketsRepository;
    }

    public Ticket CreateTicket(Ticket ticket)
    {
        ArgumentNullException.ThrowIfNull(ticket);
        return _ticketsRepository.Create(ticket);
    }

    public Ticket GetTicketById(Guid id)
    {
        return _ticketsRepository.GetById(id);
    }

    public List<Ticket> GetAllTickets()
    {
        return _ticketsRepository.GetAll();
    }
}