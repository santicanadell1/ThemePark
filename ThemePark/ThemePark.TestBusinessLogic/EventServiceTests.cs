using Moq;
using ThemePark.BusinessLogic;
using ThemePark.Entities;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.TestBusinessLogic;

[TestClass]
public class EventServiceTests
{
    private Mock<IEventRepository> _mockRepository = null!;
    private IEventsService _service = null!;
    private Event _testEvent = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockRepository = new Mock<IEventRepository>(MockBehavior.Strict);
        _service = new EventService(_mockRepository.Object);

        _testEvent = new Event
        {
            Id = Guid.NewGuid(),
            Name = "Evento Test",
            Fecha = DateTime.Today.AddDays(1),
            Hora = new TimeSpan(20, 0, 0),
            Aforo = 100,
            CostoAdicional = 50.0m
        };
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _mockRepository.VerifyAll();
    }

    [TestMethod]
    public void GetAllEvents_ShouldReturnAllEventsFromRepository()
    {
        var expectedEvents = new List<Event> { _testEvent };
        _mockRepository.Setup(r => r.GetAll()).Returns(expectedEvents);

        var result = _service.GetAllEvents();

        Assert.AreEqual(1, ((List<object>)result).Count);
        _mockRepository.Verify(r => r.GetAll(), Times.Once);
    }

    [TestMethod]
    public void GetEventById_ShouldReturnSpecificEventFromRepository()
    {
        var eventId = _testEvent.Id.ToString();
        _mockRepository.Setup(r => r.GetById(_testEvent.Id)).Returns(_testEvent);

        var result = _service.GetEventById(eventId);

        Assert.AreEqual(_testEvent, result);
        _mockRepository.Verify(r => r.GetById(_testEvent.Id), Times.Once);
    }
}
