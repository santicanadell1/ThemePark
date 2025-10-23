# Ejemplo: Cómo Funciona Reflection para Cargar Plugins Dinámicamente

## 1. El Plugin (DLL Externa)

Imagina que un desarrollador externo crea este plugin:

```csharp
// Archivo: PuntuacionPorHora.dll
// Proyecto separado que referencia solo ThemePark.PluginContracts

using System.Text.Json;
using ThemePark.PluginContracts;
using ThemePark.Entities;
using ThemePark.IBusinessLogic;

namespace MiCompania.Plugins
{
    // Configuración específica del plugin
    public class ConfiguracionPorHora : Configuracion
    {
        public Dictionary<int, double> HourMultipliers { get; set; } = new();

        public override TipoEstrategia Tipo => TipoEstrategia.PuntuacionPorEvento; // temporal
    }

    // Algoritmo que implementa IScoringAlgorithm
    public class PuntuacionPorHoraAlgorithm : IScoringAlgorithm
    {
        public int CalculatePoints(Visit visit, Configuracion configuration, List<Visit> userVisits)
        {
            if (configuration is not ConfiguracionPorHora horaConfig)
                throw new InvalidOperationException("Invalid configuration");

            var hour = visit.VisitDate.Hour;
            var multiplier = horaConfig.HourMultipliers.GetValueOrDefault(hour, 1.0);

            return (int)(visit.Points * multiplier);
        }
    }

    // CLASE PLUGIN - Esta es la que el sistema descubre
    public class PuntuacionPorHoraPlugin : IScoringStrategyPlugin
    {
        public string StrategyName => "Puntuación por Hora";
        public string Description => "Multiplica puntos durante ciertas horas del día";
        public string StrategyTypeIdentifier => "PuntuacionPorHora";

        public Configuracion CreateDefaultConfiguration()
        {
            return new ConfiguracionPorHora
            {
                HourMultipliers = new Dictionary<int, double>
                {
                    { 18, 2.0 }, // 2x puntos a las 18:00
                    { 19, 2.0 },
                    { 20, 2.0 },
                    { 21, 2.0 }
                }
            };
        }

        public Configuracion CreateConfigurationFromJson(string json)
        {
            return JsonSerializer.Deserialize<ConfiguracionPorHora>(json)!;
        }

        public string SerializeConfiguration(Configuracion config)
        {
            return JsonSerializer.Serialize(config);
        }

        public IScoringAlgorithm CreateAlgorithm(IServiceProvider serviceProvider)
        {
            return new PuntuacionPorHoraAlgorithm();
        }

        public bool ValidateConfiguration(Configuracion config)
        {
            return config is ConfiguracionPorHora;
        }

        // NUEVO: Schema para generar formulario dinámico en la UI
        public object GetConfigurationSchema()
        {
            return new
            {
                Type = "object",
                Title = "Configuración de Puntuación por Hora",
                Properties = new
                {
                    HourMultipliers = new
                    {
                        Type = "dictionary",
                        Label = "Multiplicadores por Hora",
                        Description = "Define qué multiplicador aplicar para cada hora del día (0-23)",
                        KeyType = "integer",
                        KeyLabel = "Hora (0-23)",
                        ValueType = "number",
                        ValueLabel = "Multiplicador",
                        MinKey = 0,
                        MaxKey = 23,
                        MinValue = 0.1,
                        MaxValue = 10.0,
                        Example = new Dictionary<int, double>
                        {
                            { 18, 2.0 },
                            { 19, 2.0 },
                            { 20, 2.0 },
                            { 21, 2.0 }
                        }
                    }
                },
                Required = new[] { "HourMultipliers" }
            };
        }
    }
}
```

## 2. El Plugin Loader (Tu Aplicación)

