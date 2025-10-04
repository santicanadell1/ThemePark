using System.ComponentModel.DataAnnotations;
using ThemePark.Models.Enums;

namespace ThemePark.Models.Configuracion;

public class ConfiguracionPorAtraccionDto : ConfiguracionDto
{
    public override TipoAlgoritmoDto Tipo => TipoAlgoritmoDto.PuntuacionPorAtraccion;

    [Required(ErrorMessage = "El campo 'valores' es requerido")]
    public Dictionary<string, int> Valores { get; set; } = [];

    public ConfiguracionPorAtraccionDto()
    {
    }

    public ConfiguracionPorAtraccionDto(Dictionary<string, int> valores)
    {
        Valores = valores;
    }

    public override Entities.Configuracion ToEntity()
    {
        return new Entities.ConfiguracionPorAtraccion(Valores);
    }

    public static ConfiguracionPorAtraccionDto FromEntity(Entities.ConfiguracionPorAtraccion entity)
    {
        return new ConfiguracionPorAtraccionDto(entity.Valores);
    }
}
