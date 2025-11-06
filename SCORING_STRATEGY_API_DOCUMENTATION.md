# Scoring Strategy Backend API - Complete Documentation

## Overview
The Scoring Strategy feature is a comprehensive system for managing and applying different point-scoring algorithms in the ThemePark application. It supports both native built-in strategies and plugin-based extensible strategies.

---

## 1. Controller & Endpoints

### Controller Location
`/home/feli/RiderProjects/305108-282542-281987/ThemePark/ThemeParkApi/Controllers/ScoringStrategyController.cs`

### Base Route
```
GET|POST|PATCH|DELETE /scoring/strategies
```

### Authentication & Authorization
- All endpoints require: `[AuthenticationFilter]`
- All endpoints require: `[AuthorizationFilterAttribute("AdministradorParque")]` (Park Administrator role)

---

## 2. Endpoints Detailed Specification

### 2.1 GET /scoring/strategies
**Description:** Retrieve all scoring strategies

**HTTP Method:** `GET`

**Path:** `/scoring/strategies`

**Authorization:** Park Administrator

**Request:** None

**Response:**
```json
[
  {
    "id": "uuid",
    "nombre": "string",
    "descripcion": "string",
    "activa": boolean,
    "algoritmo": "TipoAlgoritmoDto enum",
    "configuracion": "ConfiguracionDto object",
    "esPlugin": boolean,
    "pluginTypeIdentifier": "string or null"
  }
]
```

**HTTP Status Codes:**
- `200 OK` - Successfully retrieved all strategies
- `401 Unauthorized` - Missing authentication
- `403 Forbidden` - Insufficient permissions

**Business Logic:**
- Fetches all strategies from repository
- Ensures plugin configurations are loaded from JSON
- Returns both native and plugin strategies

---

### 2.2 GET /scoring/strategies/{nombre}
**Description:** Retrieve a specific scoring strategy by name

**HTTP Method:** `GET`

**Path:** `/scoring/strategies/{nombre}`

**Path Parameters:**
- `nombre` (string, required): Name of the strategy to retrieve

**Authorization:** Park Administrator

**Request:** None

**Response:**
```json
{
  "id": "uuid",
  "nombre": "string",
  "descripcion": "string",
  "activa": boolean,
  "algoritmo": "TipoAlgoritmoDto enum or null",
  "configuracion": "ConfiguracionDto object or null",
  "esPlugin": boolean,
  "pluginTypeIdentifier": "string or null"
}
```

**HTTP Status Codes:**
- `200 OK` - Successfully retrieved strategy
- `401 Unauthorized` - Missing authentication
- `403 Forbidden` - Insufficient permissions
- `404 Not Found` - Strategy with given name not found (throws ScoringStrategyNotFoundException)

**Business Logic:**
- Searches for strategy by exact name match
- Loads plugin configuration if applicable
- Throws ScoringStrategyNotFoundException if not found

---

### 2.3 POST /scoring/strategies
**Description:** Create a new scoring strategy (native or plugin-based)

**HTTP Method:** `POST`

**Path:** `/scoring/strategies`

**Authorization:** Park Administrator

**Request Body:**
```json
{
  "nombre": "string (required)",
  "descripcion": "string (required)",
  "algoritmo": "TipoAlgoritmoDto enum or null",
  "configuracion": "ConfiguracionDto object or null",
  "pluginTypeIdentifier": "string or null",
  "configurationJson": "string or null"
}
```

**Configuration Details:**

#### For Native Strategies (must specify `algoritmo` and `configuracion`):

**TipoAlgoritmoDto Enum Values:**
- `0` - `PuntuacionPorAtraccion` (Points per attraction)
- `1` - `PuntuacionCombo` (Combo bonus points)
- `2` - `PuntuacionPorEvento` (Event points)

**ConfiguracionDto (Polymorphic with discriminator "tipo"):**

**Option A: ConfiguracionPorAtraccionDto**
```json
{
  "tipo": "PuntuacionPorAtraccion",
  "valores": {
    "MontañaRusa": 100,
    "Simulador": 80,
    "Espectaculo": 60,
    "ZonaInteractiva": 50
  }
}
```
- `valores`: Dictionary with attraction types as keys and point values
- Required attraction types: MontañaRusa, Simulador, Espectaculo, ZonaInteractiva

**Option B: ConfiguracionPorComboDto**
```json
{
  "tipo": "PuntuacionCombo",
  "ventanaTemporalMinutos": 30,
  "bonusMultiplicador": 50,
  "minimoAtracciones": 3
}
```
- `ventanaTemporalMinutos`: Time window in minutes for combo detection (required)
- `bonusMultiplicador`: Bonus multiplier percentage (required)
- `minimoAtracciones`: Minimum attractions for combo bonus (required)