```csharp
public class ScoringStrategyPluginLoader : IPluginLoader
{
    private readonly Dictionary<string, IScoringStrategyPlugin> _loadedPlugins = new();

    public List<IScoringStrategyPlugin> LoadPlugins(string pluginsPath)
    {
        var plugins = new List<IScoringStrategyPlugin>();

        // 1. Verificar que existe la carpeta /Plugins
        if (!Directory.Exists(pluginsPath))
        {
            Directory.CreateDirectory(pluginsPath);
            return plugins;
        }

        // 2. Buscar todos los archivos .dll en la carpeta
        var dllFiles = Directory.GetFiles(pluginsPath, "*.dll");

        foreach (var dllFile in dllFiles)
        {
            try
            {
                // 3. CARGAR EL ASSEMBLY (DLL) EN MEMORIA
                var assembly = Assembly.LoadFrom(dllFile);

                // 4. BUSCAR TODOS LOS TIPOS (CLASES) QUE IMPLEMENTAN IScoringStrategyPlugin
                var pluginTypes = assembly.GetTypes()
                    .Where(t => typeof(IScoringStrategyPlugin).IsAssignableFrom(t)  // Implementa la interfaz
                             && !t.IsInterface                                       // No es una interfaz
                             && !t.IsAbstract                                        // No es abstracta
                             && t.GetConstructor(Type.EmptyTypes) != null);         // Tiene constructor sin parámetros

                // 5. CREAR INSTANCIAS DE CADA PLUGIN ENCONTRADO
                foreach (var pluginType in pluginTypes)
                {
                    var plugin = (IScoringStrategyPlugin)Activator.CreateInstance(pluginType)!;
                    plugins.Add(plugin);

                    // 6. REGISTRAR EN EL DICCIONARIO PARA ACCESO RÁPIDO
                    _loadedPlugins[plugin.StrategyTypeIdentifier] = plugin;

                    Console.WriteLine($"✅ Plugin cargado: {plugin.StrategyName} ({plugin.StrategyTypeIdentifier})");
                }
            }
            catch (Exception ex)
            {
                // Si un plugin falla, continuar con los demás
                Console.WriteLine($"❌ Error cargando {Path.GetFileName(dllFile)}: {ex.Message}");
            }
        }

        return plugins;
    }

    public IScoringStrategyPlugin? GetPlugin(string typeIdentifier)
    {
        _loadedPlugins.TryGetValue(typeIdentifier, out var plugin);
        return plugin;
    }

    public List<IScoringStrategyPlugin> GetAllPlugins()
    {
        return _loadedPlugins.Values.ToList();
    }
}
```

## 3. Integración en el Factory

```csharp
public class ScoringAlgorithmFactory : IScoringAlgorithmFactory
{
    private readonly IEventRepository _eventRepository;
    private readonly IAttractionRepository _attractionRepository;
    private readonly IPluginLoader _pluginLoader;
    private readonly IServiceProvider _serviceProvider;

    public ScoringAlgorithmFactory(
        IEventRepository eventRepository,
        IAttractionRepository attractionRepository,
        IPluginLoader pluginLoader,
        IServiceProvider serviceProvider)
    {
        _eventRepository = eventRepository;
        _attractionRepository = attractionRepository;
        _pluginLoader = pluginLoader;
        _serviceProvider = serviceProvider;
    }

    // MÉTODO ORIGINAL - Para estrategias nativas
    public IScoringAlgorithm CreateAlgorithm(TipoEstrategia tipoEstrategia)
    {
        return tipoEstrategia switch
        {
            TipoEstrategia.PuntuacionPorAtraccion => new PuntuacionPorAtraccionAlgorithm(_attractionRepository),
            TipoEstrategia.PuntuacionCombo => new PuntuacionComboAlgorithm(),
            TipoEstrategia.PuntuacionPorEvento => new PuntuacionPorEventoAlgorithm(_eventRepository),
            _ => throw ScoringStrategyException.UnsupportedAlgorithmType(tipoEstrategia.ToString())
        };
    }

    // NUEVO MÉTODO - Para plugins dinámicos
    public IScoringAlgorithm CreatePluginAlgorithm(string pluginTypeIdentifier)
    {
        // 1. Buscar el plugin por su identificador
        var plugin = _pluginLoader.GetPlugin(pluginTypeIdentifier);

        if (plugin == null)
        {
            throw ScoringStrategyException.PluginNotFound(pluginTypeIdentifier);
        }

        // 2. El plugin crea su propio algoritmo
        return plugin.CreateAlgorithm(_serviceProvider);
    }

    // MÉTODO UNIVERSAL - Decide si es nativo o plugin
    public IScoringAlgorithm CreateAlgorithmForStrategy(ScoringStrategy strategy)
    {
        if (strategy.NativeType.HasValue)
        {
            // Estrategia nativa
            return CreateAlgorithm(strategy.NativeType.Value);
        }
        else if (!string.IsNullOrEmpty(strategy.PluginTypeIdentifier))
        {
            // Plugin dinámico
            return CreatePluginAlgorithm(strategy.PluginTypeIdentifier);
        }
        else
        {
            throw new InvalidOperationException("Strategy has no valid type");
        }
    }
}
```

