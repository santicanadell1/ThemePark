using ThemePark.Enums;

namespace ThemePark.Entities;

public class ConfiguracionPorEvento : Configuracion
{
    public override TipoEstrategia Tipo => TipoEstrategia.PuntuacionPorEvento;
}