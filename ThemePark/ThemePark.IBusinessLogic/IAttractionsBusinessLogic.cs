namespace ThemePark.IBusinessLogic;

public interface IAttractionsBusinessLogic
{
    object CreateAttraction(object request);
    void DeleteAttraction(string nombre);
    object RegisterVisitByNFC(string nombre, object request);
    object ValidateTicketAndRegisterAccess(string nombre, object request);
    object RegisterExit(string nombre, object request);
    object GetCapacity(string nombre);
    object CreateIncident(string nombre, object request);
    void ResolveIncident(string nombre, string id);
    object UpdateAttraction(string nombre, object request);
}