## 4. Inicialización al Arrancar la Aplicación

```csharp
// En Program.cs o Startup.cs
public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Registrar el PluginLoader como Singleton
        builder.Services.AddSingleton<IPluginLoader>(sp =>
        {
            var loader = new ScoringStrategyPluginLoader();

            // Cargar todos los plugins al iniciar
            var pluginsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Plugins");
            var loadedPlugins = loader.LoadPlugins(pluginsPath);

            Console.WriteLine($"📦 {loadedPlugins.Count} plugins cargados");

            return loader;
        });

        // ... resto de configuraciones

        var app = builder.Build();
        app.Run();
    }
}
```

## 5. API Controller Unificada

```csharp
[ApiController]
[Route("api/scoring")]
public class ScoringStrategyController : ControllerBase
{
    private readonly IScoringStrategyService _scoringStrategyService;
    private readonly IPluginLoader _pluginLoader;

    public ScoringStrategyController(
        IScoringStrategyService scoringStrategyService,
        IPluginLoader pluginLoader)
    {
        _scoringStrategyService = scoringStrategyService;
        _pluginLoader = pluginLoader;
    }

    // NUEVO: Endpoint que lista TODOS los tipos disponibles (nativos + plugins)
    [HttpGet("available-types")]
    public IActionResult GetAvailableStrategyTypes()
    {
        var types = new List<object>();

        // 1. Agregar tipos nativos (hardcodeados)
        types.Add(new {
            Id = "PuntuacionPorAtraccion",
            Name = "Puntuación por Atracción",
            Description = "Asigna puntos según el tipo de atracción visitada",
            IsPlugin = false
        });
        types.Add(new {
            Id = "PuntuacionCombo",
            Name = "Puntuación Combo",
            Description = "Bonifica al visitar combinaciones específicas de atracciones",
            IsPlugin = false
        });
        types.Add(new {
            Id = "PuntuacionPorEvento",
            Name = "Puntuación por Evento",
            Description = "Otorga puntos al participar en eventos especiales",
            IsPlugin = false
        });

        // 2. Agregar plugins dinámicamente
        var plugins = _pluginLoader.GetAllPlugins();
        foreach (var plugin in plugins)
        {
            types.Add(new {
                Id = plugin.StrategyTypeIdentifier,
                Name = plugin.StrategyName,
                Description = plugin.Description,
                IsPlugin = true
            });
        }

        return Ok(types);
    }

    // NUEVO: Endpoint que retorna el schema de configuración para un tipo específico
    [HttpGet("config-schema/{typeIdentifier}")]
    public IActionResult GetConfigurationSchema(string typeIdentifier)
    {
        // Verificar si es un plugin
        var plugin = _pluginLoader.GetPlugin(typeIdentifier);
        if (plugin != null)
        {
            var schema = plugin.GetConfigurationSchema();
            var defaultConfig = plugin.CreateDefaultConfiguration();
            var defaultJson = plugin.SerializeConfiguration(defaultConfig);

            return Ok(new
            {
                IsPlugin = true,
                TypeIdentifier = plugin.StrategyTypeIdentifier,
                Name = plugin.StrategyName,
                Description = plugin.Description,
                Schema = schema,
                DefaultConfigurationJson = defaultJson
            });
        }

        // Si no es plugin, retornar schema de tipo nativo
        var nativeSchema = GetNativeConfigSchema(typeIdentifier);
        return Ok(new
        {
            IsPlugin = false,
            TypeIdentifier = typeIdentifier,
            Schema = nativeSchema
        });
    }

    // Endpoint POST unificado (modificado para soportar plugins)
    [HttpPost("strategies")]
    public IActionResult CreateStrategy([FromBody] CreateScoringStrategyDto createDto)
    {
        // El DTO flexible maneja ambos casos automáticamente
        var strategy = createDto.ToEntity(_pluginLoader);
        var created = _scoringStrategyService.Create(strategy);

        return CreatedAtAction(
            nameof(GetStrategy),
            new { nombre = created.Name },
            ScoringStrategyDto.FromEntity(created)
        );
    }

    // Métodos auxiliares
    private object GetNativeConfigSchema(string typeIdentifier)
    {
        return typeIdentifier switch
        {
            "PuntuacionPorAtraccion" => new
            {
                Type = "object",
                Properties = new
                {
                    Valores = new
                    {
                        Type = "dictionary",
                        Label = "Puntos por Tipo de Atracción",
                        KeyType = "string",
                        ValueType = "integer"
                    }
                }
            },
            "PuntuacionCombo" => new
            {
                Type = "object",
                Properties = new
                {
                    AttractionNames = new
                    {
                        Type = "array",
                        Label = "Atracciones del Combo"
                    },
                    BonusPoints = new
                    {
                        Type = "integer",
                        Label = "Puntos de Bonificación"
                    }
                }
            },
            _ => new { }
        };
    }
}
```

