namespace ThemePark.BusinessLogic.Attractions;

public interface IMaintenanceManagementService
{
    (string MaintenanceId, string IncidentId) CreatePreventiveMaintenance(string attractionName, DateTime fecha, TimeSpan horaInicio, int duracionMinutos, string descripcion);
    List<object> GetMaintenancesByAttraction(string attractionName);
    void CancelPreventiveMaintenance(string attractionName, string maintenanceId);
}
