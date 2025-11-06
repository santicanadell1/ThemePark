# Scoring Strategy Backend - Quick Reference Guide

## File Locations

### Controller
- `/home/feli/RiderProjects/305108-282542-281987/ThemePark/ThemeParkApi/Controllers/ScoringStrategyController.cs`
- Route: `GET|POST|PATCH|DELETE /scoring/strategies`

### Models & DTOs
- Domain Entity: `/ThemePark/ThemePark.Domain/Entities/ScoringStrategy.cs`
- Response DTO: `/ThemePark/ThemePark.Models/ScoringStrategy/ScoringStrategyDto.cs`
- Create DTO: `/ThemePark/ThemePark.Models/ScoringStrategy/CreateScoringStrategyDto.cs`
- Update DTO: `/ThemePark/ThemePark.Models/ScoringStrategy/UpdateScoringStrategyDto.cs`

### Configuration DTOs
- Base: `/ThemePark/ThemePark.Models/Configuracion/ConfiguracionDto.cs`
- By Attraction: `/ThemePark/ThemePark.Models/Configuracion/ConfiguracionPorAtraccionDto.cs`
- By Combo: `/ThemePark/ThemePark.Models/Configuracion/ConfiguracionPorComboDto.cs`
- By Event: `/ThemePark/ThemePark.Models/Configuracion/ConfiguracionPorEventoDto.cs`

### Business Logic
- Service Interface: `/ThemePark/ThemePark.IBusinessLogic/IScoringStrategyService.cs`
- Service Implementation: `/ThemePark/ThemePark.BusinessLogic/ScoringStrategy/ScoringStrategyService.cs`
- Algorithm Factory: `/ThemePark/ThemePark.BusinessLogic/ScoringStrategy/ScoringAlgorithmFactory.cs`

### Data Access
- Repository Interface: `/ThemePark/ThemePark.IDataAccess/IScoringStrategyRepository.cs`
- Repository Implementation: `/ThemePark/ThemePark.DataAccess/Repositories/ScoringStrategyRepository.cs`

### Enums
- DTO Enum: `/ThemePark/ThemePark.Models/Enums/TipoAlgoritmoDto.cs` (0=Atraccion, 1=Combo, 2=Evento)
- Domain Enum: `/ThemePark/ThemePark.Domain/Enums/TipoEstrategia.cs`

---

## API Endpoints

### 1. GET /scoring/strategies
Returns all strategies with configurations
- Response: `List<ScoringStrategyDto>`
- Status: `200 OK | 401 | 403`

### 2. GET /scoring/strategies/{nombre}
Returns specific strategy by name
- Response: `ScoringStrategyDto`
- Status: `200 OK | 401 | 403 | 404`

### 3. POST /scoring/strategies
Create native or plugin strategy
- Request: `CreateScoringStrategyDto`
- Response: `ScoringStrategyDto` (201 Created)
- Validation: Either `algoritmo` OR `pluginTypeIdentifier` (not both)

### 4. PATCH /scoring/strategies/{nombre}
Update native strategy (configuration only)
- Request: `UpdateScoringStrategyDto`
- Response: `ScoringStrategyDto`
- Status: `200 OK | 400 | 404`

### 5. PATCH /scoring/strategies/{nombre}/activate
Activate strategy (only one can be active)
- Response: `ScoringStrategyDto`
- Status: `200 OK | 400 | 404`

### 6. PATCH /scoring/strategies/deactivate
Deactivate active strategy
- Response: Empty
- Status: `200 OK | 400`

### 7. DELETE /scoring/strategies/{nombre}
Delete inactive strategy only
- Response: Empty (204 No Content)
- Status: `204 | 400 | 404`

### 8. GET /scoring/strategies/available-types
List all available strategy types (native + plugins)
- Response: `List<object>` with id, name, description, isPlugin
- Status: `200 OK | 401 | 403`

### 9. GET /scoring/strategies/config-schema/{typeIdentifier}
Get configuration schema for dynamic form generation
- Response: `object` {isPlugin, typeIdentifier, name, description, schema}
- Status: `200 OK | 401 | 403`

---

## Configuration Types

### PuntuacionPorAtraccion (Attractions)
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

### PuntuacionCombo (Combo Bonus)
```json
{
  "tipo": "PuntuacionCombo",
  "ventanaTemporalMinutos": 30,
  "bonusMultiplicador": 50,
  "minimoAtracciones": 3
}
```

### PuntuacionPorEvento (Events)
```json
{
  "tipo": "PuntuacionPorEvento",
  "puntos": 150,
  "evento": "Concierto"
}
```

---

## Key Classes

### ScoringStrategy (Domain Entity)
- Id: Guid
- Name: string
- Description: string
- Active: bool
- Type: TipoEstrategia? (null for plugins)
- PluginTypeIdentifier: string? (null for native)
- ConfiguracionTyped: Configuracion?
- ConfigurationJson: string (for plugins)
- CreatedDate: DateTime

### ScoringStrategyDto (API DTO)
- Id: Guid
- Nombre: string
- Descripcion: string
- Activa: bool
- Algoritmo: TipoAlgoritmoDto? (null for plugins)
- Configuracion: ConfiguracionDto? (null for plugins)
- EsPlugin: bool
- PluginTypeIdentifier: string?

### CreateScoringStrategyDto
- Nombre: required
- Descripcion: required
- Algoritmo: TipoAlgoritmoDto? (for native)
- Configuracion: ConfiguracionDto? (for native)
- PluginTypeIdentifier: string? (for plugins)
- ConfigurationJson: string? (for plugins)

