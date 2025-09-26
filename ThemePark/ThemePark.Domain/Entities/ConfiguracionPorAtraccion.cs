using ThemePark.Enums;

namespace ThemePark.Entities;

public class ConfiguracionPorAtraccion : Configuracion
{
    public override TipoEstrategia Tipo => TipoEstrategia.PuntuacionPorAtraccion;

    public Dictionary<string, int> Valores { get; private set; }

    public ConfiguracionPorAtraccion(Dictionary<string, int> valores)
    {
        Valores = valores ?? new Dictionary<string, int>();
    }
}