using ThemePark.Models.Enums;

namespace ThemePark.Models.Configuracion;

public class ConfiguracionPorEventoDto : ConfiguracionDto
{
    public override TipoAlgoritmoDto Tipo => TipoAlgoritmoDto.PuntuacionPorEvento;

    public override Entities.Configuracion ToEntity()
    {
        throw new NotImplementedException();
    }
}
