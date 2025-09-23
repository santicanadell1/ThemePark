using Microsoft.EntityFrameworkCore;
using ThemePark.DataAccess;
using ThemePark.DataAccess.Repositories;
using ThemePark.Entities;

namespace ThemePark.TestDataAccess;

[TestClass]
public class SessionRepositoryTests
{
    private ThemeParkDbContext _context = null!;
    private SessionRepository _repository = null!;
    private Session _testSession = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        var options = new DbContextOptionsBuilder<ThemeParkDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ThemeParkDbContext(options);
        _repository = new SessionRepository(_context);

        _testSession = new Session
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Token = "test-token-123",
            CreatedAt = DateTime.Now,
            ExpirationDate = DateTime.Now.AddHours(1)
        };
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _context.Dispose();
    }

    [TestMethod]
    public void Add_ShouldAddSessionToDatabase()
    {
        _repository.Add(_testSession);

        var savedSession = _context.Sessions.FirstOrDefault(s => s.Id == _testSession.Id);
        Assert.IsNotNull(savedSession);
        Assert.AreEqual(_testSession.Token, savedSession.Token);
    }
}
