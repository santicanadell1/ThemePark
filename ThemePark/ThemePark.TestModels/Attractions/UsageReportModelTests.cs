using ThemePark.Models.Attractions;

namespace ThemePark.TestModels.Attractions;

[TestClass]
public class UsageReportModelTests
{
    [TestMethod]
    public void UsageReportModel_ShouldInitializeWithDefaultValues()
    {
        var model = new UsageReportModel();

        Assert.AreEqual(string.Empty, model.AtraccionNombre);
        Assert.AreEqual(0, model.CantidadVisitas);
    }
}