using ThemePark.Domain.Entities;
using ThemePark.IDataAccess;

namespace ThemePark.DataAccess;

public class AttractionRepository : IAttractionRepository
{
    private readonly ThemeParkDbContext _context;

    public AttractionRepository(ThemeParkDbContext context)
    {
        _context = context;
    }

    public bool ExistsByName(string nombre)
    {
        return _context.Attractions.Any(a => a.Nombre == nombre);
    }

    public void Save(Attraction attraction)
    {
        var existing = _context.Attractions.Find(attraction.Nombre);
        if (existing == null)
        {
            _context.Attractions.Add(attraction);
        }
        else
        {
            _context.Entry(existing).CurrentValues.SetValues(attraction);
        }
        _context.SaveChanges();
    }

    public Attraction GetByName(string nombre)
    {
        return _context.Attractions.First(a => a.Nombre == nombre);
    }

    public void Delete(string nombre)
    {
        var attraction = _context.Attractions.First(a => a.Nombre == nombre);
        _context.Attractions.Remove(attraction);
        _context.SaveChanges();
    }
}