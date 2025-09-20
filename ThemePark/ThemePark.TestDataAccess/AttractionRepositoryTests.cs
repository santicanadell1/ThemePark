using ThemePark.DataAccess;
using ThemePark.DataAccess.Utils;
using ThemePark.Domain.Entities;

namespace ThemePark.TestDataAccess;

[TestClass]
public class AttractionRepositoryTests
{
    private readonly ThemeParkDbContext _context = DbContextBuilder.BuildTestDbContext();
    private readonly AttractionRepository _repository;

    public AttractionRepositoryTests()
    {
        _repository = new AttractionRepository(_context);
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
    public void ExistsByName_ShouldReturnFalse_WhenAttractionDoesNotExist()
    {
        var nombre = "Atraccion Inexistente";

        bool result = _repository.ExistsByName(nombre);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void Save_ShouldStoreAttraction_WhenValidAttractionProvided()
    {
        var attraction = new Attraction("Montaña Rusa", "montaña rusa", 12, 50, "Emocionante", DateTime.Now);

        _repository.Save(attraction);

        bool exists = _repository.ExistsByName("Montaña Rusa");
        Assert.IsTrue(exists);
    }
}