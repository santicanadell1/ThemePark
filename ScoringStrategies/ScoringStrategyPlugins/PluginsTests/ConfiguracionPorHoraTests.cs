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

    [TestMethod]
    public void ConfiguracionPorHora_ShouldAcceptHourMultipliers()
    {
        var multipliers = new Dictionary<int, double>
        {
            { 18, 2.0 },
            { 19, 2.5 },
            { 20, 3.0 }
        };

        var config = new ConfiguracionPorHora(multipliers);

        Assert.IsNotNull(config.HourMultipliers);
        Assert.AreEqual(3, config.HourMultipliers.Count);
        Assert.AreEqual(2.0, config.HourMultipliers[18]);
    }
}
