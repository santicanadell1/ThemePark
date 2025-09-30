using ThemePark.Entities;
using ThemePark.Enums;
using ThemePark.Models.Attractions;

namespace ThemePark.TestModels.Attractions;

[TestClass]
public class CapacityInfoModelTests
{
    private CapacityInfoModel _model = null!;

    [TestInitialize]
    public void Setup()
    {
        _model = new CapacityInfoModel();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _model = null!;
    }

    [TestMethod]
    public void CapacityInfoModel_ShouldInitializeWithDefaultValues()
    {
        Assert.AreEqual(0, _model.CapacidadMaxima);
        Assert.AreEqual(0, _model.AforoActual);
        Assert.AreEqual(0, _model.EspaciosDisponibles);
        Assert.AreEqual(0, _model.PorcentajeOcupacion);
    }

    [TestMethod]
    public void CapacityInfoModel_ShouldSetProperties()
    {
        _model.CapacidadMaxima = 100;
        _model.AforoActual = 60;
        _model.EspaciosDisponibles = 40;
        _model.PorcentajeOcupacion = 60.0;

        Assert.AreEqual(100, _model.CapacidadMaxima);
        Assert.AreEqual(60, _model.AforoActual);
        Assert.AreEqual(40, _model.EspaciosDisponibles);
        Assert.AreEqual(60.0, _model.PorcentajeOcupacion);
    }

    [TestMethod]
    public void FromAttraction_ShouldCreateModelFromAttraction()
    {
        var attraction = new Attraction(
            "Montaña Rusa",
            TipoAtraccion.MontañaRusa,
            12,
            50,
            "Una emocionante montaña rusa",
            System.DateTime.Now);
        attraction.IncrementarAforo();
        for(var i = 0; i < 24; i++)
        {
            attraction.IncrementarAforo();
        }

        var model = CapacityInfoModel.FromAttraction(attraction);

        Assert.AreEqual(50, model.CapacidadMaxima);
        Assert.AreEqual(25, model.AforoActual);
        Assert.AreEqual(25, model.EspaciosDisponibles);
        Assert.AreEqual(50.0, model.PorcentajeOcupacion);
    }

    [TestMethod]
    public void FromAttraction_ShouldCalculateCorrectPorcentajeOcupacion()
    {
        var attraction = new Attraction(
            "Torre",
            TipoAtraccion.Espectaculo,
            15,
            30,
            "Torre de caída",
            System.DateTime.Now);
        for(var i = 0; i < 10; i++)
        {
            attraction.IncrementarAforo();
        }

        var model = CapacityInfoModel.FromAttraction(attraction);

        Assert.AreEqual(30, model.CapacidadMaxima);
        Assert.AreEqual(10, model.AforoActual);
        Assert.AreEqual(20, model.EspaciosDisponibles);
        Assert.AreEqual(33.33, model.PorcentajeOcupacion);
    }

    [TestMethod]
    public void FromAttraction_ShouldHandleFullCapacity()
    {
        var attraction = new Attraction(
            "Carrusel",
            TipoAtraccion.ZonaInteractiva,
            3,
            20,
            "Carrusel clásico",
            System.DateTime.Now);
        for(var i = 0; i < 20; i++)
        {
            attraction.IncrementarAforo();
        }

        var model = CapacityInfoModel.FromAttraction(attraction);

        Assert.AreEqual(20, model.CapacidadMaxima);
        Assert.AreEqual(20, model.AforoActual);
        Assert.AreEqual(0, model.EspaciosDisponibles);
        Assert.AreEqual(100.0, model.PorcentajeOcupacion);
    }

    [TestMethod]
    public void FromAttraction_ShouldHandleEmptyCapacity()
    {
        var attraction = new Attraction(
            "Rueda",
            TipoAtraccion.Simulador,
            5,
            40,
            "Rueda de la fortuna",
            System.DateTime.Now);

        var model = CapacityInfoModel.FromAttraction(attraction);

        Assert.AreEqual(40, model.CapacidadMaxima);
        Assert.AreEqual(0, model.AforoActual);
        Assert.AreEqual(40, model.EspaciosDisponibles);
        Assert.AreEqual(0.0, model.PorcentajeOcupacion);
    }
}
