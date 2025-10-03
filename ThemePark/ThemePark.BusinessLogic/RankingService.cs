using ThemePark.Entities;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic;

public class RankingService(IVisitRepository visitRepository, IScoringStrategyRepository scoringRepository,
                            IUserRepository userRepository, IDateTimeRepository dateTimeRepository,
                            IScoringAlgorithmFactory algorithmFactory, IUserRankingRepository userRankingRepository) : IRankingService
{
    private readonly IVisitRepository _visitRepository = visitRepository;
    private readonly IScoringStrategyRepository _scoringRepository = scoringRepository;
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IDateTimeRepository _dateTimeRepository = dateTimeRepository;
    private readonly IScoringAlgorithmFactory _algorithmFactory = algorithmFactory;
    private readonly IUserRankingRepository _userRankingRepository = userRankingRepository;

    public List<UserRanking> GetDailyRanking()
    {
        try
        {
            Console.WriteLine("[RANKING] GetDailyRanking - START");

            var today = _dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now;
            Console.WriteLine($"[RANKING] Today date: {today.Date}");

            // Primero verificar si ya existe el ranking persistido para hoy
            Console.WriteLine("[RANKING] Checking existing ranking...");
            var existingRanking = _userRankingRepository.GetByDate(today.Date);
            Console.WriteLine($"[RANKING] Existing ranking count: {existingRanking.Count}");

            if(existingRanking.Count != 0)
            {
                Console.WriteLine("[RANKING] Returning existing ranking");
                return existingRanking;
            }

            // Si no existe, calcularlo y persistirlo
            Console.WriteLine("[RANKING] Calculating new ranking...");
            return CalculateAndPersistDailyRanking(today.Date);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[RANKING ERROR] Exception type: {ex.GetType().Name}");
            Console.WriteLine($"[RANKING ERROR] Message: {ex.Message}");
            Console.WriteLine($"[RANKING ERROR] StackTrace: {ex.StackTrace}");
            throw;
        }
    }

    private List<UserRanking> CalculateAndPersistDailyRanking(DateTime date)
    {
        try
        {
            Console.WriteLine($"[RANKING] CalculateAndPersist - Getting visits for date: {date}");
            var visits = _visitRepository.GetVisitsByDate(date);
            Console.WriteLine($"[RANKING] Found {visits.Count} visits");

            Console.WriteLine("[RANKING] Getting active strategy...");
            var activeStrategy = _scoringRepository.GetActiveStrategy();
            Console.WriteLine($"[RANKING] Active strategy: {activeStrategy?.Name ?? "NULL"}");

            if(activeStrategy == null)
            {
                Console.WriteLine("[RANKING] No active strategy, returning empty list");
                return [];
            }

            Console.WriteLine($"[RANKING] Creating algorithm for type: {activeStrategy.Type}");
            var algorithm = _algorithmFactory.CreateAlgorithm(activeStrategy.Type);
            Console.WriteLine($"[RANKING] Algorithm created: {algorithm?.GetType().Name ?? "NULL"}");

            var userPoints = new Dictionary<Guid, int>();

            var visitsList = visits.ToList();
            Console.WriteLine($"[RANKING] Processing {visitsList.Count} visits...");
            foreach(var visit in visitsList)
            {
                Console.WriteLine($"[RANKING] Processing visit - UserId: {visit.UserId}, Attraction: {visit.AttractionName}");
                var userVisits = visitsList.Where(v => v.UserId == visit.UserId).ToList();
                Console.WriteLine($"[RANKING] User has {userVisits.Count} total visits");

                var points = algorithm?.CalculatePoints(visit, activeStrategy.ConfiguracionTyped, userVisits) ?? 0;
                Console.WriteLine($"[RANKING] Calculated points: {points}");

                if(!userPoints.ContainsKey(visit.UserId))
                {
                    userPoints[visit.UserId] = 0;
                }

                userPoints[visit.UserId] += points;
                Console.WriteLine($"[RANKING] User total points now: {userPoints[visit.UserId]}");
            }

            var ranking = new List<UserRanking>();
            var position = 1;

            Console.WriteLine($"[RANKING] Creating ranking entries for {userPoints.Count} users...");
            foreach(var userPoint in userPoints.OrderByDescending(x => x.Value).Take(10))
            {
                Console.WriteLine($"[RANKING] Position {position}: UserId {userPoint.Key}, Points {userPoint.Value}");
                Console.WriteLine($"[RANKING] Getting user by ID: {userPoint.Key}");
                var user = _userRepository.GetById(userPoint.Key);
                Console.WriteLine($"[RANKING] User found: {user?.Nombre ?? "NULL"}");

                if (user == null)
                {
                    Console.WriteLine($"[RANKING ERROR] User with ID {userPoint.Key} not found, skipping...");
                    continue;
                }

                var userRanking = new UserRanking(position++, user, userPoint.Value, date);
                Console.WriteLine("[RANKING] Saving user ranking...");
                _userRankingRepository.Save(userRanking);
                ranking.Add(userRanking);
            }

            Console.WriteLine($"[RANKING] Ranking calculation complete. Total entries: {ranking.Count}");
            return ranking;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[RANKING ERROR] Exception in CalculateAndPersist: {ex.GetType().Name}");
            Console.WriteLine($"[RANKING ERROR] Message: {ex.Message}");
            Console.WriteLine($"[RANKING ERROR] StackTrace: {ex.StackTrace}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"[RANKING ERROR] Inner Exception: {ex.InnerException.Message}");
                Console.WriteLine($"[RANKING ERROR] Inner StackTrace: {ex.InnerException.StackTrace}");
            }

            throw;
        }
    }
}
