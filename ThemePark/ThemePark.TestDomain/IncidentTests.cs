using ThemePark.Entities;

namespace ThemePark.TestDomain;

[TestClass]
public class IncidentTests
{
    [TestMethod]
    public void Constructor_ShouldCreateIncident_WhenValidParametersProvided()
    {
        var attractionName = "Montaña Rusa";
        var descripcion = "Falla en motor principal";
        var fechaCreacion = new DateTime(2025, 9, 29, 10, 30, 0);

        var incident = new Incident(attractionName, descripcion, fechaCreacion);

        Assert.AreNotEqual(Guid.Empty, incident.Id);
        Assert.AreEqual(attractionName, incident.AttractionName);
        Assert.AreEqual(descripcion, incident.Descripcion);
        Assert.AreEqual(fechaCreacion, incident.FechaCreacion);
        Assert.IsNull(incident.FechaResolucion);
        Assert.IsTrue(incident.IsActive);
    }
}