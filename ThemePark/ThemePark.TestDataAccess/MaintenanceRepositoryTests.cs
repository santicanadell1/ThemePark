using Microsoft.EntityFrameworkCore;
using ThemePark.DataAccess;
using ThemePark.DataAccess.Repositories;
using ThemePark.Entities;

namespace ThemePark.TestDataAccess;

[TestClass]
public class MaintenanceRepositoryTests
{
    private ThemeParkDbContext _context = null!;
    private MaintenanceRepository _repository = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        var options = new DbContextOptionsBuilder<ThemeParkDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ThemeParkDbContext(options);
        _repository = new MaintenanceRepository(_context);
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _context.Dispose();
        _context = null!;
        _repository = null!;
    }

    [TestMethod]
    public void Save_ShouldReturnMaintenance_WhenValidMaintenanceProvided()
    {
        var maintenance = new Maintenance("Montaña Rusa", DateTime.Now.AddDays(1), new TimeSpan(10, 0, 0), 120, "Mantenimiento preventivo");

        var result = _repository.Save(maintenance);

        Assert.IsNotNull(result);
        Assert.AreEqual(maintenance.Id, result.Id);
        Assert.AreEqual(maintenance.AttractionName, result.AttractionName);
    }
}
