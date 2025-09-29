using ThemePark.Entities;
using ThemePark.IDataAccess;

namespace ThemePark.DataAccess.Repositories;

public class IncidentRepository(ThemeParkDbContext context) : IIncidentRepository
{
    private readonly ThemeParkDbContext _context = context;

    public Incident Save(Incident incident)
    {
        _context.Incidents.Add(incident);
        _context.SaveChanges();
        return incident;
    }

    public Incident GetById(Guid id)
    {
        return _context.Incidents.FirstOrDefault(i => i.Id == id)!;
    }

    public List<Incident> GetActiveByAttractionName(string attractionName)
    {
        return _context.Incidents
            .Where(i => i.AttractionName == attractionName && i.IsActive)
            .ToList();
    }

    public Incident Update(Incident incident)
    {
        _context.Incidents.Update(incident);
        _context.SaveChanges();
        return incident;
    }
}
