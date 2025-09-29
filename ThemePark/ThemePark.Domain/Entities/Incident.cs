namespace ThemePark.Entities;

public class Incident
{
    public Guid Id { get; private set; }
    public string AttractionName { get; private set; }
    public string Descripcion { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaResolucion { get; private set; }
    public bool IsActive { get; private set; }

    public Incident(string attractionName, string descripcion, DateTime fechaCreacion)
    {
        if(string.IsNullOrWhiteSpace(attractionName))
        {
            throw new ArgumentException("El nombre de la atracción no puede estar vacío", nameof(attractionName));
        }

        if(string.IsNullOrWhiteSpace(descripcion))
        {
            throw new ArgumentException("La descripción no puede estar vacía", nameof(descripcion));
        }

        Id = Guid.NewGuid();
        AttractionName = attractionName;
        Descripcion = descripcion;
        FechaCreacion = fechaCreacion;
        FechaResolucion = null;
        IsActive = true;
    }

    public void Resolve(DateTime fechaResolucion)
    {
        IsActive = false;
        FechaResolucion = fechaResolucion;
    }
}
