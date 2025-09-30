using ThemePark.Exceptions;

namespace ThemePark.IBusinessLogic.Exceptions;

public sealed class AgeLimitException : BaseCustomException
{
    public AgeLimitException(string attractionName, int requiredAge, int userAge)
        : base($"La atracción '{attractionName}' requiere edad mínima de {requiredAge} años. Edad actual: {userAge} años",
               $"Attraction '{attractionName}' requires minimum age of {requiredAge} years. Current age: {userAge} years")
    {
    }

    public AgeLimitException(string attractionName, int requiredAge)
        : base($"La atracción '{attractionName}' requiere edad mínima de {requiredAge} años",
               $"Attraction '{attractionName}' requires minimum age of {requiredAge} years")
    {
    }
}
