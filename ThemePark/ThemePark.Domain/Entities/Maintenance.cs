namespace ThemePark.Entities;

public class Maintenance
{
    public string AttractionName { get; private set; }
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
