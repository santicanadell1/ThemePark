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

    [TestMethod]
    public void FromDictionary_ShouldCreateListFromDictionary()
    {
        var usageData = new Dictionary<string, int>
        {
            { "Montaña Rusa", 50 },
            { "Torre de Caída", 30 },
            { "Carrusel", 20 }
        };

        var result = UsageReportModel.FromDictionary(usageData);

        Assert.AreEqual(3, result.Count);
        Assert.IsTrue(result.Any(r => r.AtraccionNombre == "Montaña Rusa" && r.CantidadVisitas == 50));
        Assert.IsTrue(result.Any(r => r.AtraccionNombre == "Torre de Caída" && r.CantidadVisitas == 30));
        Assert.IsTrue(result.Any(r => r.AtraccionNombre == "Carrusel" && r.CantidadVisitas == 20));
    }
}
