using Microsoft.VisualStudio.TestTools.UnitTesting;
using ScoringStrategyPlugins;
using ThemePark.IBusinessLogic;

namespace PluginsTests;

[TestClass]
public class PuntuacionPorHoraAlgorithmTests
{
    [TestMethod]
    public void PuntuacionPorHoraAlgorithm_ShouldImplementIScoringAlgorithm()
    {
        var algorithm = new PuntuacionPorHoraAlgorithm();
        Assert.IsInstanceOfType(algorithm, typeof(IScoringAlgorithm));
    }
}
