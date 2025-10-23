using System.Reflection;
using ThemePark.IBusinessLogic;

namespace ThemePark.BusinessLogic.ScoringStrategy;

public class ScoringStrategyPluginLoader : IPluginLoader
{
    private readonly List<IScoringStrategyPlugin> _plugins = new();
    private readonly Dictionary<string, IScoringStrategyPlugin> _pluginsByIdentifier = new();

    public List<IScoringStrategyPlugin> GetAllPlugins()
    {
        return _plugins;
    }

    public IScoringStrategyPlugin? GetPlugin(string typeIdentifier)
    {
        _pluginsByIdentifier.TryGetValue(typeIdentifier, out var plugin);
        return plugin;
    }

    public void LoadPlugins(string pluginsPath)
    {
        if (!Directory.Exists(pluginsPath))
        {
            return;
        }

        var dllFiles = Directory.GetFiles(pluginsPath, "*.dll");

        foreach (var dllFile in dllFiles)
        {
            try
            {
                var assembly = Assembly.LoadFrom(dllFile);
                var pluginTypes = assembly.GetTypes()
                    .Where(t => typeof(IScoringStrategyPlugin).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

                foreach (var type in pluginTypes)
                {
                    var plugin = Activator.CreateInstance(type) as IScoringStrategyPlugin;
                    if (plugin != null)
                    {
                        _plugins.Add(plugin);
                        _pluginsByIdentifier[plugin.StrategyTypeIdentifier] = plugin;
                    }
                }
            }
            catch (Exception)
            {
                // Ignorar archivos DLL que no se pueden cargar o no contienen plugins válidos
            }
        }
    }
}
