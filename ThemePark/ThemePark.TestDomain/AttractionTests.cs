using ThemePark.Entities;
using ThemePark.Exceptions;

namespace ThemePark.TestDomain;

[TestClass]
public class AttractionTests
{
    [TestMethod]
    public void Constructor_ShouldSetBasicProperties_WhenValidPropertiesProvided()
    {
        var nombre = "Montaña Rusa T-Rex";
        var tipo = "montaña rusa";
        var edadMinima = 12;
        var capacidadMaxima = 50;
        var descripcion = "Emocionante montaña rusa temática de dinosaurios";
        var fechaCreacion = new DateTime(2025, 9, 18, 14, 30, 0);

        var attraction = new Attraction(nombre, tipo, edadMinima, capacidadMaxima, descripcion, fechaCreacion);

        Assert.AreEqual(nombre, attraction.Nombre);
        Assert.AreEqual(tipo, attraction.Tipo);
        Assert.AreEqual(edadMinima, attraction.EdadMinima);
    }

    [TestMethod]
    public void Constructor_ShouldSetCapacityAndDescriptionProperties_WhenValidPropertiesProvided()
    {
        var nombre = "Montaña Rusa T-Rex";
        var tipo = "montaña rusa";
        var edadMinima = 12;
        var capacidadMaxima = 50;
        var descripcion = "Emocionante montaña rusa temática de dinosaurios";
        var fechaCreacion = new DateTime(2025, 9, 18, 14, 30, 0);

        var attraction = new Attraction(nombre, tipo, edadMinima, capacidadMaxima, descripcion, fechaCreacion);

        Assert.AreEqual(capacidadMaxima, attraction.CapacidadMaxima);
        Assert.AreEqual(descripcion, attraction.Descripcion);
        Assert.AreEqual(fechaCreacion, attraction.FechaCreacion);
    }

    [TestMethod]
    public void Constructor_ShouldSetDefaultValues_WhenValidPropertiesProvided()
    {
        var nombre = "Montaña Rusa T-Rex";
        var tipo = "montaña rusa";
        var edadMinima = 12;
        var capacidadMaxima = 50;
        var descripcion = "Emocionante montaña rusa temática de dinosaurios";
        var fechaCreacion = new DateTime(2025, 9, 18, 14, 30, 0);

        var attraction = new Attraction(nombre, tipo, edadMinima, capacidadMaxima, descripcion, fechaCreacion);

        Assert.IsNull(attraction.FechaModificacion);
        Assert.AreEqual(0, attraction.AforoActual);
        Assert.IsFalse(attraction.TieneIncidenciaActiva);
    }

    [TestMethod]
    public void Constructor_ShouldSetPoints_WhenPointsValueProvided()
    {
        // Arrange
        var nombre = "Simulador VR";
        var tipo = "simulador";
        var edadMinima = 8;
        var capacidadMaxima = 20;
        var descripcion = "Simulador de realidad virtual";
        var fechaCreacion = DateTime.Now;
        var points = 150;

        // Act
        var attraction = new Attraction(nombre, tipo, edadMinima, capacidadMaxima, descripcion, fechaCreacion, points);

        // Assert
        Assert.AreEqual(points, attraction.Points);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidAttractionDataException))]
    public void Constructor_ShouldThrowArgumentException_WhenNombreIsEmpty()
    {
        new Attraction(string.Empty, "montaña rusa", 12, 50, "Descripcion", DateTime.Now);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidAttractionDataException))]
    public void Constructor_ShouldThrowArgumentException_WhenEdadMinimaIsNegative()
    {
        new Attraction("Test", "montaña rusa", -1, 50, "Descripcion", DateTime.Now);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidAttractionDataException))]
    public void Constructor_ShouldThrowArgumentException_WhenCapacidadMaximaIsZeroOrNegative()
    {
        new Attraction("Test", "montaña rusa", 12, 0, "Descripcion", DateTime.Now);
    }

    [TestMethod]
    public void IncrementarAforo_ShouldIncreaseAforoActual_WhenCalled()
    {
        var attraction = new Attraction("Test", "montaña rusa", 12, 50, "Descripcion", DateTime.Now);

        attraction.IncrementarAforo();

        Assert.AreEqual(1, attraction.AforoActual);
    }

    [TestMethod]
    [ExpectedException(typeof(CapacityExceededException))]
    public void IncrementarAforo_ShouldThrowCapacityExceededException_WhenCapacityIsReached()
    {
        var attraction = new Attraction("Test", "montaña rusa", 12, 2, "Descripcion", DateTime.Now);
        attraction.IncrementarAforo();
        attraction.IncrementarAforo();

        attraction.IncrementarAforo();
    }

    [TestMethod]
    public void DecrementarAforo_ShouldDecreaseAforoActual_WhenAforoIsGreaterThanZero()
    {
        var attraction = new Attraction("Test", "montaña rusa", 12, 50, "Descripcion", DateTime.Now);
        attraction.IncrementarAforo();
        attraction.IncrementarAforo();

        attraction.DecrementarAforo();

        Assert.AreEqual(1, attraction.AforoActual);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidAttractionDataException))]
    public void DecrementarAforo_ShouldThrowInvalidAttractionDataException_WhenAforoIsZero()
    {
        var attraction = new Attraction("Test", "montaña rusa", 12, 50, "Descripcion", DateTime.Now);

        attraction.DecrementarAforo();
    }

    [TestMethod]
    public void ActivarIncidencia_ShouldSetTieneIncidenciaActivaToTrue_WhenCalled()
    {
        var attraction = new Attraction("Test", "montaña rusa", 12, 50, "Descripcion", DateTime.Now);

        attraction.ActivarIncidencia();

        Assert.IsTrue(attraction.TieneIncidenciaActiva);
    }

    [TestMethod]
    public void DesactivarIncidencia_ShouldSetTieneIncidenciaActivaToFalse_WhenCalled()
    {
        var attraction = new Attraction("Test", "montaña rusa", 12, 50, "Descripcion", DateTime.Now);
        attraction.ActivarIncidencia();

        attraction.DesactivarIncidencia();

        Assert.IsFalse(attraction.TieneIncidenciaActiva);
    }
}
