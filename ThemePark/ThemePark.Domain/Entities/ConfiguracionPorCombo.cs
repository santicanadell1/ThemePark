using ThemePark.Enums;

namespace ThemePark.Entities;

public class ConfiguracionPorCombo : Configuracion
{
    public override TipoEstrategia Tipo => TipoEstrategia.PuntuacionCombo;
}