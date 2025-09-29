using ThemePark.Entities;
using ThemePark.IDataAccess;

namespace ThemePark.DataAccess.Repositories;

public class VisitRepository(ThemeParkDbContext context) : IVisitRepository
{
    private readonly ThemeParkDbContext _context = context;

    public Visit Save(Visit visit)
    {
        _context.Visits.Add(visit);
        _context.SaveChanges();
        return visit;
    }

    public Visit Update(Visit visit)
    {
        _context.Visits.Update(visit);
        _context.SaveChanges();
        return visit;
    }

    public Visit GetById(Guid visitId)
    {
        var visit = _context.Visits.FirstOrDefault(v => v.Id == visitId);
        if(visit == null)
        {
            throw new ArgumentException($"Visit con ID {visitId} no encontrada", nameof(visitId));
        }

        return visit;
    }

    public List<Visit> GetByUserId(Guid userId)
    {
        return _context.Visits.Where(v => v.UserId == userId).ToList();
    }

    public List<Visit> GetActiveVisitsByAttraction(string attractionName)
    {
        return _context.Visits
            .Where(v => v.AttractionName == attractionName && v.IsActive)
            .ToList();
    }

    public Visit? GetActiveVisitByUserAndAttraction(Guid userId, string attractionName)
    {
        return _context.Visits
            .FirstOrDefault(v => v.UserId == userId && v.AttractionName == attractionName && v.IsActive);
    }

    public List<Visit> GetVisitsByDate(DateTime date)
    {
        return _context.Visits
            .Where(v => v.EntryTime.Date == date.Date)
            .ToList();
    }

    public List<Visit> GetVisitsByDateRange(DateTime fechaInicio, DateTime fechaFin)
    {
        return _context.Visits
            .Where(v => v.EntryTime.Date >= fechaInicio.Date && v.EntryTime.Date <= fechaFin.Date)
            .ToList();
    }
}
