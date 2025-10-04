using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ThemePark.Models.Attractions;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public class AccessAttractionRequest
{
    [Required(ErrorMessage = "El campo 'tipoEntrada' es requerido")]
    public string TipoEntrada { get; set; } = string.Empty; // "NFC" o "QR"

    [Required(ErrorMessage = "El campo 'codigo' es requerido")]
    public string Codigo { get; set; } = string.Empty; // User ID para NFC, Ticket ID para QR

    public (string TipoEntrada, string Codigo) ToEntity()
    {
        return (TipoEntrada, Codigo);
    }
}