**Option C: ConfiguracionPorEventoDto**
```json
{
  "tipo": "PuntuacionPorEvento",
  "puntos": 150,
  "evento": "Concierto"
}
```
- `puntos`: Points awarded for event participation (required)
- `evento`: Event name/identifier (required)

#### For Plugin Strategies (must specify `pluginTypeIdentifier` and `configurationJson`):
```json
{
  "nombre": "string",
  "descripcion": "string",
  "pluginTypeIdentifier": "string (plugin identifier)",
  "configurationJson": "string (valid JSON matching plugin schema)"
}
```

**Response:**
```json
{
  "id": "uuid",
  "nombre": "string",
  "descripcion": "string",
  "activa": false,
  "algoritmo": "TipoAlgoritmoDto or null",
  "configuracion": "ConfiguracionDto or null",
  "esPlugin": boolean,
  "pluginTypeIdentifier": "string or null"
}
```

**HTTP Status Codes:**
- `201 Created` - Strategy successfully created
- `400 Bad Request` - Invalid request data (validation errors)
- `401 Unauthorized` - Missing authentication
- `403 Forbidden` - Insufficient permissions

**Validation Rules:**
- Cannot specify both `algoritmo` and `pluginTypeIdentifier`
- Must specify either `algoritmo` OR `pluginTypeIdentifier`
- For native strategies: `configuracion` is required
- For plugin strategies: `configurationJson` is required
- Configuration object validation:
  - All required fields must be present
  - `tipo` discriminator must match configuration class
  - No unmapped properties allowed (JsonUnmappedMemberHandling.Disallow)
  - Plugin validation performed through plugin loader

**Response Header:**
- `Location`: Points to the newly created strategy (e.g., `/scoring/strategies/{nombre}`)

---

### 2.4 PATCH /scoring/strategies/{nombre}/activate
**Description:** Toggle activation status of a strategy (activate if inactive)

**HTTP Method:** `PATCH`

**Path:** `/scoring/strategies/{nombre}/activate`

**Path Parameters:**
- `nombre` (string, required): Name of the strategy to activate

**Authorization:** Park Administrator

**Request:** None

**Response:**
```json
{
  "id": "uuid",
  "nombre": "string",
  "descripcion": "string",
  "activa": true,
  "algoritmo": "TipoAlgoritmoDto enum or null",
  "configuracion": "ConfiguracionDto object or null",
  "esPlugin": boolean,
  "pluginTypeIdentifier": "string or null"
}
```

**HTTP Status Codes:**
- `200 OK` - Successfully activated
- `400 Bad Request` - Strategy already active or another strategy is already active
- `401 Unauthorized` - Missing authentication
- `403 Forbidden` - Insufficient permissions
- `404 Not Found` - Strategy not found

**Business Logic:**
- Checks if strategy is already active (cannot toggle if already active)
- Checks if another strategy is already active (only one can be active at a time)
- Sets Active property to true
- Updates repository

---

### 2.5 PATCH /scoring/strategies/deactivate
**Description:** Deactivate the currently active scoring strategy

**HTTP Method:** `PATCH`

**Path:** `/scoring/strategies/deactivate`

**Authorization:** Park Administrator

**Request:** None

**Response:** Empty (status code only)

**HTTP Status Codes:**
- `200 OK` - Successfully deactivated
- `400 Bad Request` - No strategy is currently active
- `401 Unauthorized` - Missing authentication
- `403 Forbidden` - Insufficient permissions

**Business Logic:**
- Finds the currently active strategy
- Sets Active property to false
- Throws error if no active strategy exists

---

### 2.6 PATCH /scoring/strategies/{nombre}
**Description:** Update an existing scoring strategy (native strategies only)

**HTTP Method:** `PATCH`

**Path:** `/scoring/strategies/{nombre}`

**Path Parameters:**
- `nombre` (string, required): Name of the strategy to update

**Authorization:** Park Administrator

**Request Body:**
```json
{
  "descripcion": "string (required)",
  "algoritmo": "TipoAlgoritmoDto enum (required)",
  "configuracion": "ConfiguracionDto object (required)"
}
```

**Response:**
```json
{
  "id": "uuid",
  "nombre": "string",
  "descripcion": "string",
  "activa": boolean,
  "algoritmo": "TipoAlgoritmoDto enum",
  "configuracion": "ConfiguracionDto object",
  "esPlugin": boolean,
  "pluginTypeIdentifier": null
}
```

