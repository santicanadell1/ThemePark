using ThemePark.Enums;

namespace ThemePark.Entities;

public class ConfiguracionPorAtraccion : Configuracion
{
    public override TipoEstrategia Tipo => TipoEstrategia.PuntuacionPorAtraccion;
}