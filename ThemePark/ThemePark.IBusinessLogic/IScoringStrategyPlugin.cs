namespace ThemePark.IBusinessLogic;

public interface IScoringStrategyPlugin
{
    string StrategyName { get; }
    string Description { get; }
    string StrategyTypeIdentifier { get; }
}
