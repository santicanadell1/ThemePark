using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using ThemePark.Enums;
using ThemePark.Models.Configuracion;
using ThemePark.Models.Enums;

namespace ThemePark.Models.ScoringStrategy;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public class CreateScoringStrategyDto
{
    [Required(ErrorMessage = "El campo 'name' es requerido")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El campo 'description' es requerido")]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El campo 'algorithm' es requerido")]
    [EnumDataType(typeof(TipoAlgoritmoDto), ErrorMessage = "El campo 'algorithm' debe ser un valor válido")]
    public TipoAlgoritmoDto Algoritmo { get; set; } = TipoAlgoritmoDto.PuntuacionPorAtraccion;

    [Required(ErrorMessage = "El campo 'configuracionTyped' es requerido")]
    public ConfiguracionDto Configuracion { get; set; } = null!;

    public Entities.ScoringStrategy ToEntity()
    {
        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(Configuracion);

        if(!Validator.TryValidateObject(Configuracion, validationContext, validationResults, validateAllProperties: true))
        {
            var errors = string.Join(", ", validationResults.Select(r => r.ErrorMessage));
            throw new ThemePark.Exceptions.InvalidRequestDataException(errors);
        }

        var type = MapToEntity(Algoritmo);
        var configuration = Configuracion.ToEntity();
        return new Entities.ScoringStrategy(Nombre, type, Descripcion, configuration);
    }

    private static TipoEstrategia MapToEntity(TipoAlgoritmoDto dtoType)
    {
        return dtoType switch
        {
            TipoAlgoritmoDto.PuntuacionPorAtraccion => TipoEstrategia.PuntuacionPorAtraccion,
            TipoAlgoritmoDto.PuntuacionCombo => TipoEstrategia.PuntuacionCombo,
            TipoAlgoritmoDto.PuntuacionPorEvento => TipoEstrategia.PuntuacionPorEvento,
            _ => TipoEstrategia.PuntuacionPorAtraccion
        };
    }
}