**HTTP Status Codes:**
- `200 OK` - Successfully updated
- `400 Bad Request` - Invalid request data
- `401 Unauthorized` - Missing authentication
- `403 Forbidden` - Insufficient permissions
- `404 Not Found` - Strategy not found

**Business Logic:**
- Updates description if provided
- Updates configuration if provided
- Preserves strategy type and other properties
- For plugin strategies: update is not supported at controller level

---

### 2.7 DELETE /scoring/strategies/{nombre}
**Description:** Delete a scoring strategy

**HTTP Method:** `DELETE`

**Path:** `/scoring/strategies/{nombre}`

**Path Parameters:**
- `nombre` (string, required): Name of the strategy to delete

**Authorization:** Park Administrator

**Request:** None

**Response:** Empty (status code only)

**HTTP Status Codes:**
- `204 No Content` - Successfully deleted
- `400 Bad Request` - Cannot delete active strategy
- `401 Unauthorized` - Missing authentication
- `403 Forbidden` - Insufficient permissions
- `404 Not Found` - Strategy not found

**Business Logic:**
- Checks if strategy is active (cannot delete if active)
- Deletes the strategy from repository
- Throws error if active

---

### 2.8 GET /scoring/strategies/available-types
**Description:** Retrieve all available strategy types (native and plugins)

**HTTP Method:** `GET`

**Path:** `/scoring/strategies/available-types`

**Authorization:** Park Administrator

**Request:** None

