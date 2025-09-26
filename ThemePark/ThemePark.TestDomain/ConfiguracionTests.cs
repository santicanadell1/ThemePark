using ThemePark.Entities;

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
}