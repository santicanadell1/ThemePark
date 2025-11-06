# Scoring Strategy Backend Documentation Index

## Overview
Complete exploration and documentation of the Scoring Strategy backend system for the ThemePark application. This documentation package includes all API endpoints, data structures, business logic, and architecture details needed for frontend development integration.

---

## Generated Documentation Files

### 1. SCORING_STRATEGY_API_DOCUMENTATION.md (35 KB, 1269 lines)
**Comprehensive Technical Reference**

Complete API contract with detailed specifications for every endpoint, including:
- All 9 API endpoints with HTTP methods, paths, request/response structures
- Complete data model documentation (entities, DTOs, enums)
- Configuration type specifications (3 native types + plugin support)
- Business logic rules and validation constraints
- Service and repository layer documentation
- Exception handling guide
- Request/response examples with JSON payloads
- Architecture layer overview

**Use this file when:**
- Building UI forms and API calls
- Understanding request/response contracts
- Implementing validation logic
- Understanding business rules
- Referencing configuration structure details

---

### 2. SCORING_STRATEGY_QUICK_REFERENCE.md (9.7 KB, 338 lines)
**Quick Lookup Guide**

Fast reference for common tasks including:
- All file locations (absolute paths)
- Endpoint summary table
- Configuration examples (JSON)
- Key classes and their properties
- Business logic rules summary
- Exceptions and error handling
- Architecture layers overview
- Polymorphic serialization details

**Use this file when:**
- Need quick lookup of file locations
- Want to see endpoint summary
- Looking for configuration examples
- Need exception reference
- Want quick architecture overview

---

### 3. SCORING_STRATEGY_SUMMARY.txt (16 KB, 435 lines)
**Comprehensive Overview**

Detailed summary covering:
- Complete endpoint specification (9 endpoints)
- Data structures for all entities and DTOs
- Configuration types with examples
- Business logic rules
- File organization and locations
- Architecture layer descriptions
- Validation and constraint details
- Exception handling
- Authentication and authorization
- HTTP status codes
- Points calculation integration
- Plugin architecture support
- Key service methods
- Extensibility information

**Use this file when:**
- Getting complete overview of the system
- Understanding how everything fits together
- Need detailed business logic explanation
- Planning frontend implementation
- Documenting specifications

---

### 4. FILE_PATHS.txt (4.3 KB, 65 lines)
**Absolute File Paths**

Complete list of all relevant files with absolute paths:
- Generated documentation paths
- Controller file path
- All domain entities
- All DTOs and models
- All service interfaces and implementations
- Algorithm and plugin interfaces
- Data access layer files
- Exception classes
- Unit test files
- Plugin directories

**Use this file when:**
- Need exact file paths for navigation
- Setting up IDE configurations
- Creating development references
- Organizing documentation

---

## Quick Navigation Guide

### If you need to...

**Understand API endpoints:**
- Start with: SCORING_STRATEGY_QUICK_REFERENCE.md (Endpoint Summary Table)
- Deep dive: SCORING_STRATEGY_API_DOCUMENTATION.md (Sections 2 & 11)

**Learn data structures:**
- Quick overview: SCORING_STRATEGY_QUICK_REFERENCE.md (Key Classes section)
- Complete details: SCORING_STRATEGY_API_DOCUMENTATION.md (Section 3)

**Understand configuration:**
- Examples: SCORING_STRATEGY_QUICK_REFERENCE.md (Configuration Types section)
- Full spec: SCORING_STRATEGY_API_DOCUMENTATION.md (Section 3.3 & 11)

**Find source files:**
- Complete list: FILE_PATHS.txt
- Organization: SCORING_STRATEGY_SUMMARY.txt (KEY FILES & LOCATIONS)
- Quick lookup: SCORING_STRATEGY_QUICK_REFERENCE.md (File Locations)

**Understand business logic:**
- Rules: SCORING_STRATEGY_QUICK_REFERENCE.md (Business Logic Rules)
- Complete guide: SCORING_STRATEGY_API_DOCUMENTATION.md (Section 9)