**Response:**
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
    "id": "plugin-identifier",
    "name": "Custom Plugin Name",
    "description": "Custom plugin description",
    "isPlugin": true
  }
]
```

**HTTP Status Codes:**
- `200 OK` - Successfully retrieved available types
- `401 Unauthorized` - Missing authentication
- `403 Forbidden` - Insufficient permissions

**Business Logic:**
- Returns hardcoded native strategy types
- Loads all available plugins from plugin loader
- Combines both native and plugin types

---

### 2.9 GET /scoring/strategies/config-schema/{typeIdentifier}
**Description:** Retrieve the configuration schema for a specific strategy type (for dynamic form generation)

**HTTP Method:** `GET`

**Path:** `/scoring/strategies/config-schema/{typeIdentifier}`

**Path Parameters:**
- `typeIdentifier` (string, required): Type identifier (e.g., "PuntuacionPorAtraccion" or plugin identifier)

**Authorization:** Park Administrator

**Request:** None

**Response for Plugin:**
```json
{
  "isPlugin": true,
  "typeIdentifier": "string",
  "name": "string",
  "description": "string",
  "schema": "object (plugin-specific schema)"
}
```

**Response for Native (not yet implemented):**
```json
{
  "isPlugin": false,
  "typeIdentifier": "string",
  "schema": {}
}
```

**HTTP Status Codes:**
- `200 OK` - Successfully retrieved schema
- `401 Unauthorized` - Missing authentication
- `403 Forbidden` - Insufficient permissions
- `404 Not Found` - Plugin not found (returns empty schema for natives)

**Business Logic:**
- Attempts to load plugin by typeIdentifier
- If found: returns plugin schema via plugin.GetConfigurationSchema()
- If not found: returns empty schema object (native schema not implemented)
- Schema is used by UI to dynamically generate configuration forms

---

## 3. Model/DTO Structure

### 3.1 Domain Entity (ScoringStrategy)
**Location:** `/home/feli/RiderProjects/305108-282542-281987/ThemePark/ThemePark.Domain/Entities/ScoringStrategy.cs`

```csharp
public class ScoringStrategy
{
    public Guid Id { get; set; }
    public string Name { get; set; }                      // Required, non-empty
    public string Description { get; set; }               // Required, non-empty
    public bool Active { get; set; }                      // Default: false
    public TipoEstrategia? Type { get; set; }            // Strategy type (enum)
    public string? PluginTypeIdentifier { get; set; }    // Plugin ID if plugin-based
    public Configuracion? ConfiguracionTyped { get; set; } // Typed config object
    public string ConfigurationJson { get; set; }         // JSON serialized config
    public DateTime CreatedDate { get; set; }             // Timestamp
}
```

**Constructors:**
1. Parameterless constructor
2. Native strategy: `(name, type, description, configuracionTyped)`
3. Plugin strategy: `(name, pluginTypeIdentifier, description, configuracionTyped, configurationJson)`

---

### 3.2 Data Transfer Objects (DTOs)

#### 3.2.1 ScoringStrategyDto
**Location:** `/home/feli/RiderProjects/305108-282542-281987/ThemePark/ThemePark.Models/ScoringStrategy/ScoringStrategyDto.cs`

Used for: **GET responses**

```csharp
public class ScoringStrategyDto
{
    public Guid Id { get; set; }
    public string Nombre { get; set; }                      // Strategy name
    public string Descripcion { get; set; }                 // Strategy description
    public bool Activa { get; set; }                        // Active status
    public TipoAlgoritmoDto? Algoritmo { get; set; }       // Algorithm type (null for plugins)
    public ConfiguracionDto? Configuracion { get; set; }   // Configuration (null for plugins)
    public bool EsPlugin { get; set; }                      // Is it plugin-based
    public string? PluginTypeIdentifier { get; set; }      // Plugin identifier (null for native)
}
```

**Conversion:**
- `FromEntity(ScoringStrategy)` - Converts domain entity to DTO
- `FromEntities(List<ScoringStrategy>)` - Batch conversion
- `ToEntity()` - Converts back to domain entity

**Logic:**
- For plugins: Algoritmo and Configuracion are null, EsPlugin is true
- For native: PluginTypeIdentifier is null, EsPlugin is false

---

#### 3.2.2 CreateScoringStrategyDto
**Location:** `/home/feli/RiderProjects/305108-282542-281987/ThemePark/ThemePark.Models/ScoringStrategy/CreateScoringStrategyDto.cs`

Used for: **POST requests (create strategy)**

```csharp
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public class CreateScoringStrategyDto
{
    [Required]
    public string Nombre { get; set; }                    // Required
    
    [Required]
    public string Descripcion { get; set; }               // Required
    
    public TipoAlgoritmoDto? Algoritmo { get; set; }     // For native strategies
    public ConfiguracionDto? Configuracion { get; set; } // For native strategies
    
    public string? PluginTypeIdentifier { get; set; }    // For plugin strategies
    public string? ConfigurationJson { get; set; }        // For plugin strategies
}
```

**Validation:**
- Name and description are required
- Either `Algoritmo` OR `PluginTypeIdentifier` must be provided (not both)
- If `Algoritmo`: `Configuracion` is required
- If `PluginTypeIdentifier`: `ConfigurationJson` is required
- Configuration object is validated using System.ComponentModel.DataAnnotations
- No unmapped JSON properties allowed

**Conversion:** `ToEntity()` - Converts to domain ScoringStrategy

---

#### 3.2.3 UpdateScoringStrategyDto
**Location:** `/home/feli/RiderProjects/305108-282542-281987/ThemePark/ThemePark.Models/ScoringStrategy/UpdateScoringStrategyDto.cs`

Used for: **PATCH requests (update strategy)**

```csharp
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public class UpdateScoringStrategyDto
{
    [Required]
    public string Descripcion { get; set; }               // Required
    
    [Required]
    public TipoAlgoritmoDto? Algoritmo { get; set; }     // Required
    
    [Required]
    public ConfiguracionDto Configuracion { get; set; }  // Required
}
```

**Note:** Update only works for native strategies (no plugin update)

**Conversion:** `ToEntity()` - Converts to domain ScoringStrategy (partial)

---

### 3.3 Configuration DTOs (Polymorphic)

**Base Class:** `ConfiguracionDto` (abstract)
**Location:** `/home/feli/RiderProjects/305108-282542-281987/ThemePark/ThemePark.Models/Configuracion/ConfiguracionDto.cs`

**Polymorphic Serialization:**
```csharp
[JsonPolymorphic(TypeDiscriminatorPropertyName = "tipo")]
[JsonDerivedType(typeof(ConfiguracionPorAtraccionDto), "PuntuacionPorAtraccion")]
[JsonDerivedType(typeof(ConfiguracionPorEventoDto), "PuntuacionPorEvento")]
[JsonDerivedType(typeof(ConfiguracionPorComboDto), "PuntuacionCombo")]
```

---

#### 3.3.1 ConfiguracionPorAtraccionDto
**Location:** `/home/feli/RiderProjects/305108-282542-281987/ThemePark/ThemePark.Models/Configuracion/ConfiguracionPorAtraccionDto.cs`

```csharp
public class ConfiguracionPorAtraccionDto : ConfiguracionDto
{
    public override TipoAlgoritmoDto Tipo => TipoAlgoritmoDto.PuntuacionPorAtraccion;
    
    [Required]
    public Dictionary<string, int> Valores { get; set; }  // Attraction type -> points
}
```

**Required Attraction Types:**
- `MontañaRusa` - Roller coaster
- `Simulador` - Simulator
- `Espectaculo` - Show
- `ZonaInteractiva` - Interactive zone

**Validation:** All four attraction types must be present in Valores dictionary

**Example:**
```json
{
  "tipo": "PuntuacionPorAtraccion",
  "valores": {
    "MontañaRusa": 100,
    "Simulador": 80,
    "Espectaculo": 60,
    "ZonaInteractiva": 50
  }
}
```

---

#### 3.3.2 ConfiguracionPorComboDto
**Location:** `/home/feli/RiderProjects/305108-282542-281987/ThemePark/ThemePark.Models/Configuracion/ConfiguracionPorComboDto.cs`

```csharp
public class ConfiguracionPorComboDto : ConfiguracionDto
{
    public override TipoAlgoritmoDto Tipo => TipoAlgoritmoDto.PuntuacionCombo;
    
