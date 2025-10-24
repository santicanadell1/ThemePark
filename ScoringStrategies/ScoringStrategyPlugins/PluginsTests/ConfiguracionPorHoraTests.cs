using Microsoft.VisualStudio.TestTools.UnitTesting;
using ScoringStrategyPlugins;
using ThemePark.Entities;

namespace PluginsTests;

[TestClass]
public class ConfiguracionPorHoraTests
{
    [TestMethod]
    public void ConfiguracionPorHora_ShouldInheritFromConfiguracion()
    {
        var config = new ConfiguracionPorHora();
        Assert.IsInstanceOfType(config, typeof(Configuracion));
    }
}
