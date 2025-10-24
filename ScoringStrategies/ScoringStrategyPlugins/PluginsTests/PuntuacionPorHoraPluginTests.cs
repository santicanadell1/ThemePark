using Microsoft.VisualStudio.TestTools.UnitTesting;
using ScoringStrategyPlugins;
using ThemePark.IBusinessLogic;

namespace PluginsTests;

[TestClass]
public class PuntuacionPorHoraPluginTests
{
    [TestMethod]
    public void PuntuacionPorHoraPlugin_ShouldImplementIScoringStrategyPlugin()
    {
        var plugin = new PuntuacionPorHoraPlugin();
        Assert.IsInstanceOfType(plugin, typeof(IScoringStrategyPlugin));
    }
}
