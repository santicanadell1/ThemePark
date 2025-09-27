using Microsoft.AspNetCore.Mvc;
using ThemePark.Entities;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Attractions;
using ThemeParkApi.Filters;

namespace ThemeParkApi.Controllers;

[ApiController]
[Route("attractions")]
[ExceptionFilter]
public class AttractionsController(IAttractionsBusinessLogic attractionsBusinessLogic) : ControllerBase
{
    private readonly IAttractionsBusinessLogic _attractionsBusinessLogic = attractionsBusinessLogic;

    [HttpPost]
    [AuthenticationFilter]
    [AuthorizationFilter("AdministradorParque")]
    public IActionResult CreateAttraction(CreateAttractionRequest request)
    {
        var response = AttractionResponseModel.FromAttraction(
            _attractionsBusinessLogic.CreateAttraction(request.Nombre, request.Tipo, request.EdadMinima, request.CapacidadMaxima, request.Descripcion));
        return Created(string.Empty, response);
    }

    [HttpDelete("{nombre}")]
    [AuthenticationFilter]
    [AuthorizationFilter("AdministradorParque")]
    public IActionResult DeleteAttraction(string nombre)
    {
        _attractionsBusinessLogic.DeleteAttraction(nombre);
        return NoContent();
    }

    [HttpPost("{nombre}/visits")]
    [AuthenticationFilter]
    [AuthorizationFilter("OperadorAtraccion")]
    public IActionResult RegisterVisit(string nombre, RegisterVisitByNFCRequest request)
    {
        return Created(string.Empty, VisitResponseModel.FromVisit(
            _attractionsBusinessLogic.RegisterVisitByNFC(nombre, request.ToEntity())));
    }

    [HttpPost("{nombre}/access")]
    [AuthenticationFilter]
    public IActionResult ValidateTicketAndAccess(string nombre, ValidateTicketAndRegisterAccessRequest request)
    {
        return Created(string.Empty, VisitResponseModel.FromVisit(
            _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, request.ToEntity())));
    }

    [HttpPost("{nombre}/exit")]
    [AuthenticationFilter]
    public IActionResult RegisterExit(string nombre, RegisterExitRequest request)
    {
        var response = VisitResponseModel.FromVisit(
            _attractionsBusinessLogic.RegisterExit(nombre, request.ToEntity()));
        return Ok(response);
    }

    [HttpGet("{nombre}/capacity")]
    [AuthenticationFilter]
    public IActionResult GetCapacity(string nombre)
    {
        var response = CapacityInfoModel.FromAttraction(
            _attractionsBusinessLogic.GetCapacity(nombre));
        return Ok(response);
    }

    [HttpPost("{nombre}/incidents")]
    [AuthenticationFilter]
    [AuthorizationFilter("OperadorAtraccion")]
    public IActionResult CreateIncident(string nombre, CreateIncidentRequest request)
    {
        var incidentId = _attractionsBusinessLogic.CreateIncident(nombre, request);
        var response = IncidentResponseModel.FromIncidentData(
            incidentId, nombre, request.Descripcion, System.DateTime.Now);
        return Created(string.Empty, response);
    }

    [HttpDelete("{nombre}/incidents/{id}")]
    [AuthenticationFilter]
    [AuthorizationFilter("OperadorAtraccion")]
    public IActionResult ResolveIncident(string nombre, string id)
    {
        _attractionsBusinessLogic.ResolveIncident(nombre, id);
        return NoContent();
    }

    [HttpPut("{nombre}")]
    [AuthenticationFilter]
    [AuthorizationFilter("AdministradorParque")]
    public IActionResult UpdateAttraction(string nombre, UpdateAttractionRequest request)
    {
        var response = AttractionResponseModel.FromAttraction(
            _attractionsBusinessLogic.UpdateAttraction(nombre, request.Descripcion ?? string.Empty, request.CapacidadMaxima, request.EdadMinima));
        return Ok(response);
    }
}
