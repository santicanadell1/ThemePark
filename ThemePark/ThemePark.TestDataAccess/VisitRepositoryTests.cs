using Microsoft.EntityFrameworkCore;
using ThemePark.DataAccess;
using ThemePark.DataAccess.Repositories;
using ThemePark.Entities;

namespace ThemePark.TestDataAccess;

[TestClass]
public class VisitRepositoryTests
{
    private ThemeParkDbContext _context = null!;
    private VisitRepository _repository = null!;
    private Visit _testVisit = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        var options = new DbContextOptionsBuilder<ThemeParkDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ThemeParkDbContext(options);
        _repository = new VisitRepository(_context);

        _testVisit = new Visit(Guid.NewGuid(), "Montaña Rusa", DateTime.Now);
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _context.Dispose();
        _context = null!;
        _repository = null!;
        _testVisit = null!;
    }

    [TestMethod]
    public void Save_ShouldReturnVisit_WhenValidVisitProvided()
    {
        var result = _repository.Save(_testVisit);

        Assert.IsNotNull(result);
        Assert.AreEqual(_testVisit.Id, result.Id);
        Assert.AreEqual(_testVisit.UserId, result.UserId);
        Assert.AreEqual(_testVisit.AttractionName, result.AttractionName);
        Assert.AreEqual(_testVisit.EntryTime, result.EntryTime);
        Assert.IsTrue(result.IsActive);
    }
}
