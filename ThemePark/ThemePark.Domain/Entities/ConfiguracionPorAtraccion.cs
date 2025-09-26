using ThemePark.Enums;

namespace ThemePark.Entities;

public class ConfiguracionPorAtraccion : Configuracion
{
    public override TipoEstrategia Tipo => TipoEstrategia.PuntuacionPorAtraccion;

    public Dictionary<string, int> Valores { get; private set; } = new Dictionary<string, int>();
}