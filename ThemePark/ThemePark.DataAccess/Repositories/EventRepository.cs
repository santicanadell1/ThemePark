using System.Linq.Expressions;
using ThemePark.Entities;
using ThemePark.IDataAccess;

namespace ThemePark.DataAccess.Repositories;

public class EventRepository : IEventRepository
{
    private readonly ThemeParkDbContext _context;

    public EventRepository(ThemeParkDbContext context)
    {
        _context = context;
    }

    public Event Add(Event evento)
    {
        _context.Events.Add(evento);
        _context.SaveChanges();
        return evento;
    }

    public Event Update(Event evento)
    {
        throw new NotImplementedException();
    }

    public Event GetById(Guid id)
    {
        throw new NotImplementedException();
    }

    public List<Event> GetAll()
    {
        throw new NotImplementedException();
    }

    public bool ExistsByName(string name)
    {
        throw new NotImplementedException();
    }

    public void Delete(Guid id)
    {
        throw new NotImplementedException();
    }

    public List<Event> Get(Expression<Func<Event, bool>> predicate)
    {
        throw new NotImplementedException();
    }
}