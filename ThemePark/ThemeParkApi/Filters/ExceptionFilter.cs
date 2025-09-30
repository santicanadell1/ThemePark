using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ThemePark.BusinessLogic.Exceptions;
using ThemePark.DataAccess.Exceptions;
using ThemePark.Exceptions;

namespace ThemeParkApi.Filters;

public sealed class ExceptionFilter : Attribute, IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var (statusCode, title, message) = context.Exception switch
        {
            // Business Logic Layer Exceptions
            InvalidAuthenticationException ex => ((int)HttpStatusCode.Unauthorized, "Error de Autenticación", ex.Message),
            BusinessLogicException ex => ((int)HttpStatusCode.BadRequest, "Error de Lógica de Negocio", ex.Message),
            DateTimeBusinessLogicException ex => ((int)HttpStatusCode.BadRequest, "Error de Validación de Fecha", ex.Message),
            ScoringStrategyException ex => ((int)HttpStatusCode.BadRequest, "Error de Estrategia de Puntuación", ex.Message),
            UserRegistrationException ex => ((int)HttpStatusCode.BadRequest, "Error de Registro de Usuario", ex.Message),

            // Data Access Layer Exceptions - Not Found (404)
            AttractionNotFoundException ex => ((int)HttpStatusCode.NotFound, "Atracción No Encontrada", ex.Message),
            EventNotFoundException ex => ((int)HttpStatusCode.NotFound, "Evento No Encontrado", ex.Message),
            IncidentNotFoundException ex => ((int)HttpStatusCode.NotFound, "Incidencia No Encontrada", ex.Message),
            TicketNotFoundException ex => ((int)HttpStatusCode.NotFound, "Ticket No Encontrado", ex.Message),
            UserNotFoundException ex => ((int)HttpStatusCode.NotFound, "Usuario No Encontrado", ex.Message),
            VisitNotFoundException ex => ((int)HttpStatusCode.NotFound, "Visita No Encontrada", ex.Message),

            // Domain Layer Exceptions - Business Rules (400/409)
            ActiveIncidentException ex => ((int)HttpStatusCode.Conflict, "Incidencia Activa", ex.Message),
            CapacityExceededException ex => ((int)HttpStatusCode.Conflict, "Capacidad Excedida", ex.Message),
            InvalidAttractionDataException ex => ((int)HttpStatusCode.BadRequest, "Datos de Atracción Inválidos", ex.Message),
            InvalidEventDataException ex => ((int)HttpStatusCode.BadRequest, "Datos de Evento Inválidos", ex.Message),
            InvalidIncidentDataException ex => ((int)HttpStatusCode.BadRequest, "Datos de Incidencia Inválidos", ex.Message),
            InvalidTicketException ex => ((int)HttpStatusCode.BadRequest, "Ticket Inválido", ex.Message),
            InvalidUserDataException ex => ((int)HttpStatusCode.BadRequest, "Datos de Usuario Inválidos", ex.Message),

            // Authorization Exceptions
            UnauthorizedAccessException ex => ((int)HttpStatusCode.Unauthorized, "No Autorizado", ex.Message),
            ForbiddenException ex => ((int)HttpStatusCode.Forbidden, "Prohibido", ex.Message),

            // Generic Error
            _ => ((int)HttpStatusCode.InternalServerError, "Error Interno del Servidor", "Ocurrió un error inesperado")
        };

        context.Result = new ObjectResult(new
        {
            title = title,
            status = statusCode,
            message = message
        })
        {
            StatusCode = statusCode
        };

        context.ExceptionHandled = true;
    }
}
