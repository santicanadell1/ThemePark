namespace ThemePark.Models.Attractions;

public class CreateAttractionRequest
{
    public string Nombre { get; set; } = string.Empty;
    public int Tipo { get; set; }
    public int EdadMinima { get; set; }
    public int CapacidadMaxima { get; set; }
    public string Descripcion { get; set; } = string.Empty;
}
