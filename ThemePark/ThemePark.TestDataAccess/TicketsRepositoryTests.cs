using Microsoft.EntityFrameworkCore;
using ThemePark.DataAccess;
using ThemePark.DataAccess.Repositories;
using ThemePark.Entities.Tickets;

namespace ThemePark.TestDataAccess;

[TestClass]
public class TicketsRepositoryTests
{
    private ThemeParkDbContext _context = null!;
    private TicketsRepository _repository = null!;
    private GeneralTicket _testTicket = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        var options = new DbContextOptionsBuilder<ThemeParkDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ThemeParkDbContext(options);
        _repository = new TicketsRepository(_context);

        _testTicket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoQR = Guid.NewGuid(),
            FechaVisita = DateTime.Now.AddDays(1),
            UsuarioId = Guid.NewGuid(),
            FechaCompra = DateTime.Now
        };
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _context.Dispose();
        _context = null!;
        _repository = null!;
        _testTicket = null!;
    }

    [TestMethod]
    public void Create_ShouldReturnTicket_WhenValidTicketProvided()
    {
        var result = _repository.Create(_testTicket);

        Assert.IsNotNull(result);
        Assert.AreEqual(_testTicket.Id, result.Id);
        Assert.AreEqual(_testTicket.CodigoQR, result.CodigoQR);
        Assert.AreEqual(_testTicket.UsuarioId, result.UsuarioId);

        var savedTicket = _context.Tickets.FirstOrDefault(t => t.Id == _testTicket.Id);
        Assert.IsNotNull(savedTicket);
        Assert.AreEqual(_testTicket.CodigoQR, savedTicket.CodigoQR);
    }

    [TestMethod]
    public void GetById_ShouldReturnTicket_WhenTicketExists()
    {
        _context.Tickets.Add(_testTicket);
        _context.SaveChanges();

        var result = _repository.GetById(_testTicket.Id);

        Assert.IsNotNull(result);
        Assert.AreEqual(_testTicket.Id, result.Id);
        Assert.AreEqual(_testTicket.CodigoQR, result.CodigoQR);
        Assert.AreEqual(_testTicket.UsuarioId, result.UsuarioId);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void GetById_ShouldThrowException_WhenTicketNotFound()
    {
        var nonExistentId = Guid.NewGuid();

        _repository.GetById(nonExistentId);
    }

    [TestMethod]
    public void GetAll_ShouldReturnAllTickets_WhenTicketsExist()
    {
        var ticket2 = new EventTicket
        {
            Id = Guid.NewGuid(),
            CodigoQR = Guid.NewGuid(),
            FechaVisita = DateTime.Now.AddDays(2),
            UsuarioId = Guid.NewGuid(),
            FechaCompra = DateTime.Now,
            EventoId = Guid.NewGuid()
        };

        _context.Tickets.Add(_testTicket);
        _context.Tickets.Add(ticket2);
        _context.SaveChanges();

        var result = _repository.GetAll();

        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Count);
        Assert.IsTrue(result.Any(t => t.Id == _testTicket.Id));
        Assert.IsTrue(result.Any(t => t.Id == ticket2.Id));
    }
}
