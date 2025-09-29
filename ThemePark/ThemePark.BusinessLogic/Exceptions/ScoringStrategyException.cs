using ThemePark.Exceptions;

namespace ThemePark.BusinessLogic.Exceptions;

public sealed class ScoringStrategyException : BaseCustomException
{
    public ScoringStrategyException(string message)
        : base(message, $"Scoring strategy error: {message}")
    {
    }

    public static ScoringStrategyException NoActiveStrategy()
        => new("No se encontró una estrategia de puntuación activa");

    public static ScoringStrategyException CannotActivateStrategy()
        => new("No se puede activar la estrategia: ya hay otra estrategia activa");

    public static ScoringStrategyException InvalidConfigurationFormat()
        => new("La configuración debe tener un formato JSON válido");

    public static ScoringStrategyException UnsupportedAlgorithmType(string algorithmType)
        => new($"Tipo de algoritmo {algorithmType} no compatible");
}