**Build API calls:**
- Examples: SCORING_STRATEGY_API_DOCUMENTATION.md (Section 11)
- Quick reference: SCORING_STRATEGY_QUICK_REFERENCE.md (Configuration Types)

**Handle errors:**
- Exception reference: SCORING_STRATEGY_QUICK_REFERENCE.md (Exceptions)
- Complete guide: SCORING_STRATEGY_API_DOCUMENTATION.md (Section 8)

**Understand architecture:**
- Overview: SCORING_STRATEGY_SUMMARY.txt (ARCHITECTURE LAYERS)
- Detailed: SCORING_STRATEGY_API_DOCUMENTATION.md (Sections 5, 6, 7)

---

## Key Concepts Summary

### What is Scoring Strategy?
A system for managing point-scoring algorithms in the ThemePark application. Supports both native built-in strategies and extensible plugin-based strategies.

### Core Features
1. **Multiple Strategy Types**: 3 native types + unlimited plugin strategies
2. **Full CRUD Operations**: Create, Read, Update, Delete with validation
3. **Single Active Strategy**: Only one strategy can be active at a time
4. **Plugin Architecture**: Extensible system for custom strategies
5. **Type-Safe Configuration**: Polymorphic configuration objects
6. **Role-Based Access**: Park Administrator authorization required

### Three Native Strategy Types
1. **PuntuacionPorAtraccion** (Attraction Points)
   - Assigns fixed points per attraction type
   - Types: MontañaRusa, Simulador, Espectaculo, ZonaInteractiva

2. **PuntuacionCombo** (Combo Bonus)
   - Bonus points for visiting multiple attractions within time window
   - Parameters: time window, bonus multiplier, minimum attractions

3. **PuntuacionPorEvento** (Event Points)
   - Points awarded for event participation
   - Parameters: points, event identifier

### API Endpoints (9 Total)
| HTTP Method | Endpoint | Purpose |
|-----------|----------|---------|
| GET | /scoring/strategies | List all strategies |
| GET | /scoring/strategies/{nombre} | Get specific strategy |
| POST | /scoring/strategies | Create strategy |
| PATCH | /scoring/strategies/{nombre} | Update strategy |
| PATCH | /scoring/strategies/{nombre}/activate | Activate strategy |
| PATCH | /scoring/strategies/deactivate | Deactivate strategy |
| DELETE | /scoring/strategies/{nombre} | Delete strategy |
| GET | /scoring/strategies/available-types | List available types |
| GET | /scoring/strategies/config-schema/{typeId} | Get form schema |

---

## Architecture Overview

```
HTTP Request
    ↓
[AuthenticationFilter] → [AuthorizationFilter]
    ↓
ScoringStrategyController
    ↓
IScoringStrategyService
    ├─ Validation
    ├─ Plugin Loader (for plugins)
    ├─ Algorithm Factory
    └─ IScoringStrategyRepository
        ↓
        Entity Framework Core
        ↓
        Database
```

---

## File Organization

```
ThemePark/
├── ThemeParkApi/
│   ├── Controllers/
│   │   └── ScoringStrategyController.cs
│   └── Plugins/
├── ThemePark.Domain/
│   ├── Entities/
│   │   ├── ScoringStrategy.cs
│   │   └── Configuracion*.cs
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
├── ThemePark.IBusinessLogic/
│   ├── IScoringStrategyService.cs
│   ├── IScoringStrategyPlugin.cs
│   ├── IScoringAlgorithm.cs
│   ├── IScoringAlgorithmFactory.cs
│   ├── IPluginLoader.cs
│   └── Exceptions/
│       └── ScoringStrategyException.cs
├── ThemePark.BusinessLogic/
│   └── ScoringStrategy/
│       ├── ScoringStrategyService.cs
│       ├── ScoringAlgorithmFactory.cs
│       └── ScoringStrategyPluginLoader.cs
├── ThemePark.IDataAccess/
│   ├── IScoringStrategyRepository.cs
│   └── Exceptions/
│       └── ScoringStrategyNotFoundException.cs
├── ThemePark.DataAccess/
│   └── Repositories/
│       └── ScoringStrategyRepository.cs
└── ThemePark.Test*/
    ├── ScoringStrategyControllerTest.cs
    ├── ScoringStrategyServiceTests.cs
    ├── ScoringStrategyRepositoryTests.cs
    └── ScoringStrategyTests.cs
```

