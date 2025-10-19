using ThemePark.Entities;
using ThemePark.IDataAccess;

namespace ThemePark.DataAccess.Repositories;

public class SessionRepository(ThemeParkDbContext context) : ISessionRepository
{
    private readonly ThemeParkDbContext _context = context;

    public void Add(Session session)
    {
        _context.Sessions.Add(session);
        _context.SaveChanges();
    }

    public Session? GetByToken(string token)
    {
        return _context.Sessions.FirstOrDefault(s => s.Token == token);
    }

    public Guid GetCurrentUserId()
    {
        throw new NotImplementedException("GetCurrentUserId will be implemented in DataAccess branch");
    }
}
