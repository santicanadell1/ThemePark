using ThemePark.Entities;

namespace ThemePark.IBusinessLogic;

public interface IAttractionsBusinessLogic
{
    Attraction CreateAttraction(string nombre, int tipo, int edadMinima, int capacidadMaxima, string descripcion);
    void DeleteAttraction(string nombre);
    Visit ValidateTicketAndRegisterAccess(string nombre, string tipoEntrada, string codigo);
    Visit RegisterExit(string nombre, string tipoEntrada, string codigo);
    Attraction GetCapacity(string nombre);
    string CreateIncident(string nombre, string descripcion);
    void ResolveIncident(string nombre, string id);
    Attraction UpdateAttraction(string nombre, string descripcion, int? capacidadMaxima, int? edadMinima);
    Dictionary<string, int> GetUsageReport(DateTime fechaInicio, DateTime fechaFin);
    (string maintenanceId, string incidentId) CreatePreventiveMaintenance(string attractionName, DateTime fecha, TimeSpan horaInicio, int duracionMinutos, string descripcion);
    List<object> GetMaintenancesByAttraction(string attractionName);
    void CancelPreventiveMaintenance(string attractionName, string maintenanceId);
}
