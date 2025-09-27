using ThemePark.Models.Enums;

namespace ThemePark.Models.Configuracion;

public class ConfiguracionPorAtraccionDto : ConfiguracionDto
{
    public override TipoAlgoritmoDto Tipo => TipoAlgoritmoDto.PuntuacionPorAtraccion;
    public override Entities.Configuracion ToEntity()
    {
        throw new NotImplementedException();
    }
}
