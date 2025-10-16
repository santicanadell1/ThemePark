namespace ThemePark.BusinessLogic.Attractions;

public interface IIncidentManagementService
{
    string CreateIncident(string nombre, string descripcion);
    void ResolveIncident(string nombre, string id);
}
