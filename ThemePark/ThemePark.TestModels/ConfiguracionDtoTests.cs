using System.Text.Json.Serialization;
using ThemePark.Entities;
using ThemePark.Enums;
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

    [TestMethod]
    public void ConfiguracionPorAtraccionDto_ShouldHaveValoresProperty()
    {
        var valores = new Dictionary<string, int> { { "montaña rusa", 100 }, { "simulador", 50 } };
        var dto = new ConfiguracionPorAtraccionDto(valores);

        Assert.AreEqual(valores, dto.Valores);
        Assert.AreEqual(100, dto.Valores["montaña rusa"]);
        Assert.AreEqual(50, dto.Valores["simulador"]);
    }

    [TestMethod]
    public void ConfiguracionPorAtraccionDto_ToEntity_ShouldReturnConfiguracionPorAtraccion()
    {
        var valores = new Dictionary<string, int> { { "montaña rusa", 100 }, { "simulador", 50 } };
        var dto = new ConfiguracionPorAtraccionDto(valores);

        var entity = dto.ToEntity();

        Assert.IsInstanceOfType(entity, typeof(ConfiguracionPorAtraccion));
        var configuracionPorAtraccion = (ConfiguracionPorAtraccion)entity;
        Assert.AreEqual(valores, configuracionPorAtraccion.Valores);
        Assert.AreEqual(TipoEstrategia.PuntuacionPorAtraccion, configuracionPorAtraccion.Tipo);
    }

    [TestMethod]
    public void ConfiguracionPorAtraccionDto_FromEntity_ShouldReturnCorrectDto()
    {
        var valores = new Dictionary<string, int> { { "montaña rusa", 100 }, { "simulador", 50 } };
        var entity = new ConfiguracionPorAtraccion(valores);

        var dto = ConfiguracionPorAtraccionDto.FromEntity(entity);

        Assert.IsNotNull(dto);
        Assert.AreEqual(TipoAlgoritmoDto.PuntuacionPorAtraccion, dto.Tipo);
        Assert.AreEqual(valores, dto.Valores);
        Assert.AreEqual(100, dto.Valores["montaña rusa"]);
        Assert.AreEqual(50, dto.Valores["simulador"]);
    }

    [TestMethod]
    public void ConfiguracionPorEventoDto_ShouldHaveCorrectType()
    {
        var dto = new ConfiguracionPorEventoDto();

        Assert.AreEqual(TipoAlgoritmoDto.PuntuacionPorEvento, dto.Tipo);
    }

    [TestMethod]
    public void ConfiguracionPorEventoDto_ShouldHavePuntosAndEventoProperties()
    {
        var puntos = 200;
        var evento = "Noche de Dinosaurios";
        var dto = new ConfiguracionPorEventoDto(puntos, evento);

        Assert.AreEqual(puntos, dto.Puntos);
        Assert.AreEqual(evento, dto.Evento);
        Assert.AreEqual(TipoAlgoritmoDto.PuntuacionPorEvento, dto.Tipo);
    }

    [TestMethod]
    public void ConfiguracionPorEventoDto_ToEntity_ShouldReturnConfiguracionPorEvento()
    {
        var puntos = 200;
        var evento = "Noche de Dinosaurios";
        var dto = new ConfiguracionPorEventoDto(puntos, evento);

        var entity = dto.ToEntity();

        Assert.IsInstanceOfType(entity, typeof(ConfiguracionPorEvento));
        var configuracionPorEvento = (ConfiguracionPorEvento)entity;
        Assert.AreEqual(puntos, configuracionPorEvento.Puntos);
        Assert.AreEqual(evento, configuracionPorEvento.Evento);
        Assert.AreEqual(TipoEstrategia.PuntuacionPorEvento, configuracionPorEvento.Tipo);
    }

    [TestMethod]
    public void ConfiguracionPorEventoDto_FromEntity_ShouldReturnCorrectDto()
    {
        var puntos = 200;
        var evento = "Noche de Dinosaurios";
        var entity = new ConfiguracionPorEvento(puntos, evento);

        var dto = ConfiguracionPorEventoDto.FromEntity(entity);

        Assert.IsNotNull(dto);
        Assert.AreEqual(TipoAlgoritmoDto.PuntuacionPorEvento, dto.Tipo);
        Assert.AreEqual(puntos, dto.Puntos);
        Assert.AreEqual(evento, dto.Evento);
    }

    [TestMethod]
    public void ConfiguracionPorComboDto_ShouldHaveCorrectType()
    {
        var dto = new ConfiguracionPorComboDto();

        Assert.AreEqual(TipoAlgoritmoDto.PuntuacionCombo, dto.Tipo);
    }

    [TestMethod]
    public void ConfiguracionPorComboDto_ShouldHaveComboProperties()
    {
        var ventanaMinutos = 15;
        var bonusMultiplicador = 2;
        var minimoAtracciones = 3;
        var dto = new ConfiguracionPorComboDto(ventanaMinutos, bonusMultiplicador, minimoAtracciones);

        Assert.AreEqual(ventanaMinutos, dto.VentanaTemporalMinutos);
        Assert.AreEqual(bonusMultiplicador, dto.BonusMultiplicador);
        Assert.AreEqual(minimoAtracciones, dto.MinimoAtracciones);
        Assert.AreEqual(TipoAlgoritmoDto.PuntuacionCombo, dto.Tipo);
    }

    [TestMethod]
    public void ConfiguracionPorComboDto_ToEntity_ShouldReturnConfiguracionPorCombo()
    {
        var ventanaMinutos = 15;
        var bonusMultiplicador = 2;
        var minimoAtracciones = 3;
        var dto = new ConfiguracionPorComboDto(ventanaMinutos, bonusMultiplicador, minimoAtracciones);

        var entity = dto.ToEntity();

        Assert.IsInstanceOfType(entity, typeof(ConfiguracionPorCombo));
        var configuracionPorCombo = (ConfiguracionPorCombo)entity;
        Assert.AreEqual(ventanaMinutos, configuracionPorCombo.VentanaTemporalMinutos);
        Assert.AreEqual(bonusMultiplicador, configuracionPorCombo.BonusMultiplicador);
        Assert.AreEqual(minimoAtracciones, configuracionPorCombo.MinimoAtracciones);
        Assert.AreEqual(TipoEstrategia.PuntuacionCombo, configuracionPorCombo.Tipo);
    }

    [TestMethod]
    public void ConfiguracionPorComboDto_FromEntity_ShouldReturnCorrectDto()
    {
        var ventanaMinutos = 15;
        var bonusMultiplicador = 2;
        var minimoAtracciones = 3;
        var entity = new ConfiguracionPorCombo(ventanaMinutos, bonusMultiplicador, minimoAtracciones);

        var dto = ConfiguracionPorComboDto.FromEntity(entity);

        Assert.IsNotNull(dto);
        Assert.AreEqual(TipoAlgoritmoDto.PuntuacionCombo, dto.Tipo);
        Assert.AreEqual(ventanaMinutos, dto.VentanaTemporalMinutos);
        Assert.AreEqual(bonusMultiplicador, dto.BonusMultiplicador);
        Assert.AreEqual(minimoAtracciones, dto.MinimoAtracciones);
    }

    [TestMethod]
    public void ConfiguracionDto_ShouldHaveJsonDerivedTypeAttributes()
    {
        var type = typeof(ConfiguracionDto);
        var jsonPolymorphicAttribute = type.GetCustomAttributes(typeof(JsonPolymorphicAttribute), false).FirstOrDefault() as JsonPolymorphicAttribute;
        var jsonDerivedTypeAttributes = type.GetCustomAttributes(typeof(JsonDerivedTypeAttribute), false).Cast<JsonDerivedTypeAttribute>().ToArray();

        Assert.IsNotNull(jsonPolymorphicAttribute);
        Assert.AreEqual("tipo", jsonPolymorphicAttribute.TypeDiscriminatorPropertyName);
        Assert.AreEqual(3, jsonDerivedTypeAttributes.Length);

        var derivedTypes = jsonDerivedTypeAttributes.Select(attr => attr.DerivedType).ToList();
        Assert.IsTrue(derivedTypes.Contains(typeof(ConfiguracionPorAtraccionDto)));
        Assert.IsTrue(derivedTypes.Contains(typeof(ConfiguracionPorEventoDto)));
        Assert.IsTrue(derivedTypes.Contains(typeof(ConfiguracionPorComboDto)));
    }
}
