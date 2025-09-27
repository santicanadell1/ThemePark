using ThemePark.Models.Enums;

namespace ThemePark.Models.Configuracion;

public class ConfiguracionPorComboDto : ConfiguracionDto
{
    public override TipoAlgoritmoDto Tipo => TipoAlgoritmoDto.PuntuacionCombo;

    public int VentanaTemporalMinutos { get; set; }
    public int BonusMultiplicador { get; set; }
    public int MinimoAtracciones { get; set; }

    public ConfiguracionPorComboDto()
    {
    }

    public ConfiguracionPorComboDto(int ventanaTemporalMinutos, int bonusMultiplicador, int minimoAtracciones)
    {
        VentanaTemporalMinutos = ventanaTemporalMinutos;
        BonusMultiplicador = bonusMultiplicador;
        MinimoAtracciones = minimoAtracciones;
    }

    public override Entities.Configuracion ToEntity()
    {
        return new Entities.ConfiguracionPorCombo(VentanaTemporalMinutos, BonusMultiplicador, MinimoAtracciones);
    }

    public static ConfiguracionPorComboDto FromEntity(Entities.ConfiguracionPorCombo entity)
    {
        return new ConfiguracionPorComboDto(entity.VentanaTemporalMinutos, entity.BonusMultiplicador, entity.MinimoAtracciones);
    }
}