---

## Development Workflow

### Step 1: Understand the API
- Read: SCORING_STRATEGY_API_DOCUMENTATION.md (Section 2)
- Reference: SCORING_STRATEGY_QUICK_REFERENCE.md (API Endpoints section)

### Step 2: Plan Your Data Structure
- Review: Configuration Types in SCORING_STRATEGY_QUICK_REFERENCE.md
- Understand: DTOs in SCORING_STRATEGY_API_DOCUMENTATION.md (Section 3)

### Step 3: Build Request Payloads
- Examples: SCORING_STRATEGY_API_DOCUMENTATION.md (Section 11)
- Templates: SCORING_STRATEGY_QUICK_REFERENCE.md (Configuration Types)

### Step 4: Handle Responses
- Structure: SCORING_STRATEGY_API_DOCUMENTATION.md (Endpoints sections)
- Examples: SCORING_STRATEGY_API_DOCUMENTATION.md (Section 11)

### Step 5: Implement Validation
- Rules: SCORING_STRATEGY_SUMMARY.txt (VALIDATION & CONSTRAINTS)
- Details: SCORING_STRATEGY_API_DOCUMENTATION.md (Section 9)

### Step 6: Handle Errors
- Exceptions: SCORING_STRATEGY_QUICK_REFERENCE.md (Exceptions)
- Full guide: SCORING_STRATEGY_API_DOCUMENTATION.md (Section 8)

---

## Important Notes

### Authentication
All endpoints require:
1. `[AuthenticationFilter]` - User must be authenticated
2. `[AuthorizationFilterAttribute("AdministradorParque")]` - Must be Park Administrator

### Single Active Strategy
Only one strategy can be active at a time. Attempting to activate a strategy when another is active will fail.

### Plugin Configuration
- Stored as JSON in database
- Deserialized on-demand
- Must implement IScoringStrategyPlugin
- Must validate configuration before creation

### Configuration Validation
- All required fields must be present
- No extra properties allowed (JsonUnmappedMemberHandling.Disallow)
- Discriminator "tipo" must match configuration type
- All validation done before persistence

### Update Limitations
- Only native strategies can be updated
- Update only changes description and configuration
- Cannot change strategy name or type
- Plugin strategies cannot be updated

### Deletion Constraints
- Cannot delete active strategy
- Only inactive strategies can be deleted
- Strategy must exist to be deleted

---

## Related Resources

### Plugin System
- Interface: IScoringStrategyPlugin
- Loader: IPluginLoader
- Location: /ScoringStrategies/ScoringStrategyPlugins/

### Algorithm System
- Interface: IScoringAlgorithm
- Factory: IScoringAlgorithmFactory
- Creates algorithm instances based on strategy type

### Points Calculation
- Method: IScoringStrategyService.CalculateVisitPoints()
- Returns: int (points)
- Input: Visit, List<Visit> (user history)

---

## Document Statistics

| Document | Size | Lines | Focus |
|----------|------|-------|-------|
| API Documentation | 35 KB | 1269 | Complete technical reference |
| Quick Reference | 9.7 KB | 338 | Fast lookup guide |
| Summary | 16 KB | 435 | Comprehensive overview |
| File Paths | 4.3 KB | 65 | Absolute paths |
| Index | This file | - | Navigation guide |

**Total:** 64+ KB of documentation covering all aspects of the Scoring Strategy system

---

## Support & Maintenance

These documents are auto-generated from the codebase and include:
- All 9 API endpoints
- All DTOs and entities
- Complete business logic
- Full exception handling
- Architecture details
- Code examples
- Integration points

For any updates or corrections needed, refer to the source code locations listed in FILE_PATHS.txt.

---

## Document Version Info

Generated: 2025-11-04
Branch: feat/ScoringStrategyUI
Project: ThemePark (305108-282542-281987)
Framework: ASP.NET Core with Entity Framework Core
Language: C# with System.Text.Json

