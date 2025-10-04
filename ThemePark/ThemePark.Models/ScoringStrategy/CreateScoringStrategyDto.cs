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
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "El campo 'description' es requerido")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "El campo 'algorithm' es requerido")]
    [EnumDataType(typeof(TipoAlgoritmoDto), ErrorMessage = "El campo 'algorithm' debe ser un valor válido")]
    public TipoAlgoritmoDto Algorithm { get; set; } = TipoAlgoritmoDto.PuntuacionPorAtraccion;

    [Required(ErrorMessage = "El campo 'configuracionTyped' es requerido")]
    public ConfiguracionDto ConfiguracionTyped { get; set; } = null!;

    public Entities.ScoringStrategy ToEntity()
    {
        // Validar ConfiguracionTyped y sus propiedades anidadas
        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(ConfiguracionTyped);

        if (!Validator.TryValidateObject(ConfiguracionTyped, validationContext, validationResults, validateAllProperties: true))
        {
            var errors = string.Join(", ", validationResults.Select(r => r.ErrorMessage));
            throw new ThemePark.Exceptions.InvalidRequestDataException(errors);
        }

        var type = MapToEntity(Algorithm);
        var configuration = ConfiguracionTyped.ToEntity();
        return new Entities.ScoringStrategy(Name, type, Description, configuration);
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
