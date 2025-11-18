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
        lock (_lock)
        {
            return new List<IScoringStrategyPlugin>(_plugins);
        }
    }

    public IScoringStrategyPlugin? GetPlugin(string typeIdentifier)
    {
        lock (_lock)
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
        lock (_lock)
        {
            _pluginsPath = pluginsPath;

            if (!Directory.Exists(pluginsPath))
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

        if (!Directory.Exists(pluginsPath))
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
        Console.WriteLine($"[WATCHER] Cambio detectado: {e.ChangeType} - {Path.GetFileName(e.FullPath)}");

        // Usar timer para evitar recargas múltiples por cambios rápidos
        // (un archivo puede disparar varios eventos al copiarse)
        _reloadTimer?.Dispose();
        _reloadTimer = new Timer(_ =>
        {
            try
            {
                Console.WriteLine($"[WATCHER] Iniciando recarga después del debounce...");
                ReloadPlugins();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Error al recargar plugins: {ex.Message}");
                Console.WriteLine($"[ERROR] Stack trace: {ex.StackTrace}");
            }
        }, null, TimeSpan.FromSeconds(2), Timeout.InfiniteTimeSpan);
    }

    public void ReloadPlugins()
    {
        if (string.IsNullOrEmpty(_pluginsPath))
        {
            return;
        }

        lock (_lock)
        {
            Console.WriteLine("Recargando plugins...");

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
            if (_repository != null && removedPluginIdentifiers.Any())
            {
                foreach (var removedPluginId in removedPluginIdentifiers)
                {
                    try
                    {
                        Console.WriteLine($"[INFO] Plugin '{removedPluginId}' eliminado. Desactivando estrategias asociadas...");
                        _repository.DeactivateStrategiesByPluginTypeIdentifier(removedPluginId);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[ERROR] Error al desactivar estrategias del plugin '{removedPluginId}': {ex.Message}");
                    }
                }
            }

            Console.WriteLine($"Plugins recargados: {_plugins.Count} encontrados");
        }
    }

    private void LoadPluginsInternal(string pluginsPath)
    {
        if (!Directory.Exists(pluginsPath))
        {
            Console.WriteLine($"[WARNING] Directorio de plugins no existe: {pluginsPath}. Creándolo...");
            try
            {
                Directory.CreateDirectory(pluginsPath);
                Console.WriteLine($"[INFO] Directorio {pluginsPath} creado exitosamente");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] No se pudo crear el directorio: {ex.Message}");
            }

            return;
        }

        var dllFiles = Directory.GetFiles(pluginsPath, "*.dll");
        Console.WriteLine($"[INFO] Encontrados {dllFiles.Length} archivos DLL en {pluginsPath}");

        foreach (var dllFile in dllFiles)
        {
            try
            {
                // Esperar a que el archivo esté disponible para lectura (evitar problemas de timing)
                if (!WaitForFileAccess(dllFile, TimeSpan.FromSeconds(3)))
                {
                    Console.WriteLine($"[WARNING] No se pudo acceder al archivo {Path.GetFileName(dllFile)} - podría estar bloqueado");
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
                if (dllDirectory != null)
                {
                    var dependencyFiles = Directory.GetFiles(dllDirectory, "*.dll")
                        .Where(f => !f.Equals(dllFile, StringComparison.OrdinalIgnoreCase));

                    foreach (var depFile in dependencyFiles)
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

                foreach (var type in pluginTypes)
                {
                    var plugin = Activator.CreateInstance(type) as IScoringStrategyPlugin;
                    if (plugin != null)
                    {
                        _plugins.Add(plugin);
                        _pluginsByIdentifier[plugin.StrategyTypeIdentifier] = plugin;
                        Console.WriteLine($"[SUCCESS] Plugin cargado: {plugin.StrategyName} ({plugin.StrategyTypeIdentifier}) desde {Path.GetFileName(dllFile)}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Error al cargar plugin {Path.GetFileName(dllFile)}: {ex.Message}");
                Console.WriteLine($"[ERROR] Stack trace: {ex.StackTrace}");
            }
        }
    }

    private bool WaitForFileAccess(string filePath, TimeSpan timeout)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        while (stopwatch.Elapsed < timeout)
        {
            try
            {
                using (var stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    return true;
                }
            }
            catch (IOException)
            {
                // Archivo todavía bloqueado, esperar un poco
                Thread.Sleep(100);
            }
            catch (Exception)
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
        foreach (var contextRef in _loadContexts)
        {
            if (contextRef.IsAlive && contextRef.Target is PluginLoadContext context)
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

        if (_watcher != null)
        {
            _watcher.EnableRaisingEvents = false;
            _watcher.Changed -= OnPluginFileChanged;
            _watcher.Created -= OnPluginFileChanged;
            _watcher.Deleted -= OnPluginFileChanged;
            _watcher.Renamed -= OnPluginFileChanged;
            _watcher.Dispose();
        }

        lock (_lock)
        {
            UnloadPluginsInternal();
        }
    }

    // Clase interna para manejar la carga de plugins en contextos aislados
    private sealed class PluginLoadContext : AssemblyLoadContext
    {
        private readonly AssemblyDependencyResolver _resolver;

        public PluginLoadContext(string pluginPath)
            : base(isCollectible: true)
        {
            _resolver = new AssemblyDependencyResolver(pluginPath);
        }

        protected override Assembly? Load(AssemblyName assemblyName)
        {
            var assemblyPath = _resolver.ResolveAssemblyToPath(assemblyName);
            if (assemblyPath != null)
            {
                return LoadFromAssemblyPath(assemblyPath);
            }

            return null;
        }

        protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
        {
            var libraryPath = _resolver.ResolveUnmanagedDllToPath(unmanagedDllName);
            if (libraryPath != null)
            {
                return LoadUnmanagedDllFromPath(libraryPath);
            }

            return IntPtr.Zero;
        }
    }
}
