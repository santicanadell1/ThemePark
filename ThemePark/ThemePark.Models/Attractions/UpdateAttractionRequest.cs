using System.Text.Json.Serialization;

namespace ThemePark.Models.Attractions;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public class UpdateAttractionRequest
{
    public string? Descripcion { get; set; }
    public int? CapacidadMaxima { get; set; }
    public int? EdadMinima { get; set; }
}
