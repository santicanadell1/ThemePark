using ThemePark.Entities;
using ThemePark.IDataAccess;

namespace ThemePark.DataAccess.Repositories;

public class UserRankingRepository : IUserRankingRepository
{
    private readonly ThemeParkDbContext _context;

    public UserRankingRepository(ThemeParkDbContext context)
    {
        _context = context;
    }

    public UserRanking Save(UserRanking userRanking)
    {
        _context.UserRankings.Add(userRanking);
        _context.SaveChanges();
        return userRanking;
    }

    public UserRanking Update(UserRanking userRanking)
    {
        throw new NotImplementedException();
    }

    public List<UserRanking> GetByDate(DateTime date)
    {
        throw new NotImplementedException();
    }

    public void DeleteByDate(DateTime date)
    {
        throw new NotImplementedException();
    }
}