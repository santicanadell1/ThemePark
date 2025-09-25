using ThemePark.DataAccess;
using ThemePark.Entities.Tickets;
using ThemePark.IDataAccess;

namespace ThemePark.DataAccess.Repositories;

public class TicketsRepository : ITicketsRepository
{
    private readonly ThemeParkDbContext _context;

    public TicketsRepository(ThemeParkDbContext context)
    {
        _context = context;
    }

    public Ticket Create(Ticket ticket)
    {
        _context.Tickets.Add(ticket);
        _context.SaveChanges();
        return ticket;
    }

    public Ticket GetById(Guid id)
    {
        throw new NotImplementedException();
    }

    public List<Ticket> GetAll()
    {
        throw new NotImplementedException();
    }
}