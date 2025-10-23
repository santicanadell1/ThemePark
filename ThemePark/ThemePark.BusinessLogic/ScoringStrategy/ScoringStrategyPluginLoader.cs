using ThemePark.IBusinessLogic;

namespace ThemePark.BusinessLogic.ScoringStrategy;

public class ScoringStrategyPluginLoader : IPluginLoader
{
    public List<IScoringStrategyPlugin> GetAllPlugins()
    {
        return new List<IScoringStrategyPlugin>();
    }
}