    [Required]
    public int? VentanaTemporalMinutos { get; set; }     // Time window for combo
    
    [Required]
    public int? BonusMultiplicador { get; set; }         // Bonus multiplier
    
    [Required]
    public int? MinimoAtracciones { get; set; }          // Min attractions for combo
}
```

**Example:**
```json
{
  "tipo": "PuntuacionCombo",
  "ventanaTemporalMinutos": 30,
  "bonusMultiplicador": 50,
  "minimoAtracciones": 3
}
```

---

#### 3.3.3 ConfiguracionPorEventoDto
**Location:** `/home/feli/RiderProjects/305108-282542-281987/ThemePark/ThemePark.Models/Configuracion/ConfiguracionPorEventoDto.cs`

```csharp
public class ConfiguracionPorEventoDto : ConfiguracionDto
{
    public override TipoAlgoritmoDto Tipo => TipoAlgoritmoDto.PuntuacionPorEvento;
    
    [Required]
    public int? Puntos { get; set; }                      // Points for event
    
    [Required]
    public string Evento { get; set; }                    // Event name/identifier
}
```

**Example:**
```json
{
  "tipo": "PuntuacionPorEvento",
  "puntos": 150,
  "evento": "Concierto"
}
```

---

## 4. Enums

### 4.1 TipoAlgoritmoDto
**Location:** `/home/feli/RiderProjects/305108-282542-281987/ThemePark/ThemePark.Models/Enums/TipoAlgoritmoDto.cs`

Used in DTOs for API communication

```csharp
public enum TipoAlgoritmoDto
{
    PuntuacionPorAtraccion = 0,
    PuntuacionCombo = 1,
    PuntuacionPorEvento = 2
}
```

---

### 4.2 TipoEstrategia
**Location:** `/home/feli/RiderProjects/305108-282542-281987/ThemePark/ThemePark.Domain/Enums/TipoEstrategia.cs`

Used in domain entities

```csharp
public enum TipoEstrategia
{
    PuntuacionPorAtraccion,
    PuntuacionCombo,
    PuntuacionPorEvento
}
```

---

## 5. Service Layer

### 5.1 IScoringStrategyService Interface
**Location:** `/home/feli/RiderProjects/305108-282542-281987/ThemePark/ThemePark.IBusinessLogic/IScoringStrategyService.cs`

```csharp
public interface IScoringStrategyService
{
    List<ScoringStrategy> GetAllStrategies();
    ScoringStrategy GetByName(string name);
    ScoringStrategy? GetActiveStrategy();
    ScoringStrategy Create(ScoringStrategy entity);
    ScoringStrategy CreateStrategy(
        string nombre, 
        string descripcion, 
        TipoAlgoritmoDto? algoritmo, 
        ConfiguracionDto? configuracion, 
        string? pluginTypeIdentifier, 
        string? configurationJson
    );
    int CalculateVisitPoints(Visit visit, List<Visit> userVisits);
    ScoringStrategy ToggleActive(string name);
    void Deactivate();
    ScoringStrategy Update(string name, ScoringStrategy partialUpdate);
    void Delete(string name);
    List<object> GetAvailableStrategyTypes();
}
```

---

### 5.2 ScoringStrategyService Implementation
**Location:** `/home/feli/RiderProjects/305108-282542-281987/ThemePark/ThemePark.BusinessLogic/ScoringStrategy/ScoringStrategyService.cs`

**Key Methods:**

1. **GetAllStrategies()** - Returns all strategies, loading plugin configurations
2. **GetByName(name)** - Returns strategy by name, throws ScoringStrategyNotFoundException
3. **GetActiveStrategy()** - Returns currently active strategy or null
4. **CreateStrategy()** - Creates native or plugin-based strategy with validation
5. **ToggleActive(name)** - Activates strategy, ensures only one active
6. **Deactivate()** - Deactivates current active strategy
7. **Update(name, partialUpdate)** - Updates description and configuration
8. **Delete(name)** - Deletes strategy (only if not active)
9. **GetAvailableStrategyTypes()** - Returns all available strategy types
10. **CalculateVisitPoints()** - Uses active strategy to calculate points for a visit

**Plugin Support:**
- Validates plugins through plugin loader
- Deserializes plugin configuration from JSON
- Validates configuration through plugin validator
- Loads plugin configuration on demand

---

## 6. Repository Layer

### 6.1 IScoringStrategyRepository Interface
**Location:** `/home/feli/RiderProjects/305108-282542-281987/ThemePark/ThemePark.IDataAccess/IScoringStrategyRepository.cs`

```csharp
public interface IScoringStrategyRepository
{
    ScoringStrategy Add(ScoringStrategy scoringStrategy);
    ScoringStrategy Update(ScoringStrategy scoringStrategy);
    ScoringStrategy GetById(Guid id);
    List<ScoringStrategy> GetAll();
    ScoringStrategy? GetActiveStrategy();
    bool Delete(Guid id);
    bool ExistsByName(string name);
}
```

---

### 6.2 ScoringStrategyRepository Implementation
**Location:** `/home/feli/RiderProjects/305108-282542-281987/ThemePark/ThemePark.DataAccess/Repositories/ScoringStrategyRepository.cs`

**Key Implementation Details:**
- Uses Entity Framework Core with ThemeParkDbContext
- Includes ConfiguracionTyped in queries
- Special handling for plugin strategies:
  - Stores only ConfigurationJson in database
  - Temporarily sets ConfiguracionTyped to null before saving
  - Restores in-memory configuration after save
- GetActiveStrategy() uses AsNoTracking() for read-only access

---

## 7. Related Interfaces

### 7.1 IScoringStrategyPlugin
**Location:** `/home/feli/RiderProjects/305108-282542-281987/ThemePark/ThemePark.IBusinessLogic/IScoringStrategyPlugin.cs`

Plugin interface for extensibility:

```csharp
public interface IScoringStrategyPlugin
{
    string StrategyName { get; }
    string Description { get; }
    string StrategyTypeIdentifier { get; }
    
