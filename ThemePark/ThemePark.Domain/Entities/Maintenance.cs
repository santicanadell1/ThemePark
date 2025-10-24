using ThemePark.Exceptions;

namespace ThemePark.Entities;

public class Maintenance
{
    private string _attractionName = string.Empty;

    public string AttractionName
    {
        get => _attractionName;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidRequestDataException(nameof(AttractionName));
            }

            _attractionName = value;
        }
    }

    public DateTime Fecha { get; private set; }
    public TimeSpan HoraInicio { get; private set; }
    public int DuracionMinutos { get; private set; }
    public string Descripcion { get; private set; }
    public Guid IncidentId { get; private set; }

    public Maintenance(string attractionName, DateTime fecha, TimeSpan horaInicio, int duracionMinutos, string descripcion, Guid incidentId)
    {
        AttractionName = attractionName;
        Fecha = fecha;
        HoraInicio = horaInicio;
        DuracionMinutos = duracionMinutos;
        Descripcion = descripcion;
        IncidentId = incidentId;
    }
}
