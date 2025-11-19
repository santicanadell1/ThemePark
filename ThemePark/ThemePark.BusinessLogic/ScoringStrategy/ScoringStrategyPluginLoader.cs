using System.Reflection;
using System.Runtime.Loader;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic.ScoringStrategy;

public class ScoringStrategyPluginLoader : IPluginLoader, IDisposable
{
    private readonly List<IScoringStrategyPlugin> _plugins = [];
    private readonly Dictionary<string, IScoringStrategyPlugin> _pluginsByIdentifier = [];
    private readonly List<WeakReference> _loadContexts = [];
    private readonly object _lock = new();
    private FileSystemWatcher? _watcher;
    private string? _pluginsPath;
    private Timer? _reloadTimer;
    private IScoringStrategyRepository? _repository;

    public List<IScoringStrategyPlugin> GetAllPlugins()
    {
        lock(_lock)
        {
            return new List<IScoringStrategyPlugin>(_plugins);
        }
    }

    public IScoringStrategyPlugin? GetPlugin(string typeIdentifier)
    {
        lock(_lock)
        {
            _pluginsByIdentifier.TryGetValue(typeIdentifier, out var plugin);
            return plugin;
        }
    }

    public void SetRepository(IScoringStrategyRepository repository)
    {
        _repository = repository;
    }

    public void LoadPlugins(string pluginsPath)
    {
        lock(_lock)
        {
            _pluginsPath = pluginsPath;

            if(!Directory.Exists(pluginsPath))
            {
                Directory.CreateDirectory(pluginsPath);
                return;
            }

            LoadPluginsInternal(pluginsPath);
        }
    }

    public void StartWatching(string pluginsPath)
    {
        _pluginsPath = pluginsPath;

        if(!Directory.Exists(pluginsPath))
        {
            Directory.CreateDirectory(pluginsPath);
        }

        // Cargar plugins inicialmente
        LoadPlugins(pluginsPath);

        // Configurar FileSystemWatcher
        _watcher = new FileSystemWatcher(pluginsPath)
        {
            Filter = "*.dll",
            NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.CreationTime,
            EnableRaisingEvents = true
        };

        _watcher.Changed += OnPluginFileChanged;
        _watcher.Created += OnPluginFileChanged;
        _watcher.Deleted += OnPluginFileChanged;
        _watcher.Renamed += OnPluginFileChanged;
    }

    private void OnPluginFileChanged(object sender, FileSystemEventArgs e)
    {
        // Usar timer para evitar recargas múltiples por cambios rápidos
        // (un archivo puede disparar varios eventos al copiarse)
        _reloadTimer?.Dispose();
        _reloadTimer = new Timer(_ =>
        {
            try
            {
                ReloadPlugins();
            }
            catch(Exception)
            {
                // Silenciar errores durante la recarga automática
            }
        }, null, TimeSpan.FromSeconds(2), Timeout.InfiniteTimeSpan);
    }

    public void ReloadPlugins()
    {
        if(string.IsNullOrEmpty(_pluginsPath))
        {
            return;
        }

        lock(_lock)
        {
            // Guardar los identificadores de plugins anteriores
            var previousPluginIdentifiers = new HashSet<string>(_pluginsByIdentifier.Keys);

            // Limpiar plugins actuales
            UnloadPluginsInternal();

            // Cargar nuevos plugins
            LoadPluginsInternal(_pluginsPath);

            // Detectar plugins que fueron eliminados
            var currentPluginIdentifiers = new HashSet<string>(_pluginsByIdentifier.Keys);
            var removedPluginIdentifiers = previousPluginIdentifiers.Except(currentPluginIdentifiers).ToList();

            // Desactivar estrategias de plugins eliminados
            if(_repository != null && removedPluginIdentifiers.Any())
            {
                foreach(var removedPluginId in removedPluginIdentifiers)
                {
                    try
                    {
                        _repository.DeactivateStrategiesByPluginTypeIdentifier(removedPluginId);
                    }
                    catch(Exception)
                    {
                        // Silenciar errores al desactivar estrategias
                    }
                }
            }
        }
    }

