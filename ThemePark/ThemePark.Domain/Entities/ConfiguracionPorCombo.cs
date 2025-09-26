using ThemePark.Enums;

namespace ThemePark.Entities;

public class ConfiguracionPorCombo : Configuracion
{
    public override TipoEstrategia Tipo => TipoEstrategia.PuntuacionCombo;

    public int VentanaTemporalMinutos { get; private set; }
    public int BonusMultiplicador { get; private set; }
    public int MinimoAtracciones { get; private set; }
}