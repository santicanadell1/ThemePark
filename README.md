# ThemePark

Plataforma de gestión para un parque temático: control de acceso a atracciones por QR/NFC, gamificación con puntaje configurable, mantenimiento preventivo y un sistema de recompensas canjeables — con una API REST en .NET y una SPA en Angular.

Este proyecto es el entregable del obligatorio de **Diseño de Aplicaciones 2** (Universidad ORT Uruguay, 2025), desarrollado en dos entregas. La primera entrega fue solo backend (API REST); la segunda agregó el frontend completo en Angular y extendió la arquitectura con un sistema de gamificación configurable en runtime, mantenimiento preventivo de atracciones y un sistema de **plugins dinámicos** cargados por reflection.

![Landing de ThemePark](Datos/img/landing.png)

*Pantalla de bienvenida de la SPA en Angular, con las cuatro funcionalidades principales del parque: atracciones, gestión de tickets, perfil de usuario y niveles de membresía.*

---

## Qué hace

- **Control de acceso a atracciones** por código QR o pulsera NFC, validando aforo, edad mínima e incidencias activas antes de dejar entrar a un visitante.
- **Gamificación configurable**: los puntos que gana un visitante dependen de una estrategia de puntaje activa (por atracción, por combo de atracciones en una ventana de tiempo, o por evento especial), que un administrador puede cambiar en runtime.
- **Sistema de recompensas**: los visitantes canjean puntos acumulados por recompensas con stock y nivel de membresía requerido; cada canje queda en un historial auditable.
- **Mantenimiento preventivo**: un administrador programa mantenimientos de una atracción, que la bloquea automáticamente para nuevos ingresos y genera una incidencia temporal que se resuelve sola al terminar.
- **Historial de puntuación completo** por visitante: qué evento sumó puntos, con qué estrategia estaba activa en ese momento y cuándo.
- **Roles de usuario** (Visitante, Administrador, Operador) con autenticación JWT y control de acceso tanto en la API como en la UI.
- **Sistema de plugins dinámicos**: nuevas estrategias de puntaje se pueden agregar como una DLL externa, sin recompilar ni tocar el código de la aplicación principal.

---

## Arquitectura

**Clean Architecture** en 8 proyectos productivos (más 6 de testing, uno por capa), con las dependencias apuntando siempre hacia el centro:

```
Domain          → entidades de negocio puras, sin dependencias externas (el núcleo)
Models          → DTOs de request/response, depende solo de Domain
IDataAccess     → interfaces de repositorios
IBusinessLogic  → interfaces de servicios de negocio
DataAccess      → repositorios con Entity Framework Core (implementa IDataAccess)
BusinessLogic   → lógica de negocio y algoritmos de scoring (implementa IBusinessLogic)
ServiceFactory  → configuración centralizada de inyección de dependencias
ThemeParkApi    → controllers REST, filtros de excepciones y autenticación
```

En la primera entrega, aunque el código respetaba Clean Architecture a nivel lógico, los archivos `.csproj` tenían dependencias físicas que rompían esa regla — la API terminaba conociendo capas internas por acoplamiento oculto en el proyecto, aunque el código en sí solo usara interfaces. En la segunda entrega se corrigió esto explícitamente: cada proyecto depende únicamente de lo que declara en sus `usings`, y `Domain` no depende de nada.

Esta separación es lo que hizo viable el TDD real: los tests de `BusinessLogic` mockean repositorios sin levantar base de datos, los tests de `Controllers` mockean servicios sin levantar la lógica de negocio, y los tests de `DataAccess` corren contra una base de datos EF In-Memory.

---

## Decisiones y patrones de diseño

