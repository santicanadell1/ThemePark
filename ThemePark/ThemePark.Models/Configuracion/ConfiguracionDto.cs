using System.Text.Json.Serialization;
using ThemePark.Entities;
using ThemePark.Models.Enums;

namespace ThemePark.Models.Configuracion;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "tipo")]
[JsonDerivedType(typeof(ConfiguracionPorAtraccionDto), typeDiscriminator: "PuntuacionPorAtraccion")]
public abstract class ConfiguracionDto
{
    public abstract TipoAlgoritmoDto Tipo { get; }

    public abstract Entities.Configuracion ToEntity();

    public static ConfiguracionDto FromEntity(Entities.Configuracion configuracion)
    {
        return configuracion switch
        {
            ConfiguracionPorAtraccion porAtraccion => ConfiguracionPorAtraccionDto.FromEntity(porAtraccion),
            _ => throw new ArgumentException($"Tipo de configuración no soportado: {configuracion.GetType()}")
        };
    }
}