## 6. DTO Flexible para Crear Estrategias

```csharp
public class CreateScoringStrategyDto
{
    [Required(ErrorMessage = "El campo 'nombre' es requerido")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El campo 'descripcion' es requerido")]
    public string Descripcion { get; set; } = string.Empty;

    // OPCIÓN A: Estrategia nativa (enum)
    public TipoAlgoritmoDto? Algoritmo { get; set; }

    // OPCIÓN B: Plugin dinámico (string)
    public string? PluginTypeIdentifier { get; set; }

    // Para estrategias nativas
    public ConfiguracionDto? Configuracion { get; set; }

    // Para plugins (JSON crudo)
    public string? ConfigurationJson { get; set; }

    public Entities.ScoringStrategy ToEntity(IPluginLoader pluginLoader)
    {
        // Validar que sea una opción o la otra
        if (Algoritmo.HasValue && !string.IsNullOrEmpty(PluginTypeIdentifier))
        {
            throw new InvalidRequestDataException(
                "Debe especificar 'algoritmo' O 'pluginTypeIdentifier', no ambos"
            );
        }

        if (!Algoritmo.HasValue && string.IsNullOrEmpty(PluginTypeIdentifier))
        {
            throw new InvalidRequestDataException(
                "Debe especificar 'algoritmo' o 'pluginTypeIdentifier'"
            );
        }

        // CASO 1: Estrategia nativa
        if (Algoritmo.HasValue)
        {
            if (Configuracion == null)
            {
                throw new InvalidRequestDataException(
                    "'configuracion' es requerido para estrategias nativas"
                );
            }

            var type = MapToEntity(Algoritmo.Value);
            var configuration = Configuracion.ToEntity();

            return new Entities.ScoringStrategy
            {
                Name = Nombre,
                Description = Descripcion,
                NativeType = type,
                ConfiguracionTyped = configuration,
                ConfigurationJson = JsonSerializer.Serialize(configuration)
            };
        }

        // CASO 2: Plugin dinámico
        else
        {
            if (string.IsNullOrEmpty(ConfigurationJson))
            {
                throw new InvalidRequestDataException(
                    "'configurationJson' es requerido para plugins"
                );
            }

            var plugin = pluginLoader.GetPlugin(PluginTypeIdentifier!);
            if (plugin == null)
            {
                throw new InvalidRequestDataException(
                    $"Plugin '{PluginTypeIdentifier}' no encontrado"
                );
            }

            // Validar que el JSON sea válido para este plugin
            Configuracion config;
            try
            {
                config = plugin.CreateConfigurationFromJson(ConfigurationJson);
            }
            catch (Exception ex)
            {
                throw new InvalidRequestDataException(
                    $"JSON de configuración inválido: {ex.Message}"
                );
            }

            if (!plugin.ValidateConfiguration(config))
            {
                throw new InvalidRequestDataException(
                    "La configuración no es válida para este plugin"
                );
            }

            return new Entities.ScoringStrategy
            {
                Name = Nombre,
                Description = Descripcion,
                PluginTypeIdentifier = PluginTypeIdentifier,
                ConfiguracionTyped = config,
                ConfigurationJson = ConfigurationJson
            };
        }
    }

    private static TipoEstrategia MapToEntity(TipoAlgoritmoDto dtoType)
    {
        return dtoType switch
        {
            TipoAlgoritmoDto.PuntuacionPorAtraccion => TipoEstrategia.PuntuacionPorAtraccion,
            TipoAlgoritmoDto.PuntuacionCombo => TipoEstrategia.PuntuacionCombo,
            TipoAlgoritmoDto.PuntuacionPorEvento => TipoEstrategia.PuntuacionPorEvento,
            _ => TipoEstrategia.PuntuacionPorAtraccion
        };
    }
}
```

