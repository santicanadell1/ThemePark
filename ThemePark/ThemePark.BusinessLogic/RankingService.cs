using ThemePark.Entities;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic;

public class RankingService : IRankingService
{
    private readonly IVisitRepository _visitRepository;
    private readonly IScoringStrategyRepository _scoringRepository;
    private readonly IUserRepository _userRepository;
    private readonly IDateTimeRepository _dateTimeRepository;
    private readonly IScoringAlgorithmFactory _algorithmFactory;

    public RankingService(IVisitRepository visitRepository, IScoringStrategyRepository scoringRepository,
                         IUserRepository userRepository, IDateTimeRepository dateTimeRepository, IScoringAlgorithmFactory algorithmFactory)
    {
        _visitRepository = visitRepository;
        _scoringRepository = scoringRepository;
        _userRepository = userRepository;
        _dateTimeRepository = dateTimeRepository;
        _algorithmFactory = algorithmFactory;
    }

    public List<UserRanking> GetDailyRanking()
    {
        var today = _dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now;
        var visits = _visitRepository.GetVisitsByDate(today.Date);
        var activeStrategy = _scoringRepository.GetActiveStrategy();

        if (activeStrategy == null)
        {
            return new List<UserRanking>();
        }

        var algorithm = _algorithmFactory.CreateAlgorithm(activeStrategy.Type);
        var userPoints = new Dictionary<Guid, int>();

        foreach (var visit in visits)
        {
            var userVisits = visits.Where(v => v.UserId == visit.UserId).ToList();
            var points = algorithm.CalculatePoints(visit, activeStrategy.Configuration, userVisits);

            if (!userPoints.ContainsKey(visit.UserId))
            {
                userPoints[visit.UserId] = 0;
            }

            userPoints[visit.UserId] += points;
        }

        var ranking = new List<UserRanking>();
        var position = 1;

        foreach (var userPoint in userPoints.OrderByDescending(x => x.Value).Take(10))
        {
            var user = _userRepository.GetById(userPoint.Key);
            ranking.Add(new UserRanking(position++, user, userPoint.Value, today.Date));
        }

        return ranking;
    }
}