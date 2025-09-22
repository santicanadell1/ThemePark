using ThemePark.Entities;
using ThemePark.Models.Attractions;

namespace ThemePark.TestModels.Attractions;

[TestClass]
public class VisitResponseModelTests
{
    private VisitResponseModel _model = null!;

    [TestInitialize]
    public void Setup()
    {
        _model = new VisitResponseModel();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _model = null!;
    }

    [TestMethod]
    public void VisitResponseModel_ShouldInitializeWithDefaultValues()
    {
        Assert.AreEqual(string.Empty, _model.Id);
        Assert.AreEqual(string.Empty, _model.UserId);
        Assert.AreEqual(string.Empty, _model.AttractionName);
        Assert.AreEqual(string.Empty, _model.EntryTime);
        Assert.IsNull(_model.ExitTime);
        Assert.IsFalse(_model.IsActive);
    }

    [TestMethod]
    public void VisitResponseModel_ShouldSetProperties()
    {
        var visitId = Guid.NewGuid().ToString();
        var userId = Guid.NewGuid().ToString();

        _model.Id = visitId;
        _model.UserId = userId;
        _model.AttractionName = "Montaña Rusa";
        _model.EntryTime = "2025-01-15T10:30:00";
        _model.ExitTime = "2025-01-15T10:45:00";
        _model.IsActive = true;

        Assert.AreEqual(visitId, _model.Id);
        Assert.AreEqual(userId, _model.UserId);
        Assert.AreEqual("Montaña Rusa", _model.AttractionName);
        Assert.AreEqual("2025-01-15T10:30:00", _model.EntryTime);
        Assert.AreEqual("2025-01-15T10:45:00", _model.ExitTime);
        Assert.IsTrue(_model.IsActive);
    }

    [TestMethod]
    public void FromVisit_ShouldCreateModelFromActiveVisit()
    {
        var userId = Guid.NewGuid();
        var entryTime = new System.DateTime(2025, 1, 15, 10, 30, 0);
        var visit = new Visit(userId, "Torre de Caída", entryTime);

        var model = VisitResponseModel.FromVisit(visit);

        Assert.AreEqual(visit.Id.ToString(), model.Id);
        Assert.AreEqual(userId.ToString(), model.UserId);
        Assert.AreEqual("Torre de Caída", model.AttractionName);
        Assert.AreEqual("2025-01-15T10:30:00", model.EntryTime);
        Assert.IsNull(model.ExitTime);
        Assert.IsTrue(model.IsActive);
    }

    [TestMethod]
    public void FromVisit_ShouldCreateModelFromCompletedVisit()
    {
        var userId = Guid.NewGuid();
        var entryTime = new System.DateTime(2025, 1, 15, 14, 0, 0);
        var exitTime = new System.DateTime(2025, 1, 15, 14, 20, 0);

        var visit = new Visit(userId, "Carrusel", entryTime);
        visit.MarkExit(exitTime);

        var model = VisitResponseModel.FromVisit(visit);

        Assert.AreEqual(visit.Id.ToString(), model.Id);
        Assert.AreEqual(userId.ToString(), model.UserId);
        Assert.AreEqual("Carrusel", model.AttractionName);
        Assert.AreEqual("2025-01-15T14:00:00", model.EntryTime);
        Assert.AreEqual("2025-01-15T14:20:00", model.ExitTime);
        Assert.IsFalse(model.IsActive);
    }

    [TestMethod]
    public void FromVisit_ShouldHandleNullExitTime()
    {
        var userId = Guid.NewGuid();
        var entryTime = new System.DateTime(2025, 2, 20, 16, 15, 30);

        var visit = new Visit(userId, "Río Aventura", entryTime);

        var model = VisitResponseModel.FromVisit(visit);

        Assert.AreEqual(visit.Id.ToString(), model.Id);
        Assert.AreEqual(userId.ToString(), model.UserId);
        Assert.AreEqual("Río Aventura", model.AttractionName);
        Assert.AreEqual("2025-02-20T16:15:30", model.EntryTime);
        Assert.IsNull(model.ExitTime);
        Assert.IsTrue(model.IsActive);
    }
}
