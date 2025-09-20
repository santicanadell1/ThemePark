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

    [TestMethod]
    public void GetByName_ShouldReturnAttraction_WhenAttractionExists()
    {
        var originalAttraction = new Attraction("Simulador", "simulador", 8, 30, "Tecnología avanzada", DateTime.Now);
        _repository.Save(originalAttraction);

        Attraction result = _repository.GetByName("Simulador");

        Assert.AreEqual("Simulador", result.Nombre);
        Assert.AreEqual("simulador", result.Tipo);
        Assert.AreEqual(8, result.EdadMinima);
        Assert.AreEqual(30, result.CapacidadMaxima);
        Assert.AreEqual("Tecnología avanzada", result.Descripcion);
    }

    [TestMethod]
    public void Delete_ShouldRemoveAttraction_WhenAttractionExists()
    {
        var attraction = new Attraction("Casa Embrujada", "terror", 16, 20, "Experiencia aterradora", DateTime.Now);
        _repository.Save(attraction);

        _repository.Delete("Casa Embrujada");

        bool exists = _repository.ExistsByName("Casa Embrujada");
        Assert.IsFalse(exists);
    }
}