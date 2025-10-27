using Microsoft.VisualStudio.TestTools.UnitTesting;
using ScoringStrategyPlugins;
using ThemePark.Entities;

namespace PluginsTests;

[TestClass]
public class PuntuacionPorHoraEndToEndTests
{
    [TestMethod]
    public void EndToEnd_CompletePluginWorkflow_ShouldCalculatePointsCorrectly()
    {
        // Arrange: Crear el plugin
        var plugin = new PuntuacionPorHoraPlugin();

        // Arrange: Crear configuración desde JSON (simulando API request)
        var configJson = "{\"HourMultipliers\":{\"18\":2.0,\"19\":2.5,\"20\":2.0}}";
        var config = plugin.CreateConfigurationFromJson(configJson);

        // Arrange: Validar configuración
        var isValid = plugin.ValidateConfiguration(config);
        Assert.IsTrue(isValid, "La configuración debe ser válida");

        // Arrange: Crear algoritmo
        var algorithm = plugin.CreateAlgorithm(null!);

        // Arrange: Crear visita a las 19h
        var visitTime = new DateTime(2024, 10, 24, 19, 30, 0);
        var attraction = new Attraction(
            "Montaña Rusa",
            ThemePark.Enums.TipoAtraccion.MontañaRusa,
            12,
            50,
            "Descripción",
            DateTime.Now,
            100);
        var visit = new Visit(Guid.NewGuid(), attraction, visitTime);
        var userVisits = new List<Visit>();

        // Act: Calcular puntos
        var points = algorithm.CalculatePoints(visit, config, userVisits);

        // Assert: Verificar que se aplicó el multiplicador correcto
        // Puntos base: 100, Multiplicador hora 19: 2.5, Resultado esperado: 250
        Assert.AreEqual(250, points);
    }

    [TestMethod]
    public void EndToEnd_SerializeAndDeserialize_ShouldMaintainConfiguration()
    {
        // Arrange: Crear el plugin
        var plugin = new PuntuacionPorHoraPlugin();

        // Arrange: Crear configuración inicial
        var originalConfig = new ConfiguracionPorHora(new Dictionary<int, double>
        {
            { 18, 1.5 },
            { 19, 2.0 },
            { 20, 2.5 }
        });

        // Act: Serializar
        var json = plugin.SerializeConfiguration(originalConfig);

        // Act: Deserializar
        var deserializedConfig = plugin.CreateConfigurationFromJson(json);

        // Assert: Verificar que la configuración deserializada es equivalente
        Assert.IsInstanceOfType(deserializedConfig, typeof(ConfiguracionPorHora));
        var typedConfig = (ConfiguracionPorHora)deserializedConfig;
        Assert.AreEqual(3, typedConfig.HourMultipliers.Count);
        Assert.AreEqual(1.5, typedConfig.HourMultipliers[18]);
        Assert.AreEqual(2.0, typedConfig.HourMultipliers[19]);
        Assert.AreEqual(2.5, typedConfig.HourMultipliers[20]);
    }

    [TestMethod]
    public void EndToEnd_DefaultConfiguration_ShouldBeValidAndUsable()
    {
        // Arrange: Crear el plugin
        var plugin = new PuntuacionPorHoraPlugin();

        // Act: Obtener configuración por defecto
        var defaultConfig = plugin.CreateDefaultConfiguration();

        // Assert: Validar que la configuración por defecto es válida
        var isValid = plugin.ValidateConfiguration(defaultConfig);
        Assert.IsTrue(isValid, "La configuración por defecto debe ser válida");

        // Act: Usar la configuración por defecto para calcular puntos
        var algorithm = plugin.CreateAlgorithm(null!);
        var visitTime = new DateTime(2024, 10, 24, 19, 0, 0);
        var attraction = new Attraction(
            "Montaña Rusa",
            ThemePark.Enums.TipoAtraccion.MontañaRusa,
            12,
            50,
            "Descripción",
            DateTime.Now,
            100);
        var visit = new Visit(Guid.NewGuid(), attraction, visitTime);
        var userVisits = new List<Visit>();

        var points = algorithm.CalculatePoints(visit, defaultConfig, userVisits);

        // Assert: Verificar que se calculan puntos correctamente
        // Hora 19 tiene multiplicador 2.0 en config por defecto
        Assert.AreEqual(200, points);
    }

    [TestMethod]
    public void EndToEnd_HourWithoutMultiplier_ShouldUseDefaultMultiplierOfOne()
    {
        // Arrange
        var plugin = new PuntuacionPorHoraPlugin();
        var configJson = "{\"HourMultipliers\":{\"18\":2.0}}";
        var config = plugin.CreateConfigurationFromJson(configJson);
        var algorithm = plugin.CreateAlgorithm(null!);

        // Arrange: Crear visita a las 10h (sin multiplicador configurado)
        var visitTime = new DateTime(2024, 10, 24, 10, 0, 0);
        var attraction = new Attraction(
            "Simulador",
            ThemePark.Enums.TipoAtraccion.Simulador,
            5,
            20,
            "Descripción",
            DateTime.Now,
            50);
        var visit = new Visit(Guid.NewGuid(), attraction, visitTime);
        var userVisits = new List<Visit>();

        // Act
        var points = algorithm.CalculatePoints(visit, config, userVisits);

        // Assert: Debe usar multiplicador 1.0 por defecto
        Assert.AreEqual(50, points);
    }

    [TestMethod]
    public void EndToEnd_MultipleVisitsAtDifferentHours_ShouldApplyCorrectMultipliers()
    {
        // Arrange
        var plugin = new PuntuacionPorHoraPlugin();
        var configJson = "{\"HourMultipliers\":{\"18\":1.5,\"19\":2.0,\"20\":2.5}}";
        var config = plugin.CreateConfigurationFromJson(configJson);
        var algorithm = plugin.CreateAlgorithm(null!);

        var attraction = new Attraction(
            "Montaña Rusa",
            ThemePark.Enums.TipoAtraccion.MontañaRusa,
            12,
            50,
            "Descripción",
            DateTime.Now,
            100);

        // Visit at 18h
        var visit18 = new Visit(Guid.NewGuid(), attraction, new DateTime(2024, 10, 24, 18, 0, 0));
        var points18 = algorithm.CalculatePoints(visit18, config, new List<Visit>());

        // Visit at 19h
        var visit19 = new Visit(Guid.NewGuid(), attraction, new DateTime(2024, 10, 24, 19, 0, 0));
        var points19 = algorithm.CalculatePoints(visit19, config, new List<Visit>());

        // Visit at 20h
        var visit20 = new Visit(Guid.NewGuid(), attraction, new DateTime(2024, 10, 24, 20, 0, 0));
        var points20 = algorithm.CalculatePoints(visit20, config, new List<Visit>());

        // Assert
        Assert.AreEqual(150, points18); // 100 * 1.5
        Assert.AreEqual(200, points19); // 100 * 2.0
        Assert.AreEqual(250, points20); // 100 * 2.5
    }
}
