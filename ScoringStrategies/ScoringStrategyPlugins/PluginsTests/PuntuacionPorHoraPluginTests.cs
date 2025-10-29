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

    [TestMethod]
    public void CreateConfigurationFromJson_ShouldDeserializeCorrectly()
    {
        var plugin = new PuntuacionPorHoraPlugin();
        var json = "{\"HourMultipliers\":{\"18\":2.0,\"19\":2.5}}";

        var config = plugin.CreateConfigurationFromJson(json);

        Assert.IsNotNull(config);
        Assert.IsInstanceOfType(config, typeof(ConfiguracionPorHora));
        var porHoraConfig = (ConfiguracionPorHora)config;
        Assert.AreEqual(2, porHoraConfig.HourMultipliers.Count);
        Assert.AreEqual(2.0, porHoraConfig.HourMultipliers[18]);
        Assert.AreEqual(2.5, porHoraConfig.HourMultipliers[19]);
    }

    [TestMethod]
    public void SerializeConfiguration_ShouldSerializeToJsonCorrectly()
    {
        var plugin = new PuntuacionPorHoraPlugin();
        var multipliers = new Dictionary<int, double>
        {
            { 18, 2.0 },
            { 19, 2.5 }
        };
        var config = new ConfiguracionPorHora(multipliers);

        var json = plugin.SerializeConfiguration(config);

        Assert.IsNotNull(json);
        Assert.IsTrue(json.Contains("\"HourMultipliers\""));
        Assert.IsTrue(json.Contains("\"18\""));
        Assert.IsTrue(json.Contains("2.0") || json.Contains("2"));
        Assert.IsTrue(json.Contains("\"19\""));
        Assert.IsTrue(json.Contains("2.5"));
    }

    [TestMethod]
    public void ValidateConfiguration_ShouldReturnTrueForValidConfiguration()
    {
        var plugin = new PuntuacionPorHoraPlugin();
        var multipliers = new Dictionary<int, double>
        {
            { 18, 2.0 },
            { 19, 2.5 }
        };
        var config = new ConfiguracionPorHora(multipliers);

        var isValid = plugin.ValidateConfiguration(config);

        Assert.IsTrue(isValid);
    }

    [TestMethod]
    public void ValidateConfiguration_ShouldReturnFalseForInvalidHourRange()
    {
        var plugin = new PuntuacionPorHoraPlugin();
        var multipliers = new Dictionary<int, double>
        {
            { 25, 2.0 }
        };
        var config = new ConfiguracionPorHora(multipliers);

        var isValid = plugin.ValidateConfiguration(config);

        Assert.IsFalse(isValid);
    }

    [TestMethod]
    public void CreateDefaultConfiguration_ShouldReturnValidConfiguration()
    {
        var plugin = new PuntuacionPorHoraPlugin();

        var config = plugin.CreateDefaultConfiguration();

        Assert.IsNotNull(config);
        Assert.IsInstanceOfType(config, typeof(ConfiguracionPorHora));
        var porHoraConfig = (ConfiguracionPorHora)config;
        Assert.IsTrue(porHoraConfig.HourMultipliers.Count > 0);
    }

    [TestMethod]
    public void GetConfigurationSchema_ShouldReturnSchemaObject()
    {
        var plugin = new PuntuacionPorHoraPlugin();

        var schema = plugin.GetConfigurationSchema();

        Assert.IsNotNull(schema);
    }
}
