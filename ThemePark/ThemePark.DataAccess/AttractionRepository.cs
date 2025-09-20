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
        throw new NotImplementedException();
    }

    public Attraction GetByName(string nombre)
    {
        throw new NotImplementedException();
    }

    public void Delete(string nombre)
    {
        throw new NotImplementedException();
    }
}