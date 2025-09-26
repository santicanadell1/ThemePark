using ThemePark.Entities;
using ThemePark.Enums;

namespace ThemePark.TestDomain;

[TestClass]
public class ConfiguracionTests
{
    [TestMethod]
    public void Configuracion_ShouldBeAbstractClass()
    {
        var configuracionType = typeof(Configuracion);

        Assert.IsTrue(configuracionType.IsAbstract, "Configuracion should be an abstract class");
    }

    [TestMethod]
    public void Configuracion_ShouldHaveTipoProperty()
    {
        var configuracionType = typeof(Configuracion);
        var tipoProperty = configuracionType.GetProperty("Tipo");

        Assert.IsNotNull(tipoProperty, "Configuracion should have a Tipo property");
        Assert.AreEqual(typeof(TipoEstrategia), tipoProperty.PropertyType, "Tipo property should be of type TipoEstrategia");
        Assert.IsTrue(tipoProperty.GetGetMethod()?.IsAbstract == true, "Tipo property should be abstract");
    }

    [TestMethod]
    public void ConfiguracionPorAtraccion_ShouldInheritFromConfiguracion()
    {
        var configuracionPorAtraccionType = typeof(ConfiguracionPorAtraccion);

        Assert.IsTrue(configuracionPorAtraccionType.IsSubclassOf(typeof(Configuracion)), "ConfiguracionPorAtraccion should inherit from Configuracion");
    }
}