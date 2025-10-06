namespace ThemeParkApi.Filters;

public static class ExceptionMappings
{
    public static (int StatusCode, string Title)? GetMapping(Type exceptionType)
    {
        return exceptionType.Name switch
        {
            // Authentication Exceptions (401)
            "MissingTokenException" => (401, "Token Faltante"),
            "InvalidTokenFormatException" => (401, "Formato de Token Inválido"),
            "InvalidTokenException" => (401, "Token Inválido"),
            "InvalidCredentialsException" => (401, "Credenciales Inválidas"),
            "InvalidAuthenticationException" => (401, "Error de Autenticación"),

            // Authorization Exceptions (403)
            "MissingRoleException" => (403, "Rol Faltante"),
            "CannotModifyFounderAdminException" => (403, "Operación No Permitida"),
            "ForbiddenException" => (403, "Acceso Prohibido"),

            // Business Logic Exceptions (400)
            "BusinessLogicException" => (400, "Error de Lógica de Negocio"),
            "DateTimeBusinessLogicException" => (400, "Error de Validación de Fecha"),
            "ScoringStrategyException" => (400, "Error de Estrategia de Puntuación"),
            "InvalidRequestDataException" => (400, "Error de Validación"),
            "InvalidAttractionDataException" => (400, "Datos de Atracción Inválidos"),
            "InvalidEventDataException" => (400, "Datos de Evento Inválidos"),
            "InvalidIncidentDataException" => (400, "Datos de Incidencia Inválidos"),
            "InvalidTicketException" => (400, "Ticket Inválido"),
            "InvalidTimeFormatException" => (400, "Formato de Hora Inválido"),
            "InvalidUserDataException" => (400, "Datos de Usuario Inválidos"),

            // Conflict Exceptions (409)
            "ActiveIncidentException" => (409, "Incidencia Activa"),
            "CapacityExceededException" => (409, "Capacidad Excedida"),
            "EventCapacityExceededException" => (409, "Aforo Completo"),
            "VisitAlreadyActiveException" => (409, "Visita Ya Activa"),
            "UserRegistrationException" => (409, "Email Duplicado"),

            // Gone Exceptions (410)
            "ExpiredTicketException" => (410, "Ticket Expirado"),
            "TicketAlreadyUsedException" => (410, "Ticket Ya Utilizado"),

            // Unprocessable Entity Exceptions (422)
            "WrongAttractionException" => (422, "Ticket para Otra Atracción"),
            "TicketNotValidForDateException" => (422, "Ticket No Válido para la Fecha"),
            "AgeLimitException" => (422, "Edad Mínima No Cumplida"),
            "NoActiveVisitException" => (422, "Sin Visita Activa"),

            // Not Found Exceptions (404)
            "AttractionNotFoundException" => (404, "Atracción No Encontrada"),
            "EventNotFoundException" => (404, "Evento No Encontrado"),
            "IncidentNotFoundException" => (404, "Incidencia No Encontrada"),
            "TicketNotFoundException" => (404, "Ticket No Encontrado"),
            "UserNotFoundException" => (404, "Usuario No Encontrado"),
            "VisitNotFoundException" => (404, "Visita No Encontrada"),

            // JSON Parsing Exceptions (400)
            "JsonException" => (400, "Error de Formato JSON"),

            _ => null
        };
    }
}
