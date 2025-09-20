using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Attractions;
using ThemeParkApi.Filters;

namespace ThemeParkApi.Controllers;

[ApiController]
[Route("attractions")]
[ExceptionFilter]
[AuthenticationFilter]
public class AttractionsController(IAttractionsBusinessLogic attractionsBusinessLogic) : ControllerBase
{
    private readonly IAttractionsBusinessLogic _attractionsBusinessLogic = attractionsBusinessLogic;

    [HttpPost]
    public IActionResult CreateAttraction(CreateAttractionRequest request)
    {
        AttractionResponseModel response = AttractionResponseModel.FromAttraction(
            _attractionsBusinessLogic.CreateAttraction(request.Nombre, request.Tipo, request.EdadMinima, request.CapacidadMaxima, request.Descripcion));
        return Created(string.Empty, response);
    }

    [HttpDelete("{nombre}")]
    public IActionResult DeleteAttraction(string nombre)
    {
        _attractionsBusinessLogic.DeleteAttraction(nombre);
        return NoContent();
    }

    [HttpPost("{nombre}/visits")]
    public IActionResult RegisterVisit(string nombre, object request)
    {
        var response = _attractionsBusinessLogic.RegisterVisitByNFC(nombre, request);
        return Created(string.Empty, response);
    }

    [HttpPost("{nombre}/access")]
    public IActionResult ValidateTicketAndAccess(string nombre, object request)
    {
        var response = _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, request);
        return Created(string.Empty, response);
    }

    [HttpPost("{nombre}/exit")]
    public IActionResult RegisterExit(string nombre, object request)
    {
        var response = _attractionsBusinessLogic.RegisterExit(nombre, request);
        return Ok(response);
    }

    [HttpGet("{nombre}/capacity")]
    public IActionResult GetCapacity(string nombre)
    {
        CapacityInfoModel response = CapacityInfoModel.FromAttraction(
            _attractionsBusinessLogic.GetCapacity(nombre));
        return Ok(response);
    }

    [HttpPost("{nombre}/incidents")]
    public IActionResult CreateIncident(string nombre, CreateIncidentRequest request)
    {
        string incidentId = _attractionsBusinessLogic.CreateIncident(nombre, request);
        IncidentResponseModel response = IncidentResponseModel.FromIncidentData(
            incidentId, nombre, request.Descripcion, System.DateTime.Now);
        return Created(string.Empty, response);
    }

    [HttpDelete("{nombre}/incidents/{id}")]
    public IActionResult ResolveIncident(string nombre, string id)
    {
        _attractionsBusinessLogic.ResolveIncident(nombre, id);
        return NoContent();
    }

    [HttpPut("{nombre}")]
    public IActionResult UpdateAttraction(string nombre, UpdateAttractionRequest request)
    {
        AttractionResponseModel response = AttractionResponseModel.FromAttraction(
            _attractionsBusinessLogic.UpdateAttraction(nombre, request.Descripcion ?? string.Empty, request.CapacidadMaxima, request.EdadMinima));
        return Ok(response);
    }
}