## 7. Ejemplo de Uso en Tiempo de Ejecución

```csharp
// En tu servicio de scoring
public class VisitorService
{
    private readonly IScoringAlgorithmFactory _algorithmFactory;
    private readonly IScoringStrategyRepository _strategyRepository;

    public void AwardPointsForVisit(Guid visitorId, Visit visit)
    {
        // 1. Obtener la estrategia activa
        var activeStrategy = _strategyRepository.GetActiveStrategy();

        // 2. El factory decide automáticamente si es nativa o plugin
        var algorithm = _algorithmFactory.CreateAlgorithmForStrategy(activeStrategy);

        // 3. Calcular puntos (funciona igual para nativas y plugins)
        var points = algorithm.CalculatePoints(visit, activeStrategy.ConfiguracionTyped, userVisits);

        // 4. Asignar puntos al visitante
        visitor.Points += points;
    }
}
```

## 8. Interfaz de Usuario en Angular (UI Única)

### Componente TypeScript

```typescript
// create-scoring-strategy.component.ts
import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';

interface StrategyType {
  id: string;
  name: string;
  description: string;
  isPlugin: boolean;
}

interface ConfigSchema {
  isPlugin: boolean;
  typeIdentifier: string;
  name: string;
  description: string;
  schema: any;
  defaultConfigurationJson?: string;
}

@Component({
  selector: 'app-create-scoring-strategy',
  templateUrl: './create-scoring-strategy.component.html'
})
export class CreateScoringStrategyComponent implements OnInit {

  strategyForm: FormGroup;
  availableTypes: StrategyType[] = [];
  selectedType: StrategyType | null = null;
  configSchema: ConfigSchema | null = null;
  configFormData: any = {};

  constructor(
    private http: HttpClient,
    private fb: FormBuilder
  ) {
    this.strategyForm = this.fb.group({
      nombre: ['', Validators.required],
      descripcion: ['', Validators.required],
      tipo: ['', Validators.required]
    });
  }

  ngOnInit() {
    this.loadAvailableTypes();
  }

  // 1. Cargar tipos disponibles (nativos + plugins)
  loadAvailableTypes() {
    this.http.get<StrategyType[]>('/api/scoring/available-types')
      .subscribe(types => {
        this.availableTypes = types;
      });
  }

  // 2. Cuando el usuario selecciona un tipo
  onTypeSelected(typeId: string) {
    this.selectedType = this.availableTypes.find(t => t.id === typeId) || null;

    if (this.selectedType) {
      this.loadConfigSchema(typeId);
    }
  }

  // 3. Cargar el schema de configuración
  loadConfigSchema(typeId: string) {
    this.http.get<ConfigSchema>(`/api/scoring/config-schema/${typeId}`)
      .subscribe(schema => {
        this.configSchema = schema;

        // Si es plugin, parsear la configuración default
        if (schema.isPlugin && schema.defaultConfigurationJson) {
          this.configFormData = JSON.parse(schema.defaultConfigurationJson);
        } else {
          this.configFormData = {};
        }
      });
  }

  // 4. Enviar el formulario
  submit() {
    if (!this.strategyForm.valid || !this.selectedType) {
      return;
    }

    const payload: any = {
      nombre: this.strategyForm.value.nombre,
      descripcion: this.strategyForm.value.descripcion
    };

    // Determinar si es plugin o nativo
    if (this.selectedType.isPlugin) {
      // Para plugins
      payload.pluginTypeIdentifier = this.selectedType.id;
      payload.configurationJson = JSON.stringify(this.configFormData);
    } else {
      // Para estrategias nativas
      payload.algoritmo = this.getNativeTypeEnum(this.selectedType.id);
      payload.configuracion = this.configFormData;
    }

    this.http.post('/api/scoring/strategies', payload)
      .subscribe({
        next: (response) => {
          console.log('Estrategia creada:', response);
          // Navegar a lista o mostrar éxito
        },
        error: (error) => {
          console.error('Error:', error);
        }
      });
  }

  getNativeTypeEnum(typeId: string): number {
    const mapping: { [key: string]: number } = {
      'PuntuacionPorAtraccion': 0,
      'PuntuacionCombo': 1,
      'PuntuacionPorEvento': 2
    };
    return mapping[typeId] ?? 0;
  }

  // 5. Renderizar campos dinámicos basados en el schema
  getConfigFields(): any[] {
    if (!this.configSchema?.schema?.Properties) {
      return [];
    }

    return Object.entries(this.configSchema.schema.Properties).map(([key, value]) => ({
      key,
      ...value
    }));
  }
}
```

