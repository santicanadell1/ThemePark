using Microsoft.EntityFrameworkCore;
using ThemePark.DataAccess;
using ThemePark.DataAccess.Repositories;
using ThemePark.Entities;

namespace ThemePark.TestDataAccess;

[TestClass]
public class IncidentRepositoryTests
{
    private ThemeParkDbContext _context = null!;
    private IncidentRepository _repository = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        var options = new DbContextOptionsBuilder<ThemeParkDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ThemeParkDbContext(options);
        _repository = new IncidentRepository(_context);
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _context.Dispose();
        _context = null!;
        _repository = null!;
    }

    [TestMethod]
    public void Save_ShouldReturnIncident_WhenValidIncidentProvided()
    {
        var incident = new Incident("Montaña Rusa", "Falla en motor", DateTime.Now);

        var result = _repository.Save(incident);

        Assert.IsNotNull(result);
        Assert.AreEqual(incident.Id, result.Id);
        Assert.AreEqual(incident.AttractionName, result.AttractionName);
        Assert.AreEqual(incident.Descripcion, result.Descripcion);
        Assert.IsTrue(result.IsActive);
    }

    [TestMethod]
    public void GetById_ShouldReturnIncident_WhenIncidentExists()
    {
        var incident = new Incident("Montaña Rusa", "Falla en motor", DateTime.Now);
        _repository.Save(incident);

        var result = _repository.GetById(incident.Id);

        Assert.IsNotNull(result);
        Assert.AreEqual(incident.Id, result.Id);
        Assert.AreEqual(incident.AttractionName, result.AttractionName);
    }
}