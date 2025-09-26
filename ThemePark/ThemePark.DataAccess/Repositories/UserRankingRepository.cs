using Microsoft.EntityFrameworkCore;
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
        return _context.UserRankings
            .Where(ur => ur.Fecha.Date == date.Date)
            .Include(ur => ur.Usuario)
            .OrderBy(ur => ur.Posicion)
            .ToList();
    }

    public void DeleteByDate(DateTime date)
    {
        var rankingsToDelete = _context.UserRankings
            .Where(ur => ur.Fecha.Date == date.Date)
            .ToList();

        _context.UserRankings.RemoveRange(rankingsToDelete);
        _context.SaveChanges();
    }
}