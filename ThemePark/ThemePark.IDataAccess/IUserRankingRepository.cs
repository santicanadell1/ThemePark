using ThemePark.Entities;

namespace ThemePark.IDataAccess;

public interface IUserRankingRepository
{
    UserRanking Save(UserRanking userRanking);
    UserRanking Update(UserRanking userRanking);
    List<UserRanking> GetByDate(DateTime date);
    void DeleteByDate(DateTime date);
}
