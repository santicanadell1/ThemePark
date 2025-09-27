using ThemePark.Models.Enums;

namespace ThemePark.Models.Configuracion;

public class ConfiguracionPorAtraccionDto : ConfiguracionDto
{
    public override TipoAlgoritmoDto Tipo => TipoAlgoritmoDto.PuntuacionPorAtraccion;

    public Dictionary<string, int> Valores { get; set; } = new();

    public ConfiguracionPorAtraccionDto()
    {
    }

    public ConfiguracionPorAtraccionDto(Dictionary<string, int> valores)
    {
        Valores = valores;
    }

    public override Entities.Configuracion ToEntity()
    {
        throw new NotImplementedException();
    }
}
