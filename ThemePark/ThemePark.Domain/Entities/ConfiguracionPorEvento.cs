using ThemePark.Enums;

namespace ThemePark.Entities;

public class ConfiguracionPorEvento : Configuracion
{
    public override TipoEstrategia Tipo => TipoEstrategia.PuntuacionPorEvento;

    public int Puntos { get; private set; }
    public string Evento { get; private set; } = string.Empty;
}