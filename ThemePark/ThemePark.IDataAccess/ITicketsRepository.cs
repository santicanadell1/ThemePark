using ThemePark.Entities.Tickets;

namespace ThemePark.IDataAccess;

public interface ITicketsRepository
{
    Ticket Create(Ticket ticket);
    Ticket GetById(Guid id);
    List<Ticket> GetAll();
}
