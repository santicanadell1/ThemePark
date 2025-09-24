namespace ThemePark.Entities;

public class Attraction
{
    public string Nombre { get; private set; }
    public string Tipo { get; private set; }
    public int EdadMinima { get; private set; }
    public int CapacidadMaxima { get; private set; }
    public string Descripcion { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaModificacion { get; private set; }
    public int AforoActual { get; private set; }
    public bool TieneIncidenciaActiva { get; private set; }
    public int Points { get; private set; }

    public Attraction(string nombre, string tipo, int edadMinima, int capacidadMaxima, string descripcion, DateTime fechaCreacion, int points = 0)
    {
        if(string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre no puede estar vacío");
        }

        if(edadMinima < 0)
        {
            throw new ArgumentException("La edad mínima no puede ser negativa");
        }

        if(capacidadMaxima <= 0)
        {
            throw new ArgumentException("La capacidad máxima debe ser mayor a cero");
        }

        Nombre = nombre;
        Tipo = tipo;
        EdadMinima = edadMinima;
        CapacidadMaxima = capacidadMaxima;
        Descripcion = descripcion;
        FechaCreacion = fechaCreacion;
        FechaModificacion = null;
        AforoActual = 0;
        TieneIncidenciaActiva = false;
        Points = points;
    }

    public void IncrementarAforo()
    {
        AforoActual++;
    }

    public void DecrementarAforo()
    {
        if(AforoActual <= 0)
        {
            throw new InvalidOperationException("No se puede decrementar el aforo cuando está en cero");
        }

        AforoActual--;
    }

    public void ActivarIncidencia()
    {
        TieneIncidenciaActiva = true;
    }

    public void DesactivarIncidencia()
    {
        TieneIncidenciaActiva = false;
    }

    public void UpdateInfo(string? descripcion = null, int? capacidadMaxima = null, int? edadMinima = null, DateTime? fechaModificacion = null)
    {
        if(!string.IsNullOrWhiteSpace(descripcion))
        {
            Descripcion = descripcion;
        }

        if(capacidadMaxima.HasValue)
        {
            if(capacidadMaxima.Value <= 0)
            {
                throw new ArgumentException("La capacidad máxima debe ser mayor a 0");
            }

            CapacidadMaxima = capacidadMaxima.Value;
        }

        if(edadMinima.HasValue)
        {
            if(edadMinima.Value < 0)
            {
                throw new ArgumentException("La edad mínima no puede ser negativa");
            }

            EdadMinima = edadMinima.Value;
        }

        FechaModificacion = fechaModificacion ?? DateTime.Now;
    }
}
