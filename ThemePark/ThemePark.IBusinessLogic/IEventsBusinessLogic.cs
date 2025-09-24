namespace ThemePark.IBusinessLogic;

public interface IEventsService
{
    object CreateEvent(string nombre, System.DateTime fecha, System.TimeSpan hora, int aforo, decimal costoAdicional, List<string> atraccionesIncluidas);
    void DeleteEvent(string id);
    List<object> GetAllEvents();
    object GetEventById(string id);
}