### Template HTML

```html
<!-- create-scoring-strategy.component.html -->
<div class="container">
  <h2>Crear Nueva Estrategia de Puntuación</h2>

  <form [formGroup]="strategyForm" (ngSubmit)="submit()">

    <!-- Información Básica -->
    <div class="form-section">
      <h3>Información Básica</h3>

      <div class="form-group">
        <label for="nombre">Nombre</label>
        <input
          id="nombre"
          type="text"
          formControlName="nombre"
          class="form-control"
          placeholder="Ej: Bonificación Horaria"
        />
      </div>

      <div class="form-group">
        <label for="descripcion">Descripción</label>
        <textarea
          id="descripcion"
          formControlName="descripcion"
          class="form-control"
          placeholder="Describe cómo funciona esta estrategia"
          rows="3"
        ></textarea>
      </div>
    </div>

    <!-- Selector de Tipo -->
    <div class="form-section">
      <h3>Tipo de Estrategia</h3>

      <div class="form-group">
        <label for="tipo">Selecciona un tipo</label>
        <select
          id="tipo"
          formControlName="tipo"
          class="form-control"
          (change)="onTypeSelected($event.target.value)"
        >
          <option value="">-- Selecciona --</option>
          <option
            *ngFor="let type of availableTypes"
            [value]="type.id"
          >
            {{ type.name }}
            <span *ngIf="type.isPlugin" class="badge">🔌 Plugin</span>
          </option>
        </select>

        <small *ngIf="selectedType" class="form-text text-muted">
          {{ selectedType.description }}
        </small>
      </div>
    </div>

    <!-- Configuración Dinámica -->
    <div class="form-section" *ngIf="configSchema">
      <h3>Configuración</h3>

      <!-- Renderizar campos según el schema -->
      <div *ngFor="let field of getConfigFields()" class="form-group">

        <!-- Campo tipo Dictionary -->
        <div *ngIf="field.Type === 'dictionary'">
          <label>{{ field.Label }}</label>
          <small class="form-text text-muted">{{ field.Description }}</small>

          <!-- Para PuntuacionPorHora: HourMultipliers -->
          <div class="dictionary-editor">
            <div
              *ngFor="let entry of configFormData[field.key] | keyvalue"
              class="dictionary-row"
            >
              <input
                type="number"
                [(ngModel)]="entry.key"
                [ngModelOptions]="{standalone: true}"
                [placeholder]="field.KeyLabel"
                [min]="field.MinKey"
                [max]="field.MaxKey"
              />
              <span>=</span>
              <input
                type="number"
                [(ngModel)]="entry.value"
                [ngModelOptions]="{standalone: true}"
                [placeholder]="field.ValueLabel"
                [min]="field.MinValue"
                [max]="field.MaxValue"
                step="0.1"
              />
              <button
                type="button"
                (click)="removeEntry(field.key, entry.key)"
                class="btn btn-sm btn-danger"
              >
                ✕
              </button>
            </div>

            <button
              type="button"
              (click)="addEntry(field.key)"
              class="btn btn-sm btn-secondary"
            >
              + Agregar Hora
            </button>
          </div>
        </div>

        <!-- Otros tipos de campos (integer, string, array, etc.) -->
        <!-- ... -->
      </div>

      <!-- Vista previa del JSON (útil para debugging) -->
      <details *ngIf="selectedType?.isPlugin">
        <summary>Vista previa JSON</summary>
        <pre>{{ configFormData | json }}</pre>
      </details>
    </div>

    <!-- Botones -->
    <div class="form-actions">
      <button
        type="submit"
        class="btn btn-primary"
        [disabled]="!strategyForm.valid || !selectedType"
      >
        Crear Estrategia
      </button>
      <button
        type="button"
        class="btn btn-secondary"
        routerLink="/strategies"
      >
        Cancelar
      </button>
    </div>

  </form>
</div>
```

