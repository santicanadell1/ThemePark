using ThemePark.DataAccess;
using ThemePark.DataAccess.Repositories;
using ThemePark.DataAccess.Utils;
using ThemePark.Entities;

namespace ThemePark.TestDataAccess;

[TestClass]
public class RewardExchangeRepositoryTests
{
    private readonly ThemeParkDbContext _context = DbContextBuilder.BuildTestDbContext();
    private readonly RewardExchangeRepository _repository;

    public RewardExchangeRepositoryTests()
    {
        _repository = new RewardExchangeRepository(_context);
    }

    [TestInitialize]
    public void Setup()
    {
        _context.Database.EnsureCreated();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }

    [TestMethod]
    public void Save_ShouldStoreRewardExchange_WhenValidExchangeProvided()
    {
        var userId = Guid.NewGuid();
        var exchange = new RewardExchange(1, userId, 500, 1000);

        _repository.Save(exchange);

        var exchanges = _repository.GetByUserId(userId);
        Assert.AreEqual(1, exchanges.Count);
    }
}
