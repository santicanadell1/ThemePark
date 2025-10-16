# Capa de Business Logic

## La Orquestación del Negocio

La capa de BusinessLogic orquesta los repositorios y aplica las reglas de negocio del parque. Tenemos servicios para cada área: `AttractionsBusinessLogic`, `UserService`, `EventService`, `TicketsBusinessLogic`, `RankingService`, `AuthService`, y `ScoringStrategyService`. Cada uno recibe repositorios vía constructor, ejecuta validaciones complejas, y retorna entidades de Domain (no Models).

## La Jerarquía: Algoritmos de Puntuación

Lo más importante de BusinessLogic es el **sistema de algoritmos de puntuación**, que implementa el patrón Strategy. El sistema de gamificación necesita flexibilidad: las reglas de puntos cambian en runtime según qué estrategia esté activa (puntaje fijo por atracción, bonos por combos, multiplicadores en eventos).

### Estructura de la Jerarquía

La interfaz base `IScoringAlgorithm` define un único método:
```csharp
int CalculatePoints(Visit visit, Configuracion configuration, List<Visit> userVisits);
```

Las tres implementaciones concretas son:

**PuntuacionPorAtraccionAlgorithm**: Busca en el diccionario de `ConfiguracionPorAtraccion` cuántos puntos vale cada tipo de atracción. Hace cast a `ConfiguracionPorAtraccion` para acceder al diccionario `Valores`. Necesita `IAttractionRepository` para obtener el tipo de atracción.

**PuntuacionComboAlgorithm**: Bonifica visitar múltiples atracciones en una ventana temporal. Hace cast a `ConfiguracionPorCombo`, filtra visitas recientes dentro de la ventana temporal, y si alcanza el mínimo de atracciones, suma el bonus. No necesita repositorios.

**PuntuacionPorEventoAlgorithm**: Multiplica puntos durante eventos especiales. Hace cast a `ConfiguracionPorEvento`, valida que la visita ocurra durante el evento y en una atracción incluida, y multiplica los puntos base. Necesita `IEventRepository`.

### La Factory

`ScoringAlgorithmFactory` crea instancias según el `TipoEstrategia`:
```csharp
return tipoEstrategia switch
{
    TipoEstrategia.PuntuacionPorAtraccion => new PuntuacionPorAtraccionAlgorithm(_attractionRepository),
    TipoEstrategia.PuntuacionCombo => new PuntuacionComboAlgorithm(),
    TipoEstrategia.PuntuacionPorEvento => new PuntuacionPorEventoAlgorithm(_eventRepository),
    _ => throw ScoringStrategyException.UnsupportedAlgorithmType(...)
};
```

La factory centraliza la creación y maneja la inyección de repositorios a los algoritmos que los necesitan.

### Justificación Técnica

**Patrón Strategy**: Cada algoritmo encapsula una forma diferente de calcular puntos. El cliente (`RankingService`) trabaja con `IScoringAlgorithm` sin conocer la implementación concreta, permitiendo cambiar el algoritmo en runtime.

**Open/Closed Principle**: Para agregar una estrategia nueva, solo creamos una clase que implemente `IScoringAlgorithm` y la registramos en la factory. No modificamos código existente.

**Integración con Domain**: Cada algoritmo corresponde a un subtipo de `Configuracion`:
- `ConfiguracionPorAtraccion` → `PuntuacionPorAtraccionAlgorithm`
- `ConfiguracionPorCombo` → `PuntuacionComboAlgorithm`
- `ConfiguracionPorEvento` → `PuntuacionPorEventoAlgorithm`

**¿Por qué Interface?** No hay comportamiento común entre algoritmos más allá de la firma del método. Una interfaz nos da flexibilidad sin heredar lógica innecesaria.

## El Resto de los Servicios

Los otros servicios son más directos: reciben repositorios, validan datos, aplican reglas, y retornan entidades. `AttractionsBusinessLogic` maneja atracciones, aforo e incidencias. `UserService` gestiona usuarios y roles. `EventService` maneja eventos. `TicketsBusinessLogic` valida tickets. `AuthService` maneja autenticación JWT. `RankingService` calcula rankings usando los algoritmos de puntuación.
