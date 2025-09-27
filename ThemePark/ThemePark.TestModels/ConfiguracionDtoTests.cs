using ThemePark.Entities;
using ThemePark.Models.Configuracion;
using ThemePark.Models.Enums;

namespace ThemePark.TestModels;

[TestClass]
public class ConfiguracionDtoTests
{
    [TestMethod]
    public void ConfiguracionPorAtraccionDto_ShouldHaveCorrectType()
    {
        var dto = new ConfiguracionPorAtraccionDto();

        Assert.AreEqual(TipoAlgoritmoDto.PuntuacionPorAtraccion, dto.Tipo);
    }
}