## 9. Ejemplos de Llamadas HTTP

### Ejemplo 1: Obtener tipos disponibles

```http
GET /api/scoring/available-types
```

**Respuesta:**
```json
[
  {
    "id": "PuntuacionPorAtraccion",
    "name": "Puntuación por Atracción",
    "description": "Asigna puntos según el tipo de atracción visitada",
    "isPlugin": false
  },
  {
    "id": "PuntuacionCombo",
    "name": "Puntuación Combo",
    "description": "Bonifica al visitar combinaciones específicas de atracciones",
    "isPlugin": false
  },
  {
    "id": "PuntuacionPorEvento",
    "name": "Puntuación por Evento",
    "description": "Otorga puntos al participar en eventos especiales",
    "isPlugin": false
  },
  {
    "id": "PuntuacionPorHora",
    "name": "Puntuación por Hora",
    "description": "Multiplica puntos durante ciertas horas del día",
    "isPlugin": true
  }
]
```

### Ejemplo 2: Obtener schema de un plugin

```http
GET /api/scoring/config-schema/PuntuacionPorHora
```

**Respuesta:**
```json
{
  "isPlugin": true,
  "typeIdentifier": "PuntuacionPorHora",
  "name": "Puntuación por Hora",
  "description": "Multiplica puntos durante ciertas horas del día",
  "schema": {
    "type": "object",
    "title": "Configuración de Puntuación por Hora",
    "properties": {
      "hourMultipliers": {
        "type": "dictionary",
        "label": "Multiplicadores por Hora",
        "description": "Define qué multiplicador aplicar para cada hora del día (0-23)",
        "keyType": "integer",
        "keyLabel": "Hora (0-23)",
        "valueType": "number",
        "valueLabel": "Multiplicador",
        "minKey": 0,
        "maxKey": 23,
        "minValue": 0.1,
        "maxValue": 10.0,
        "example": {
          "18": 2.0,
          "19": 2.0,
          "20": 2.0,
          "21": 2.0
        }
      }
    },
    "required": ["hourMultipliers"]
  },
  "defaultConfigurationJson": "{\"HourMultipliers\":{\"18\":2.0,\"19\":2.0,\"20\":2.0,\"21\":2.0}}"
}
```

### Ejemplo 3: Crear estrategia de plugin

