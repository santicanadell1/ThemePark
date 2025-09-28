using ThemePark.Entities.Tickets;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic;

public class TicketsBusinessLogic(ITicketsRepository ticketsRepository, IUserRepository userRepository, IEventRepository eventRepository) : ITicketsBusinessLogic
{
    private readonly ITicketsRepository _ticketsRepository = ticketsRepository;
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IEventRepository _eventRepository = eventRepository;

    public Ticket CreateTicket(Ticket ticket)
    {
        ArgumentNullException.ThrowIfNull(ticket);

        if(!_userRepository.ExistsByCodigoIdentificacion(ticket.CodigoIdentificacionUsuario))
        {
            throw new ArgumentException("Usuario no existe", nameof(ticket));
        }

        if(ticket is EventTicket eventTicket && !_eventRepository.Exists(eventTicket.EventoId))
        {
            throw new ArgumentException("Evento no existe", nameof(ticket));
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