    private void LoadPluginsInternal(string pluginsPath)
    {
        if(!Directory.Exists(pluginsPath))
        {
            try
            {
                Directory.CreateDirectory(pluginsPath);
            }
            catch(Exception)
            {
                // Silenciar error al crear directorio
            }

            return;
        }

        var dllFiles = Directory.GetFiles(pluginsPath, "*.dll");

        foreach(var dllFile in dllFiles)
        {
            try
            {
                // Esperar a que el archivo esté disponible para lectura (evitar problemas de timing)
                if(!WaitForFileAccess(dllFile, TimeSpan.FromSeconds(3)))
                {
                    continue;
                }

                // Crear carpeta temporal si no existe
                var tempPath = Path.Combine(Path.GetTempPath(), "ThemeParkPlugins", Guid.NewGuid().ToString());
                Directory.CreateDirectory(tempPath);

                // Copiar DLL a carpeta temporal para evitar bloqueo del archivo original
                var tempDllPath = Path.Combine(tempPath, Path.GetFileName(dllFile));
                File.Copy(dllFile, tempDllPath, true);

                // Copiar archivos de dependencias si existen
                var dllDirectory = Path.GetDirectoryName(dllFile);
                if(dllDirectory != null)
                {
                    var dependencyFiles = Directory.GetFiles(dllDirectory, "*.dll")
                        .Where(f => !f.Equals(dllFile, StringComparison.OrdinalIgnoreCase));

                    foreach(var depFile in dependencyFiles)
                    {
                        var tempDepPath = Path.Combine(tempPath, Path.GetFileName(depFile));
                        File.Copy(depFile, tempDepPath, true);
                    }
                }

                // Crear contexto de carga aislado y collectible
                var loadContext = new PluginLoadContext(tempDllPath);
                _loadContexts.Add(new WeakReference(loadContext));

                // Cargar assembly desde copia temporal
                var assembly = loadContext.LoadFromAssemblyPath(tempDllPath);
                var pluginTypes = assembly.GetTypes()
                    .Where(t => typeof(IScoringStrategyPlugin).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

                foreach(var type in pluginTypes)
                {
                    var plugin = Activator.CreateInstance(type) as IScoringStrategyPlugin;
                    if(plugin != null)
                    {
                        _plugins.Add(plugin);
                        _pluginsByIdentifier[plugin.StrategyTypeIdentifier] = plugin;
                    }
                }
            }
            catch(Exception)
            {
                // Silenciar errores de carga de plugins individuales
            }
        }
    }

    private bool WaitForFileAccess(string filePath, TimeSpan timeout)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        while(stopwatch.Elapsed < timeout)
        {
            try
            {
                using var stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                return true;
            }
            catch(IOException)
            {
                // Archivo todavía bloqueado, esperar un poco
                Thread.Sleep(100);
            }
            catch(Exception)
            {
                return false;
            }
        }

        return false;
    }

    private void UnloadPluginsInternal()
    {
        _plugins.Clear();
        _pluginsByIdentifier.Clear();

        // Descargar contextos de carga
        foreach(var contextRef in _loadContexts)
        {
            if(contextRef.IsAlive && contextRef.Target is PluginLoadContext context)
            {
                context.Unload();
            }
        }

        _loadContexts.Clear();

        // Forzar recolección de basura para liberar memoria
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }

    public void Dispose()
    {
        _reloadTimer?.Dispose();

        if(_watcher != null)
        {
            _watcher.EnableRaisingEvents = false;
            _watcher.Changed -= OnPluginFileChanged;
            _watcher.Created -= OnPluginFileChanged;
            _watcher.Deleted -= OnPluginFileChanged;
            _watcher.Renamed -= OnPluginFileChanged;
            _watcher.Dispose();
        }

        lock(_lock)
        {
            UnloadPluginsInternal();
        }
    }

    // Clase interna para manejar la carga de plugins en contextos aislados
    private sealed class PluginLoadContext(string pluginPath) : AssemblyLoadContext(isCollectible: true)
    {
        private readonly AssemblyDependencyResolver _resolver = new AssemblyDependencyResolver(pluginPath);

        protected override Assembly? Load(AssemblyName assemblyName)
        {
            var assemblyPath = _resolver.ResolveAssemblyToPath(assemblyName);
            if(assemblyPath != null)
            {
                return LoadFromAssemblyPath(assemblyPath);
            }

            return null;
        }

        protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
        {
            var libraryPath = _resolver.ResolveUnmanagedDllToPath(unmanagedDllName);
            if(libraryPath != null)
            {
                return LoadUnmanagedDllFromPath(libraryPath);
            }

            return IntPtr.Zero;
        }
    }
}
