using ThemePark.Entities.Tickets;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic;

public class TicketsBusinessLogic(ITicketsRepository ticketsRepository, IUserRepository userRepository) : ITicketsBusinessLogic
{
    private readonly ITicketsRepository _ticketsRepository = ticketsRepository;
    private readonly IUserRepository _userRepository = userRepository;

    public Ticket CreateTicket(Ticket ticket)
    {
        ArgumentNullException.ThrowIfNull(ticket);

        if (!_userRepository.Exists(ticket.UsuarioId))
        {
            throw new ArgumentException("Usuario no existe", nameof(ticket));
        }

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
