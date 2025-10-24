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

    [TestMethod]
    public void GetMultiplierForHour_ShouldReturnConfiguredMultiplier()
    {
        var multipliers = new Dictionary<int, double>
        {
            { 18, 2.0 },
            { 19, 2.5 }
        };

        var config = new ConfiguracionPorHora(multipliers);

        Assert.AreEqual(2.0, config.GetMultiplierForHour(18));
        Assert.AreEqual(2.5, config.GetMultiplierForHour(19));
    }

    [TestMethod]
    public void GetMultiplierForHour_ShouldReturnOneForUnconfiguredHour()
    {
        var multipliers = new Dictionary<int, double>
        {
            { 18, 2.0 }
        };

        var config = new ConfiguracionPorHora(multipliers);

        Assert.AreEqual(1.0, config.GetMultiplierForHour(10));
        Assert.AreEqual(1.0, config.GetMultiplierForHour(15));
    }
}
