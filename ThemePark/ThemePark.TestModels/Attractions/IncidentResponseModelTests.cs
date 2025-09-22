using ThemePark.Models.Attractions;

namespace ThemePark.TestModels.Attractions;

[TestClass]
public class IncidentResponseModelTests
{
    private IncidentResponseModel _model = null!;

    [TestInitialize]
    public void Setup()
    {
        _model = new IncidentResponseModel();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _model = null!;
    }

    [TestMethod]
    public void IncidentResponseModel_ShouldInitializeWithDefaultValues()
    {
        Assert.AreEqual(string.Empty, _model.Id);
        Assert.AreEqual(string.Empty, _model.Atraccion);
        Assert.AreEqual(string.Empty, _model.Descripcion);
        Assert.AreEqual(string.Empty, _model.FechaCreacion);
        Assert.AreEqual(string.Empty, _model.Estado);
    }

    [TestMethod]
    public void IncidentResponseModel_ShouldSetProperties()
    {
        _model.Id = "INC001";
        _model.Atraccion = "Montaña Rusa";
        _model.Descripcion = "Problema técnico en el sistema de seguridad";
        _model.FechaCreacion = "2025-01-15T09:30:00";
        _model.Estado = "Activa";

        Assert.AreEqual("INC001", _model.Id);
        Assert.AreEqual("Montaña Rusa", _model.Atraccion);
        Assert.AreEqual("Problema técnico en el sistema de seguridad", _model.Descripcion);
        Assert.AreEqual("2025-01-15T09:30:00", _model.FechaCreacion);
        Assert.AreEqual("Activa", _model.Estado);
    }

    [TestMethod]
    public void FromIncidentData_ShouldCreateModelFromData()
    {
        var incidentId = "INC002";
        var atraccionNombre = "Torre de Caída";
        var descripcion = "Falla en el sistema hidráulico";
        var fechaCreacion = new System.DateTime(2025, 2, 10, 14, 45, 30);

        var model = IncidentResponseModel.FromIncidentData(incidentId, atraccionNombre, descripcion, fechaCreacion);

        Assert.AreEqual("INC002", model.Id);
        Assert.AreEqual("Torre de Caída", model.Atraccion);
        Assert.AreEqual("Falla en el sistema hidráulico", model.Descripcion);
        Assert.AreEqual("2025-02-10T14:45:30", model.FechaCreacion);
        Assert.AreEqual("Activa", model.Estado);
    }

    [TestMethod]
    public void FromIncidentData_ShouldFormatDateCorrectly()
    {
        var incidentId = "INC003";
        var atraccionNombre = "Carrusel";
        var descripcion = "Motor sobrecalentado";
        var fechaCreacion = new System.DateTime(2025, 12, 25, 8, 5, 0);

        var model = IncidentResponseModel.FromIncidentData(incidentId, atraccionNombre, descripcion, fechaCreacion);

        Assert.AreEqual("2025-12-25T08:05:00", model.FechaCreacion);
        Assert.AreEqual("Activa", model.Estado);
    }
}
