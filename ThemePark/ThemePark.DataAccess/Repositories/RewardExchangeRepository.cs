using ThemePark.Entities;
using ThemePark.IDataAccess;

namespace ThemePark.DataAccess.Repositories;

public class RewardExchangeRepository(ThemeParkDbContext context) : IRewardExchangeRepository
{
    private readonly ThemeParkDbContext _context = context;

    public void Save(RewardExchange exchange)
    {
        _ = _context;
        throw new NotImplementedException();
    }

    public List<RewardExchange> GetByUserId(Guid userId)
    {
        _ = _context;
        throw new NotImplementedException();
    }
}
