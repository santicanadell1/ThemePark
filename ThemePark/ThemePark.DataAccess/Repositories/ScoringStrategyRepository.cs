using ThemePark.Entities;
using ThemePark.IDataAccess;

namespace ThemePark.DataAccess.Repositories;

public class ScoringStrategyRepository(ThemeParkDbContext context) : IScoringStrategyRepository
{
    private readonly ThemeParkDbContext _context = context;

    public ScoringStrategy Add(ScoringStrategy scoringStrategy)
    {
        _context.ScoringStrategies.Add(scoringStrategy);
        _context.SaveChanges();
        return scoringStrategy;
    }

    public ScoringStrategy Update(ScoringStrategy scoringStrategy)
    {
        throw new NotImplementedException();
    }

    public ScoringStrategy GetById(Guid id)
    {
        throw new NotImplementedException();
    }

    public List<ScoringStrategy> GetAll()
    {
        return _context.ScoringStrategies.ToList();
    }

    public List<ScoringStrategy> GetAllActive()
    {
        throw new NotImplementedException();
    }

    public ScoringStrategy? GetActiveStrategy()
    {
        throw new NotImplementedException();
    }

    public bool Delete(Guid id)
    {
        throw new NotImplementedException();
    }

    public bool ExistsByName(string name)
    {
        throw new NotImplementedException();
    }
}
