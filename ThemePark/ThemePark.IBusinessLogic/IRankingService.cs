using ThemePark.Models.Scoring;

namespace ThemePark.IBusinessLogic;

public interface IRankingService
{
    List<RankingResponseModel> GetDailyRanking();
}
