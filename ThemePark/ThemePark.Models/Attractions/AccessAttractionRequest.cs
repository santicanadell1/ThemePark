namespace ThemePark.Models.Attractions;

public class AccessAttractionRequest
{
    public string TipoEntrada { get; set; } = string.Empty; // "NFC" o "QR"
    public string Codigo { get; set; } = string.Empty; // User ID para NFC, Ticket ID para QR

    public (string TipoEntrada, string Codigo) ToEntity()
    {
        return (TipoEntrada, Codigo);
    }
}