    object GetConfigurationSchema();
    Configuracion CreateDefaultConfiguration();
    Configuracion CreateConfigurationFromJson(string json);
    string SerializeConfiguration(Configuracion config);
    bool ValidateConfiguration(Configuracion config);
    
    IScoringAlgorithm CreateAlgorithm(IServiceProvider serviceProvider);
}
```

---

### 7.2 IScoringAlgorithm
**Location:** `/home/feli/RiderProjects/305108-282542-281987/ThemePark/ThemePark.IBusinessLogic/IScoringAlgorithm.cs`

Algorithm interface for point calculation:

```csharp
public interface IScoringAlgorithm
{
    int CalculatePoints(Visit visit, Configuracion configuration, List<Visit> userVisits);
}
```

---

### 7.3 IPluginLoader
**Location:** `/home/feli/RiderProjects/305108-282542-281987/ThemePark/ThemePark.IBusinessLogic/IPluginLoader.cs`

Plugin loader interface:

```csharp
public interface IPluginLoader
{
    List<IScoringStrategyPlugin> GetAllPlugins();
    IScoringStrategyPlugin? GetPlugin(string typeIdentifier);
}
```

---

### 7.4 IScoringAlgorithmFactory
**Location:** `/home/feli/RiderProjects/305108-282542-281987/ThemePark/ThemePark.IBusinessLogic/IScoringAlgorithmFactory.cs`

Factory for creating algorithm instances:

```csharp
public interface IScoringAlgorithmFactory
{
    IScoringAlgorithm CreateAlgorithm(TipoEstrategia? tipoEstrategia);
    IScoringAlgorithm CreateAlgorithm(ScoringStrategy strategy);
}
```

---

## 8. Exceptions

### 8.1 ScoringStrategyNotFoundException
**Location:** `/home/feli/RiderProjects/305108-282542-281987/ThemePark/ThemePark.IDataAccess/Exceptions/ScoringStrategyNotFoundException.cs`

Thrown when a strategy with a given name is not found.

```csharp
public sealed class ScoringStrategyNotFoundException(string nombre) 
    : BaseCustomException(...)
