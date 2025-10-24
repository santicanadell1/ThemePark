using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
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

    [TestMethod]
    public void PuntuacionPorHoraPlugin_ShouldHaveCorrectMetadata()
    {
        var plugin = new PuntuacionPorHoraPlugin();

        Assert.AreEqual("Puntuación por Hora", plugin.StrategyName);
        Assert.AreEqual("PuntuacionPorHora", plugin.StrategyTypeIdentifier);
        Assert.IsFalse(string.IsNullOrEmpty(plugin.Description));
    }

    [TestMethod]
    public void CreateAlgorithm_ShouldReturnPuntuacionPorHoraAlgorithm()
    {
        var plugin = new PuntuacionPorHoraPlugin();
        var serviceProvider = new Mock<IServiceProvider>();

        var algorithm = plugin.CreateAlgorithm(serviceProvider.Object);

        Assert.IsNotNull(algorithm);
        Assert.IsInstanceOfType(algorithm, typeof(PuntuacionPorHoraAlgorithm));
    }
}
