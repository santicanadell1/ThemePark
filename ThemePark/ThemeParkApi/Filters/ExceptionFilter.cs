using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ThemePark.Exceptions;
using ThemePark.IBusinessLogic.Exceptions;
using ThemePark.IDataAccess.Exceptions;

namespace ThemeParkApi.Filters;

public sealed class ExceptionFilter : Attribute, IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var (statusCode, title, message) = context.Exception switch
        {
            // Authentication Exceptions (401)
            MissingTokenException ex => (401, "Token Faltante", ex.Message),
            InvalidTokenFormatException ex => (401, "Formato de Token Inválido", ex.Message),
            InvalidTokenException ex => (401, "Token Inválido", ex.Message),
            InvalidCredentialsException ex => (401, "Credenciales Inválidas", ex.Message),
            InvalidAuthenticationException ex => (401, "Error de Autenticación", ex.Message),

            // Authorization Exceptions (403)
            MissingRoleException ex => (403, "Rol Faltante", ex.Message),
            ForbiddenException ex => (403, "Prohibido", ex.Message),

            // Business Logic Layer Exceptions
            BusinessLogicException ex => (400, "Error de Lógica de Negocio", ex.Message),
            DateTimeBusinessLogicException ex => (400, "Error de Validación de Fecha", ex.Message),
            ScoringStrategyException ex => (400, "Error de Estrategia de Puntuación", ex.Message),
            UserRegistrationException ex => (400, "Error de Registro de Usuario", ex.Message),

            // Data Access Layer Exceptions - Not Found (404)
            AttractionNotFoundException ex => (404, "Atracción No Encontrada", ex.Message),
            EventNotFoundException ex => (404, "Evento No Encontrado", ex.Message),
            IncidentNotFoundException ex => (404, "Incidencia No Encontrada", ex.Message),
            TicketNotFoundException ex => (404, "Ticket No Encontrado", ex.Message),
            UserNotFoundException ex => (404, "Usuario No Encontrado", ex.Message),
            VisitNotFoundException ex => (404, "Visita No Encontrada", ex.Message),

            // Domain Layer Exceptions - Business Rules (400/409/410/422)
            ActiveIncidentException ex => (409, "Incidencia Activa", ex.Message),
            CapacityExceededException ex => (409, "Capacidad Excedida", ex.Message),
            EventCapacityExceededException ex => (409, "Capacidad de Evento Excedida", ex.Message),
            VisitAlreadyActiveException ex => (409, "Visita Ya Activa", ex.Message),
            InvalidAttractionDataException ex => (400, "Datos de Atracción Inválidos", ex.Message),
            InvalidEventDataException ex => (400, "Datos de Evento Inválidos", ex.Message),
            InvalidIncidentDataException ex => (400, "Datos de Incidencia Inválidos", ex.Message),
            InvalidTicketException ex => (400, "Ticket Inválido", ex.Message),
            ExpiredTicketException ex => (410, "Ticket Expirado", ex.Message),
            TicketAlreadyUsedException ex => (410, "Ticket Ya Utilizado", ex.Message),
            WrongAttractionException ex => (422, "Ticket para Otra Atracción", ex.Message),
            TicketNotValidForDateException ex => (422, "Ticket No Válido para la Fecha", ex.Message),
            AgeLimitException ex => (422, "Edad Mínima No Cumplida", ex.Message),
            NoActiveVisitException ex => (422, "Sin Visita Activa", ex.Message),
            EventNotStartedException ex => (422, "Evento No Iniciado", ex.Message),
            InvalidUserDataException ex => (400, "Datos de Usuario Inválidos", ex.Message),

            // Generic Error
            _ => (500, "Error Interno del Servidor", "Ocurrió un error inesperado")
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
