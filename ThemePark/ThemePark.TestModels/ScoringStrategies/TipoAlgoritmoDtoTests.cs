using ThemePark.Models.Enums;

namespace ThemePark.TestModels.ScoringStrategies;

[TestClass]
public class TipoAlgoritmoDtoTests
{
    [TestMethod]
    public void TipoAlgoritmoDto_ShouldHaveThreeValues()
    {
        var values = Enum.GetValues<TipoAlgoritmoDto>();

        Assert.AreEqual(3, values.Length);
        Assert.IsTrue(values.Contains(TipoAlgoritmoDto.PuntuacionPorAtraccion));
        Assert.IsTrue(values.Contains(TipoAlgoritmoDto.PuntuacionCombo));
        Assert.IsTrue(values.Contains(TipoAlgoritmoDto.PuntuacionPorEvento));
    }
}