```

---

### 8.2 ScoringStrategyException
**Location:** `/home/feli/RiderProjects/305108-282542-281987/ThemePark/ThemePark.IBusinessLogic/Exceptions/ScoringStrategyException.cs`

Custom exception for scoring strategy business logic errors. Factory methods:
- `NoActiveStrategy()` - When no active strategy exists
- `NoTypedConfiguration()` - Configuration not loaded
- `CannotActivateStrategy()` - Strategy already active or another is active
- `CannotDeleteActiveStrategy()` - Attempting to delete active strategy
- `NoActiveStrategyToDeactivate()` - No active strategy to deactivate
- `UnsupportedAlgorithmType()` - Invalid algorithm type

---

## 9. Key Business Logic Rules

### 9.1 Strategy Creation
1. Either native or plugin must be specified (mutually exclusive)
2. For native: Configuracion is mandatory
3. For plugins: ConfigurationJson is mandatory
4. Configuration validation is performed
5. Plugin validation is performed (if plugin)

### 9.2 Strategy Activation
1. Only one strategy can be active at a time
2. Cannot activate an already active strategy
3. Cannot activate if another strategy is active
4. Deactivation requires an active strategy to exist

### 9.3 Strategy Deletion
1. Cannot delete an active strategy
2. Only inactive strategies can be deleted

### 9.4 Strategy Update
1. Only native strategies can be updated (not plugins)
2. Description and configuration can be updated
3. Name and type cannot be changed
4. Strategy must exist to be updated

### 9.5 Plugin Configuration
1. Configuration is stored as JSON in the database
2. Configuration is deserialized on-demand
3. Plugin schema is provided for dynamic form generation
4. Plugin must validate configuration

---

## 10. API Contract Summary Table

| Endpoint | HTTP | Path | Auth | Purpose |
|----------|------|------|------|---------|
| GetStrategies | GET | /scoring/strategies | Yes | List all strategies |
| GetStrategy | GET | /scoring/strategies/{nombre} | Yes | Get specific strategy |
| CreateStrategy | POST | /scoring/strategies | Yes | Create new strategy |
| UpdateStrategy | PATCH | /scoring/strategies/{nombre} | Yes | Update strategy |
| ToggleActiveStrategy | PATCH | /scoring/strategies/{nombre}/activate | Yes | Activate strategy |
| DeactivateStrategy | PATCH | /scoring/strategies/deactivate | Yes | Deactivate strategy |
| DeleteStrategy | DELETE | /scoring/strategies/{nombre} | Yes | Delete strategy |
| GetAvailableTypes | GET | /scoring/strategies/available-types | Yes | List all types |
| GetConfigSchema | GET | /scoring/strategies/config-schema/{typeIdentifier} | Yes | Get schema for form |

---

## 11. Request/Response Examples

### Example 1: Create Native Strategy (PuntuacionPorAtraccion)

**Request:**
```json
POST /scoring/strategies
{
  "nombre": "Estrategia Atracciones Estándar",
  "descripcion": "Estrategia básica por atracciones",
  "algoritmo": 0,
  "configuracion": {
    "tipo": "PuntuacionPorAtraccion",
    "valores": {
      "MontañaRusa": 100,
      "Simulador": 80,
      "Espectaculo": 60,
      "ZonaInteractiva": 50
    }
  }
}
```

**Response:**
```json
201 Created
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "nombre": "Estrategia Atracciones Estándar",
  "descripcion": "Estrategia básica por atracciones",
  "activa": false,
  "algoritmo": 0,
  "configuracion": {
    "tipo": "PuntuacionPorAtraccion",
    "valores": {
      "MontañaRusa": 100,
      "Simulador": 80,
      "Espectaculo": 60,
      "ZonaInteractiva": 50
    }
  },
  "esPlugin": false,
  "pluginTypeIdentifier": null
}
```

---

### Example 2: Create Plugin Strategy

**Request:**
```json
POST /scoring/strategies
{
  "nombre": "Estrategia Horaria Personalizada",
  "descripcion": "Puntos variables según hora del día",
  "pluginTypeIdentifier": "TimeBasedScoringPlugin",
  "configurationJson": "{\"peakHourMultiplier\": 1.5, \"peakHours\": [15, 16, 17, 18]}"
}
```

**Response:**
```json
201 Created
{
  "id": "550e8400-e29b-41d4-a716-446655440001",
  "nombre": "Estrategia Horaria Personalizada",
  "descripcion": "Puntos variables según hora del día",
  "activa": false,
  "algoritmo": null,
  "configuracion": null,
  "esPlugin": true,
  "pluginTypeIdentifier": "TimeBasedScoringPlugin"
}
```

---

### Example 3: Update Strategy

**Request:**
```json
PATCH /scoring/strategies/Estrategia Atracciones Estándar
{
  "descripcion": "Estrategia actualizada con nuevos valores",
  "algoritmo": 0,
  "configuracion": {
    "tipo": "PuntuacionPorAtraccion",
    "valores": {
      "MontañaRusa": 120,
      "Simulador": 90,
      "Espectaculo": 70,
      "ZonaInteractiva": 60
    }
  }
}
```

**Response:**
```json
200 OK
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "nombre": "Estrategia Atracciones Estándar",
  "descripcion": "Estrategia actualizada con nuevos valores",
  "activa": false,
  "algoritmo": 0,
  "configuracion": {
    "tipo": "PuntuacionPorAtraccion",
    "valores": {
      "MontañaRusa": 120,
      "Simulador": 90,
      "Espectaculo": 70,
      "ZonaInteractiva": 60
    }
  },
  "esPlugin": false,
  "pluginTypeIdentifier": null
}
```

---

### Example 4: Activate Strategy

**Request:**
```
PATCH /scoring/strategies/Estrategia Atracciones Estándar/activate
```

**Response:**
```json
200 OK
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "nombre": "Estrategia Atracciones Estándar",
  "descripcion": "Estrategia actualizada con nuevos valores",
  "activa": true,
  "algoritmo": 0,
  "configuracion": {...},
  "esPlugin": false,
  "pluginTypeIdentifier": null
}
```

---

### Example 5: Get Available Types

**Request:**
```
GET /scoring/strategies/available-types
```

**Response:**
```json
200 OK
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
    "id": "TimeBasedScoringPlugin",
    "name": "Time-Based Scoring",
    "description": "Variable points based on time of day",
    "isPlugin": true
  }
]
```

---

## 12. Error Response Examples

### 400 Bad Request - Validation Error

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Nombre": ["El campo 'nombre' es requerido"]
  }
}
```

