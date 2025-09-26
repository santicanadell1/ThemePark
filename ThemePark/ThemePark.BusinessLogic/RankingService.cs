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
    private readonly IUserRankingRepository _userRankingRepository;

    public RankingService(IVisitRepository visitRepository, IScoringStrategyRepository scoringRepository,
                         IUserRepository userRepository, IDateTimeRepository dateTimeRepository,
                         IScoringAlgorithmFactory algorithmFactory, IUserRankingRepository userRankingRepository)
    {
        _visitRepository = visitRepository;
        _scoringRepository = scoringRepository;
        _userRepository = userRepository;
        _dateTimeRepository = dateTimeRepository;
        _algorithmFactory = algorithmFactory;
        _userRankingRepository = userRankingRepository;
    }

    public List<UserRanking> GetDailyRanking()
    {
        var today = _dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now;

        // Primero verificar si ya existe el ranking persistido para hoy
        var existingRanking = _userRankingRepository.GetByDate(today.Date);
        if (existingRanking.Any())
        {
            return existingRanking;
        }

        // Si no existe, calcularlo y persistirlo
        return CalculateAndPersistDailyRanking(today.Date);
    }

    private List<UserRanking> CalculateAndPersistDailyRanking(DateTime date)
    {
        var visits = _visitRepository.GetVisitsByDate(date);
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
            var userRanking = new UserRanking(position++, user, userPoint.Value, date);
            _userRankingRepository.Save(userRanking);
            ranking.Add(userRanking);
        }

        return ranking;
    }
}