### UpdateScoringStrategyDto
- Descripcion: required
- Algoritmo: required
- Configuracion: required

---

## Business Logic Rules

### Strategy Creation
1. Specify EITHER `algoritmo` OR `pluginTypeIdentifier` (mutually exclusive)
2. For native strategies: `configuracion` is required
3. For plugins: `configurationJson` is required
4. Configuration validation is performed
5. Plugin validation is performed if applicable

### Strategy Activation
1. Only one strategy can be active at a time
2. Cannot activate already active strategy
3. Cannot activate if another is active
4. Deactivation requires active strategy to exist

### Strategy Deletion
1. Cannot delete active strategy
2. Only inactive strategies can be deleted

### Strategy Update
1. Only native strategies can be updated
2. Can update description and configuration
3. Cannot change name or type
4. Strategy must exist

### Plugin Configuration
1. Configuration stored as JSON in database
2. Deserialized on-demand
3. Plugin must validate configuration
4. Plugin provides schema for form generation

---

## Exceptions

### ScoringStrategyNotFoundException
Thrown when strategy not found by name
- Location: `ThemePark.IDataAccess.Exceptions`

### ScoringStrategyException
Thrown for business logic errors:
- NoActiveStrategy(): No active strategy exists
- NoTypedConfiguration(): Configuration not loaded
- CannotActivateStrategy(): Already active or another is active
- CannotDeleteActiveStrategy(): Cannot delete active strategy
- NoActiveStrategyToDeactivate(): No active to deactivate
- UnsupportedAlgorithmType(): Invalid algorithm type
- Location: `ThemePark.IBusinessLogic.Exceptions`

---

## Architecture Layers

### Controller Layer
- `ScoringStrategyController`: Handles HTTP requests
- Applies `AuthenticationFilter` and `AuthorizationFilter`
- Returns DTOs in standardized format

### Service Layer
- `IScoringStrategyService`: Defines business operations
- `ScoringStrategyService`: Implements business logic
- Coordinates repository access
- Validates plugin configurations
- Manages strategy activation rules

### Algorithm Factory
- `IScoringAlgorithmFactory`: Creates algorithm instances
- `ScoringAlgorithmFactory`: Creates native and plugin algorithms
- Supports dynamic algorithm instantiation

### Repository Layer
- `IScoringStrategyRepository`: Defines data operations
- `ScoringStrategyRepository`: EF Core implementation
- Special handling for plugin configuration JSON
- AsNoTracking() for read-only operations

### Supporting Interfaces
- `IScoringStrategyPlugin`: Plugin interface
- `IScoringAlgorithm`: Algorithm interface
- `IPluginLoader`: Plugin discovery interface
- `IScoringAlgorithmFactory`: Algorithm factory interface

---

## Data Model

### ScoringStrategy Entity Fields
| Field | Type | Notes |
|-------|------|-------|
| Id | Guid | Primary key |
| Name | string | Required, unique |
| Description | string | Required |
| Active | bool | Only one active |
| Type | TipoEstrategia? | Null for plugins |
| PluginTypeIdentifier | string? | Null for native |
| ConfiguracionTyped | Configuracion? | Polymorphic config |
| ConfigurationJson | string | For plugin storage |
| CreatedDate | DateTime | Creation timestamp |

### Configuration Hierarchy
```
Configuracion (abstract base)
├── ConfiguracionPorAtraccion
├── ConfiguracionPorCombo
└── ConfiguracionPorEvento
```

---

## Testing Files

- Controller Tests: `/ThemePark/ThemePark.TestAPI/ScoringStrategyControllerTest.cs`
- Service Tests: `/ThemePark/ThemePark.TestBusinessLogic/ScoringStrategyServiceTests.cs`
- Repository Tests: `/ThemePark/ThemePark.TestDataAccess/ScoringStrategyRepositoryTests.cs`
- Domain Tests: `/ThemePark/ThemePark.TestDomain/ScoringStrategyTests.cs`

---

## Authentication & Authorization

- **Filter**: `[AuthenticationFilter]` - Validates user is authenticated
- **Role**: `[AuthorizationFilterAttribute("AdministradorParque")]` - Requires Park Administrator role
- **Applied To**: All endpoints in ScoringStrategyController

---

## JSON Serialization

### Polymorphic Configuration
- Type Discriminator: `"tipo"` property
- `"tipo": "PuntuacionPorAtraccion"` → ConfiguracionPorAtraccionDto
- `"tipo": "PuntuacionCombo"` → ConfiguracionPorComboDto
- `"tipo": "PuntuacionPorEvento"` → ConfiguracionPorEventoDto

### Configuration Validation
- `[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]`
- No extra properties allowed in JSON
- All required fields must be present

---

## Key Dependencies

- Microsoft.AspNetCore.Mvc
- Microsoft.EntityFrameworkCore
- System.Text.Json (polymorphic serialization)
- System.ComponentModel.DataAnnotations
- Custom plugin loader and algorithm factory

---

## Points Calculation

Method: `IScoringStrategyService.CalculateVisitPoints(Visit visit, List<Visit> userVisits)`
- Gets active strategy
- Uses algorithm factory to create algorithm
- Algorithm calculates points based on configuration
- Returns int points value

---

## Complete Architecture Flow

```
HTTP Request
    ↓
[AuthenticationFilter] → [AuthorizationFilter]
    ↓
ScoringStrategyController (route: /scoring/strategies)
    ↓
IScoringStrategyService
    ├─ Validation
    ├─ Plugin Loader (for plugins)
    └─ IScoringStrategyRepository
        ↓
        EF Core + Database
```

