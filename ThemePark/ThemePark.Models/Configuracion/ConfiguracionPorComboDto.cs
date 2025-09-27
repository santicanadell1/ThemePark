using ThemePark.Models.Enums;

namespace ThemePark.Models.Configuracion;

public class ConfiguracionPorComboDto : ConfiguracionDto
{
    public override TipoAlgoritmoDto Tipo => TipoAlgoritmoDto.PuntuacionCombo;

    public override Entities.Configuracion ToEntity()
    {
        throw new NotImplementedException();
    }
}