### 404 Not Found - Strategy Not Found

```json
{
  "type": "...",
  "title": "Estrategia de puntuación 'NonExistent' no encontrada",
  "status": 404,
  "detail": "Scoring strategy 'NonExistent' not found"
}
```

### 400 Bad Request - Cannot Activate

```json
{
  "type": "...",
  "title": "No se puede activar la estrategia",
  "status": 400,
  "detail": "..."
}
```

---

## 13. File Structure Overview

```
ThemePark/
├── ThemeParkApi/
│   └── Controllers/
│       └── ScoringStrategyController.cs (API endpoints)
├── ThemePark.Domain/
│   ├── Entities/
│   │   ├── ScoringStrategy.cs (domain model)
│   │   └── Configuracion*.cs (config entities)
│   └── Enums/
│       └── TipoEstrategia.cs
├── ThemePark.Models/
│   ├── ScoringStrategy/
│   │   ├── ScoringStrategyDto.cs
│   │   ├── CreateScoringStrategyDto.cs
│   │   └── UpdateScoringStrategyDto.cs
│   ├── Configuracion/
│   │   ├── ConfiguracionDto.cs
│   │   ├── ConfiguracionPorAtraccionDto.cs
│   │   ├── ConfiguracionPorComboDto.cs
│   │   └── ConfiguracionPorEventoDto.cs
│   └── Enums/
│       └── TipoAlgoritmoDto.cs
├── ThemePark.BusinessLogic/
│   └── ScoringStrategy/
│       ├── ScoringStrategyService.cs (business logic)
│       ├── ScoringAlgorithmFactory.cs (factory)
│       └── Algorithms/ (algorithm implementations)
├── ThemePark.DataAccess/
│   └── Repositories/
│       └── ScoringStrategyRepository.cs (data access)
├── ThemePark.IBusinessLogic/
│   ├── IScoringStrategyService.cs
│   ├── IScoringStrategyPlugin.cs
│   ├── IScoringAlgorithm.cs
│   ├── IScoringAlgorithmFactory.cs
│   ├── IPluginLoader.cs
│   └── Exceptions/
│       └── ScoringStrategyException.cs
└── ThemePark.IDataAccess/
    ├── IScoringStrategyRepository.cs
    └── Exceptions/
        └── ScoringStrategyNotFoundException.cs
```

---

## 14. Technology Stack

- **Framework:** ASP.NET Core
- **ORM:** Entity Framework Core
- **Serialization:** System.Text.Json with polymorphic support
- **Validation:** System.ComponentModel.DataAnnotations
- **Architecture:** Clean Architecture with dependency injection
- **Pattern:** Service-Repository pattern with interfaces

---

## 15. Summary

The Scoring Strategy backend is a well-structured, extensible system for managing point-scoring mechanisms in the ThemePark application. It supports:

1. **Multiple Strategy Types:** 3 native types + unlimited plugin-based strategies
2. **Full CRUD Operations:** Create, Read, Update, Delete with proper validation
3. **Plugin Architecture:** Extensible system for custom strategies
4. **Single Active Strategy:** Only one strategy can be active at any time
5. **Comprehensive Validation:** Data validation at DTO and service levels
6. **Type-Safe Configuration:** Polymorphic configuration objects with validation
7. **Role-Based Access:** Park Administrator authorization required
8. **Clean Architecture:** Well-separated concerns with interfaces and dependency injection

