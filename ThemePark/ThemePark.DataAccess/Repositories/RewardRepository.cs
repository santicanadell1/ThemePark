using ThemePark.Entities;
using ThemePark.IDataAccess;

namespace ThemePark.DataAccess.Repositories;

public class RewardRepository(ThemeParkDbContext context) : IRewardRepository
{
    private readonly ThemeParkDbContext _context = context;

    public bool ExistsByName(string nombre)
    {
        return _context.Rewards.Any(r => r.Nombre == nombre);
    }

    public void Save(Reward reward)
    {
        var existing = _context.Rewards.Find(reward.Id);
        if (existing == null)
        {
            _context.Rewards.Add(reward);
        }
        else
        {
            _context.Entry(existing).CurrentValues.SetValues(reward);
        }

        _context.SaveChanges();
    }

    public Reward? GetById(int id)
    {
        throw new NotImplementedException();
    }

    public List<Reward> GetAll()
    {
        throw new NotImplementedException();
    }

    public void Delete(int id)
    {
        throw new NotImplementedException();
    }
}