```http
POST /api/scoring/strategies
Content-Type: application/json

{
  "nombre": "Bonificación Nocturna",
  "descripcion": "Triple puntos en horario nocturno",
  "pluginTypeIdentifier": "PuntuacionPorHora",
  "configurationJson": "{\"HourMultipliers\":{\"20\":3.0,\"21\":3.0,\"22\":3.0,\"23\":3.0}}"
}
```

**Respuesta:**
```json
{
  "id": "123e4567-e89b-12d3-a456-426614174000",
  "nombre": "Bonificación Nocturna",
  "descripcion": "Triple puntos en horario nocturno",
  "pluginTypeIdentifier": "PuntuacionPorHora",
  "active": false,
  "createdDate": "2025-10-16T14:30:00Z"
}
```

### Ejemplo 4: Crear estrategia nativa

```http
POST /api/scoring/strategies
Content-Type: application/json

{
  "nombre": "Puntos por Montañas Rusas",
  "descripcion": "Bonificación especial para montañas rusas",
  "algoritmo": 0,
  "configuracion": {
    "valores": {
      "MontañaRusa": 100,
      "Acuatica": 50,
      "Infantil": 25
    }
  }
}
```

## Flujo Completo Paso a Paso

### Al Iniciar la Aplicación:
1. ✅ La app busca en `/Plugins/*.dll`
2. ✅ Carga cada DLL con `Assembly.LoadFrom()`
3. ✅ Usa Reflection para encontrar clases que implementan `IScoringStrategyPlugin`
4. ✅ Crea una instancia de cada plugin con `Activator.CreateInstance()`
5. ✅ Registra cada plugin en un diccionario por su `StrategyTypeIdentifier`

### Al Crear una Estrategia (desde la UI):
1. Usuario selecciona "PuntuacionPorHora" del dropdown (poblado dinámicamente)
2. El frontend pide la configuración default: `GET /api/plugins/PuntuacionPorHora/default-config`
3. El plugin retorna su configuración default serializada como JSON
4. Usuario modifica la configuración en la UI
5. Al guardar: `POST /api/scoring-strategies` con el JSON de configuración
6. Se persiste en BD con `PluginTypeIdentifier = "PuntuacionPorHora"`

### Al Calcular Puntos:
1. Se obtiene la estrategia activa de BD
2. Se deserializa el JSON a `ConfiguracionPorHora` usando el plugin
3. El factory pide al plugin que cree el algoritmo
4. El algoritmo calcula los puntos
5. ✅ Todo funciona sin saber de antemano qué plugins existen

## Ventajas de Este Enfoque

✅ **Zero Configuration**: Solo copiar el DLL a `/Plugins`
✅ **No Recompilación**: La app principal nunca cambia
✅ **Type Safety**: Cada plugin trabaja con sus propios tipos
✅ **Extensible**: Infinitos plugins posibles
✅ **Aislado**: Si un plugin falla, los demás siguen funcionando
✅ **Descubrible**: La UI se actualiza automáticamente

## Requisitos para el Desarrollador Externo

1. Referenciar solo `ThemePark.PluginContracts.dll`
2. Implementar `IScoringStrategyPlugin`
3. Crear su clase `Configuracion` personalizada
4. Crear su clase `IScoringAlgorithm` personalizada
5. Compilar como DLL
6. Copiar a `/Plugins`
7. ✅ Reiniciar la aplicación (o implementar hot-reload)

## Ejemplo de Documentación para Desarrolladores

```markdown
# Crear tu Propio Plugin de Scoring Strategy

## 1. Crear un nuevo proyecto Class Library

dotnet new classlib -n MiPlugin.PuntuacionCustom

## 2. Agregar referencia a ThemePark.PluginContracts

dotnet add reference ThemePark.PluginContracts.dll

## 3. Implementar la interfaz IScoringStrategyPlugin

Ver ejemplo arriba

## 4. Compilar

dotnet build -c Release

## 5. Copiar DLL a la carpeta Plugins

cp bin/Release/net8.0/MiPlugin.PuntuacionCustom.dll /path/to/app/Plugins/

## 6. Reiniciar la aplicación

Tu plugin aparecerá automáticamente en el dropdown de estrategias
```
