using ThemePark.Entities;
using ThemePark.Models.Attractions;

namespace ThemePark.TestModels.Attractions;

[TestClass]
public class AttractionResponseModelTests
{
    private AttractionResponseModel _model = null!;

    [TestInitialize]
    public void Setup()
    {
        _model = new AttractionResponseModel();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _model = null!;
    }

    [TestMethod]
    public void AttractionResponseModel_ShouldInitializeWithDefaultValues()
    {
        Assert.AreEqual(string.Empty, _model.Nombre);
        Assert.AreEqual(string.Empty, _model.Tipo);
        Assert.AreEqual(0, _model.EdadMinima);
        Assert.AreEqual(0, _model.CapacidadMaxima);
        Assert.AreEqual(string.Empty, _model.Descripcion);
        Assert.AreEqual(string.Empty, _model.FechaCreacion);
        Assert.IsNull(_model.FechaModificacion);
    }

    [TestMethod]
    public void AttractionResponseModel_ShouldSetProperties()
    {
        _model.Nombre = "Montaña Rusa";
        _model.Tipo = "Adrenalina";
        _model.EdadMinima = 12;
        _model.CapacidadMaxima = 20;
        _model.Descripcion = "Una emocionante montaña rusa";
        _model.FechaCreacion = "2025-01-01T10:00:00";
        _model.FechaModificacion = "2025-01-02T11:00:00";

        Assert.AreEqual("Montaña Rusa", _model.Nombre);
        Assert.AreEqual("Adrenalina", _model.Tipo);
        Assert.AreEqual(12, _model.EdadMinima);
        Assert.AreEqual(20, _model.CapacidadMaxima);
        Assert.AreEqual("Una emocionante montaña rusa", _model.Descripcion);
        Assert.AreEqual("2025-01-01T10:00:00", _model.FechaCreacion);
        Assert.AreEqual("2025-01-02T11:00:00", _model.FechaModificacion);
    }

    [TestMethod]
    public void FromAttraction_ShouldCreateModelFromAttraction()
    {
        var attraction = new Attraction
        {
            Nombre = "Torre de Caída",
            Tipo = "Extrema",
            EdadMinima = 15,
            CapacidadMaxima = 10,
            Descripcion = "Una torre de caída libre",
            FechaCreacion = new DateTime(2025, 1, 1, 10, 0, 0),
            FechaModificacion = new DateTime(2025, 1, 2, 11, 0, 0)
        };

        var model = AttractionResponseModel.FromAttraction(attraction);

        Assert.AreEqual("Torre de Caída", model.Nombre);
        Assert.AreEqual("Extrema", model.Tipo);
        Assert.AreEqual(15, model.EdadMinima);
        Assert.AreEqual(10, model.CapacidadMaxima);
        Assert.AreEqual("Una torre de caída libre", model.Descripcion);
        Assert.AreEqual("2025-01-01T10:00:00", model.FechaCreacion);
        Assert.AreEqual("2025-01-02T11:00:00", model.FechaModificacion);
    }

    [TestMethod]
    public void FromAttraction_ShouldHandleNullFechaModificacion()
    {
        var attraction = new Attraction
        {
            Nombre = "Carrusel",
            Tipo = "Familiar",
            EdadMinima = 3,
            CapacidadMaxima = 30,
            Descripcion = "Un carrusel clásico",
            FechaCreacion = new DateTime(2025, 1, 1, 10, 0, 0),
            FechaModificacion = null
        };

        var model = AttractionResponseModel.FromAttraction(attraction);

        Assert.AreEqual("Carrusel", model.Nombre);
        Assert.AreEqual("Familiar", model.Tipo);
        Assert.AreEqual(3, model.EdadMinima);
        Assert.AreEqual(30, model.CapacidadMaxima);
        Assert.AreEqual("Un carrusel clásico", model.Descripcion);
        Assert.AreEqual("2025-01-01T10:00:00", model.FechaCreacion);
        Assert.IsNull(model.FechaModificacion);
    }
}