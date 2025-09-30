namespace ThemePark.Exceptions;

public sealed class InvalidIncidentDataException : BaseCustomException
{
    public InvalidIncidentDataException(string fieldName, string value)
        : base($"Los datos del incidente son inválidos: {fieldName} no puede ser '{value}'",
               $"Invalid incident data: {fieldName} cannot be '{value}'")
    {
    }

    public InvalidIncidentDataException(string fieldName)
        : base($"Los datos del incidente son inválidos: {fieldName} es requerido",
               $"Invalid incident data: {fieldName} is required")
    {
    }

    public InvalidIncidentDataException(string clientMessage, string technicalDetails, Exception innerException)
        : base(clientMessage, technicalDetails, innerException)
    {
    }
}
