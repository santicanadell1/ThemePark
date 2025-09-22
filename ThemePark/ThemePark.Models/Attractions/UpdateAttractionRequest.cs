namespace ThemePark.Models.Attractions;

public class UpdateAttractionRequest
{
    public string? Descripcion { get; set; }
    public int? CapacidadMaxima { get; set; }
    public int? EdadMinima { get; set; }
}
