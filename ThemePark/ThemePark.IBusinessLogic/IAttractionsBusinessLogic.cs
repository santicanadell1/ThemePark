using ThemePark.Domain.Entities;
using ThemePark.Models.Attractions;

namespace ThemePark.IBusinessLogic;

public interface IAttractionsBusinessLogic
{
    AttractionResponseModel CreateAttraction(string nombre, string tipo, int edadMinima, int capacidadMaxima, string descripcion);
    void DeleteAttraction(string nombre);
    object RegisterVisitByNFC(string nombre, object request);
    object ValidateTicketAndRegisterAccess(string nombre, object request);
    object RegisterExit(string nombre, object request);
    CapacityInfoModel GetCapacity(string nombre);
    IncidentResponseModel CreateIncident(string nombre, CreateIncidentRequest request);
    void ResolveIncident(string nombre, string id);
    AttractionResponseModel UpdateAttraction(string nombre, UpdateAttractionRequest request);
}