- **Strategy Pattern para el scoring**: `IScoringAlgorithm` define un único método (`CalculatePoints`), y tres implementaciones concretas (por atracción, por combo, por evento) calculan puntos de forma completamente distinta. `RankingService` trabaja contra la interfaz sin saber cuál está activa, y una `ScoringAlgorithmFactory` decide cuál instanciar según la configuración guardada.
- **Herencia justificada, no por costumbre**: hay tres jerarquías de dominio (`Rol`, `Ticket`, `Configuracion`) y en cada una se documentó explícitamente *por qué* herencia y no composición — por ejemplo, en `Configuracion` las tres subclases (por combo, por atracción, por evento) tienen propiedades completamente distintas entre sí, así que meterlas todas en una sola clase con campos nullable hubiera sido peor que la herencia.
- **Sistema de plugins con reflection**: `ScoringStrategyPluginLoader` explora una carpeta `/Plugins` en el arranque, valida qué DLLs implementan `IScoringStrategyPlugin` y las registra en un catálogo. Incluye una implementación de ejemplo (`PuntuacionPorHora`, en un assembly separado `ScoringStrategyPlugins.dll`) para demostrar que un tercero puede extender el sistema sin recompilarlo. Limitación reconocida: los plugins se cargan solo al inicio, sin hot-swap ni verificación de firma — documentado como algo a resolver antes de un entorno productivo real, no como un descuido.
- **Manejo de excepciones centralizado**: un `ExceptionFilter` global mapea cada tipo de excepción de negocio a su código HTTP (`ResourceNotFoundException` → 404, `DuplicateResourceException` → 409, etc.), así los controllers quedan en 2-3 líneas por endpoint sin try/catch repetido en ningún lado.
- **Table Per Hierarchy en Entity Framework**: `Rol`, `Ticket` y `Configuracion` se mapean cada una a una sola tabla con columna discriminadora, en vez de una tabla por subclase — simplifica las queries y deja que EF instancie la subclase correcta al leer.

---

## Testing

- **500+ tests automatizados**, con cobertura superior al 90% en Domain, DataAccess y BusinessLogic (medida con coverage de .NET).
- Estrategia de testing diferenciada por capa: mocks de repositorios en tests de `BusinessLogic`, mocks de servicios en tests de `Controllers`, y base de datos EF In-Memory en tests de `DataAccess` — decisión tomada después de investigar cuándo conviene cada enfoque, para evitar que todo terminara siendo tests de integración end-to-end (mucho más lentos).
- CI con GitHub Actions corriendo build, tests y análisis de código en cada push a `main` y `develop`.

---

## Frontend (Angular)

SPA en Angular 19, organizada por *feature modules* (`attractions/`, `users/`, `events/`, `rewards/`, `plugins/`) más una carpeta `core/` para servicios singleton, guards e interceptors compartidos.

- **`AuthInterceptor`** adjunta el JWT a cada request saliente y redirige a login si el backend responde 401.
- **`AuthGuard`** protege rutas según autenticación y rol.
- Reactive Forms con validación en tiempo real para todos los formularios complejos (crear recompensa, programar mantenimiento, configurar estrategia de puntaje).
- Regla autoimpuesta de máximo 400 líneas por archivo, y tipado estricto en TypeScript sin usar `any`.
- Decisión explícita de **no usar una librería de componentes UI** (se evaluó Angular Material) — todos los componentes visuales están construidos desde cero con CSS.

---

## Stack

**Backend:** C# · .NET 8 · ASP.NET Core · Entity Framework Core (Code First)
**Base de datos:** SQL Server
**Auth:** JWT con claims por rol
**Frontend:** Angular 19 · TypeScript · Reactive Forms
**Testing:** xUnit/MSTest, TDD, EF In-Memory
**Infra:** Docker · Docker Compose · GitHub Actions (CI)

---

## Cómo levantarlo

Requiere Docker.

```bash
docker compose up -d
```

Ver `Datos/Guía de Deploy - ThemePark Application-2.pdf` para el detalle de configuración de variables de entorno y despliegue.

---

## Documentación

- [Documentación completa (segunda entrega)](Datos/Documentacion%20Segundo%20Obligatorio.pdf) — arquitectura, justificación de patrones, persistencia, sistema de plugins y diseño del frontend.
- [Letra del primer obligatorio](Datos/LetraObligatorio1.pdf) — consigna original: solo backend, probado con Postman.
- [Letra del segundo obligatorio](Datos/LetraObligatorio2.pdf) — consigna de la extensión: frontend Angular, recompensas, mantenimiento preventivo y plugins dinámicos.
- [Guía de deploy](Datos/Guía%20de%20Deploy%20-%20ThemePark%20Application-2.pdf)

---

## Equipo

Proyecto desarrollado en equipo de tres para el obligatorio de Diseño de Aplicaciones 2 (Universidad ORT Uruguay, 2025).
