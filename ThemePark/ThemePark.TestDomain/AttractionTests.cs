using ThemePark.Entities;
using ThemePark.Exceptions;

namespace ThemePark.TestDomain;

[TestClass]
public class AttractionTests
{
    [TestMethod]
    public void Constructor_ShouldCreateAttraction_WhenValidPropertiesProvided()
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
        Assert.AreEqual(capacidadMaxima, attraction.CapacidadMaxima);
        Assert.AreEqual(descripcion, attraction.Descripcion);
        Assert.AreEqual(fechaCreacion, attraction.FechaCreacion);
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
    public void Constructor_ShouldThrowArgumentException_WhenNombreIsEmpty()
    {
        var exception = Assert.ThrowsException<InvalidAttractionDataException>(() =>
            new Attraction(string.Empty, "montaña rusa", 12, 50, "Descripcion", DateTime.Now));

        Assert.AreEqual("Los datos de la atracción son inválidos: Nombre es requerido", exception.Message);
    }

    [TestMethod]
    public void Constructor_ShouldThrowArgumentException_WhenEdadMinimaIsNegative()
    {
        var exception = Assert.ThrowsException<InvalidAttractionDataException>(() =>
            new Attraction("Test", "montaña rusa", -1, 50, "Descripcion", DateTime.Now));

        Assert.AreEqual("Los datos de la atracción son inválidos: EdadMinima no puede ser '-1'", exception.Message);
    }

    [TestMethod]
    public void Constructor_ShouldThrowArgumentException_WhenCapacidadMaximaIsZeroOrNegative()
    {
        var exception = Assert.ThrowsException<InvalidAttractionDataException>(() =>
            new Attraction("Test", "montaña rusa", 12, 0, "Descripcion", DateTime.Now));

        Assert.AreEqual("Los datos de la atracción son inválidos: CapacidadMaxima no puede ser '0'", exception.Message);
    }

    [TestMethod]
    public void IncrementarAforo_ShouldIncreaseAforoActual_WhenCalled()
    {
        var attraction = new Attraction("Test", "montaña rusa", 12, 50, "Descripcion", DateTime.Now);

        attraction.IncrementarAforo();

        Assert.AreEqual(1, attraction.AforoActual);
    }

    [TestMethod]
    public void IncrementarAforo_ShouldThrowCapacityExceededException_WhenCapacityIsReached()
    {
        var attraction = new Attraction("Test", "montaña rusa", 12, 2, "Descripcion", DateTime.Now);
        attraction.IncrementarAforo();
        attraction.IncrementarAforo();

        var exception = Assert.ThrowsException<CapacityExceededException>(attraction.IncrementarAforo);

        Assert.AreEqual("La atracción 'Test' ha alcanzado su capacidad máxima (2/2)", exception.Message);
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
    public void DecrementarAforo_ShouldThrowInvalidOperationException_WhenAforoIsZero()
    {
        var attraction = new Attraction("Test", "montaña rusa", 12, 50, "Descripcion", DateTime.Now);

        var exception = Assert.ThrowsException<InvalidAttractionDataException>(attraction.DecrementarAforo);

        Assert.AreEqual("No se puede decrementar el aforo cuando está en cero", exception.Message);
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
