using Moq;
using ThemePark.BusinessLogic.Algorithms;
using ThemePark.BusinessLogic.ScoringStrategy;
using ThemePark.Entities;
using ThemePark.IDataAccess;

namespace ThemePark.TestBusinessLogic.Algorithms;

[TestClass]
public class PuntuacionPorEventoAlgorithmTests
{
    private Mock<IEventRepository> _mockEventRepository = null!;
    private IScoringAlgorithm _algorithm = null!;
    private Visit _testVisit = null!;
    private Attraction _testAttraction = null!;
    private Event _testEvent = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockEventRepository = new Mock<IEventRepository>(MockBehavior.Strict);
        _algorithm = new PuntuacionPorEventoAlgorithm(_mockEventRepository.Object);

        _testAttraction = new Attraction("Montaña Rusa", "montaña rusa", 12, 50, "Emocionante", DateTime.Now, 100);
        _testVisit = new Visit(Guid.NewGuid(), _testAttraction, DateTime.Now);

        _testEvent = new Event
        {
            Id = Guid.NewGuid(),
            Name = "Noche de Dinosaurios",
            Fecha = DateTime.Today,
            Hora = TimeSpan.FromHours(20),
            Aforo = 100,
            CostoAdicional = 10.00m,
            Atracciones = new List<Attraction> { _testAttraction }
        };
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _mockEventRepository.VerifyAll();
    }

    [TestMethod]
    public void CalculatePoints_ShouldReturnMultipliedPoints_WhenVisitDuringEventAndAttractionInEvent()
    {
        var configuration = "{\"eventMultiplier\": 2.0, \"eventName\": \"Noche de Dinosaurios\"}";
        var userVisits = new List<Visit>();

        _mockEventRepository.Setup(r => r.Get(It.IsAny<System.Linq.Expressions.Expression<System.Func<Event, bool>>>()))
                           .Returns(new List<Event> { _testEvent });

        var points = _algorithm.CalculatePoints(_testVisit, configuration, userVisits);

        Assert.AreEqual(200, points);
    }
}
