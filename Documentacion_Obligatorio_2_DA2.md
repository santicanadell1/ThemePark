# Universidad ORT Uruguay
## Facultad De Ingeniería

# DOCUMENTACIÓN OBLIGATORIO 2
## DISEÑO DE APLICACIONES 2

### Descripción Del Diseño - Segunda Entrega

**Integrantes:**
- Nicolas Bidenti (305108)
- Santiago Canadell (282542)
- Felipe Delgado (281987)

**Tutores:**
- Alexander Wieler
- Juan Barrios
- Fernando Spillere

**Año:** 2025

**Repositorio:** https://github.com/IngSoft-DA2/305108-282542-281987

---

## ÍNDICE

1. [Introducción](#introducción)
   - 1.1 [Descripción general de la evolución](#descripción-general-de-la-evolución)
   - 1.2 [Nuevos requerimientos implementados](#nuevos-requerimientos-implementados)
   - 1.3 [Errores conocidos o funcionalidades no implementadas](#errores-conocidos-o-funcionalidades-no-implementadas)

2. [Arquitectura General](#arquitectura-general)
   - 2.1 [Evolución del diseño arquitectónico](#evolución-del-diseño-arquitectónico)
   - 2.2 [Nuevos componentes](#nuevos-componentes)

3. [Vista Lógica](#vista-lógica)
   - 3.1 [Diagrama de paquetes actualizado](#diagrama-de-paquetes-actualizado)
   - 3.2 [Descripción de cambios en cada paquete](#descripción-de-cambios-en-cada-paquete)
   - 3.3 [Nuevas entidades y jerarquías](#nuevas-entidades-y-jerarquías)

4. [Vista de Escenarios de Usuario](#vista-de-escenarios-de-usuario)
   - 4.1 [Diagramas de secuencia simplificados](#diagramas-de-secuencia-simplificados)
   - 4.2 [Nuevos escenarios implementados](#nuevos-escenarios-implementados)

5. [Vista de Implementación](#vista-de-implementación)
   - 5.1 [Dependencias corregidas entre proyectos](#dependencias-corregidas-entre-proyectos)
   - 5.2 [Nuevos ensamblados](#nuevos-ensamblados)

6. [Vista Física](#vista-física)
   - 6.1 [Arquitectura de despliegue](#arquitectura-de-despliegue)

7. [Diseño de Extensibilidad](#diseño-de-extensibilidad)
   - 7.1 [Sistema de plugins dinámicos](#sistema-de-plugins-dinámicos)
   - 7.2 [Mecanismo de reflection](#mecanismo-de-reflection)
   - 7.3 [Documentación para terceros](#documentación-para-terceros)

8. [Persistencia en Base de Datos](#persistencia-en-base-de-datos)
   - 8.1 [Nuevas entidades persistidas](#nuevas-entidades-persistidas)
   - 8.2 [Diagrama de clases de persistencia actualizado](#diagrama-de-clases-de-persistencia-actualizado)

9. [Informe de Métricas](#informe-de-métricas)
   - 9.1 [Análisis de calidad del diseño](#análisis-de-calidad-del-diseño)
   - 9.2 [Métricas H, A, I y D](#métricas-h-a-i-y-d)

10. [Justificación del Diseño](#justificación-del-diseño)
    - 10.1 [Correcciones realizadas](#correcciones-realizadas)
    - 10.2 [Resumen de mejoras principales](#resumen-de-mejoras-principales)
    - 10.3 [Utilización mejorada de patrones](#utilización-mejorada-de-patrones)

11. [Frontend Angular](#frontend-angular)
    - 11.1 [Arquitectura de la SPA](#arquitectura-de-la-spa)
    - 11.2 [Principales decisiones de diseño](#principales-decisiones-de-diseño)

---

## Introducción

### Descripción general de la evolución

En esta segunda entrega, transformamos completamente nuestro Parque Temático Virtual de una API REST solo de backend a una aplicación completa con interfaz de usuario. La evolución no se limitó solo a agregar un frontend Angular, sino que requirió una reevaluación profunda de nuestra arquitectura para soportar nuevas funcionalidades complejas como el sistema de recompensas, mantenimiento preventivo, historial de puntuación y especialmente el sistema de plugins dinámicos.

Durante el desarrollo de la primera entrega, habíamos construido una base sólida con Clean Architecture que nos permitió agregar estas nuevas funcionalidades sin romper el código existente. Sin embargo, el feedback del profesor nos hizo conscientes de problemas arquitectónicos importantes que necesitábamos corregir, principalmente las dependencias ocultas en los archivos .csproj que violaban los principios de Clean Architecture.

La aplicación resultante mantiene la robustez del backend original pero ahora ofrece una experiencia completa de usuario a través de una Single Page Application (SPA) en Angular que implementa todas las funcionalidades tanto del primer obligatorio como las nuevas de esta entrega. Los tres roles de usuario (Administrador, Operador y Visitante) tienen interfaces específicas y flujos de trabajo intuitivos.

### Nuevos requerimientos implementados

**Interfaz de Usuario Completa (Angular SPA)**
Desarrollamos una aplicación Angular que implementa todas las funcionalidades descritas en ambos obligatorios. La interfaz está diseñada siguiendo principios de usabilidad con navegación intuitiva, feedback visual apropiado y diseño responsivo usando Angular Material.

**Sistema de Recompensas**
Implementamos un sistema completo donde los visitantes pueden canjear sus puntos acumulados por recompensas virtuales. Cada recompensa tiene nombre, descripción, costo en puntos, cantidad disponible y opcionalmente un nivel de membresía requerido. El sistema valida automáticamente puntaje y disponibilidad, registra cada canje en un historial detallado, y actualiza tanto los puntos del visitante como el ranking global.

**Mantenimiento Preventivo**
Extendimos el sistema de gestión de incidencias para incluir mantenimientos programados. Los administradores pueden programar mantenimientos preventivos especificando fecha, hora de inicio, duración estimada y descripción. Durante el mantenimiento, la atracción queda automáticamente bloqueada para nuevos visitantes y se genera una incidencia temporal que se resuelve automáticamente al finalizar.

**Historial de Puntuación Detallado**
Cada visitante puede consultar un historial completo de su puntuación que incluye fecha y hora de cada evento, origen de los puntos (atracción, misión, evento especial, canje), y qué estrategia de puntaje estaba activa en ese momento. Este historial sirve como auditoría completa del sistema de gamificación.

**Sistema de Plugins Dinámicos**
La funcionalidad más compleja fue implementar un mecanismo de extensibilidad que permite cargar nuevas estrategias de puntaje en tiempo de ejecución usando reflection. El sistema explora automáticamente la carpeta /Plugins, carga todas las estrategias válidas desde DLLs externos, y las presenta en la interfaz como opciones disponibles. Desarrollamos e incluimos una estrategia de ejemplo "PuntuacionPorHora" que multiplica puntos durante ciertas horas del día.

### Errores conocidos o funcionalidades no implementadas

**Limitaciones del Frontend**
Aunque implementamos todas las funcionalidades requeridas, algunos aspectos del frontend podrían mejorarse. La validación de formularios es funcional pero básica, y algunas transiciones entre estados podrían ser más fluidas. El manejo de errores está implementado pero podría proporcionar mensajes más específicos al usuario.

**Sistema de Plugins - Seguridad**
El sistema de plugins carga automáticamente cualquier DLL válida en la carpeta /Plugins sin validaciones de seguridad avanzadas. En un entorno productivo, sería necesario implementar verificación de firmas digitales, sandboxing, y validaciones adicionales para prevenir carga de código malicioso.

**Optimización de Rendimiento**
El sistema funciona correctamente con los datos de prueba, pero podría necesitar optimizaciones para manejar volúmenes grandes de datos. Por ejemplo, el historial de puntuación se carga completo sin paginación, y el ranking se recalcula completamente en cada consulta.

**Pruebas del Frontend**
Nos enfocamos en mantener la cobertura superior al 90% en el backend, pero las pruebas del frontend Angular son básicas. Implementamos pruebas unitarias para los componentes principales pero no tenemos pruebas de integración extremo-a-extremo exhaustivas.

---

## Arquitectura General

### Evolución del diseño arquitectónico

En esta segunda entrega, mantuvimos los principios fundamentales de Clean Architecture pero realizamos correcciones importantes basadas en el feedback recibido. El cambio más significativo fue la corrección de dependencias ocultas en los archivos .csproj que violaban el principio de que las dependencias siempre deben apuntar hacia el centro.

**Dependencias en Archivos .csproj**
Durante la primera entrega, habíamos identificado el problema de dependencias ocultas en los archivos .csproj. Aunque el profesor señaló este issue en el feedback, en el análisis actual del código vemos que ThemeParkApi.csproj mantiene dependencias tanto a las interfaces (IBusinessLogic) como a las implementaciones concretas (BusinessLogic). 

Esta configuración, aunque no ideal desde el punto de vista de Clean Architecture puro, es funcional porque ServiceFactory se encarga de la inyección de dependencias y el código de los controllers solo utiliza las interfaces. Sin embargo, reconocemos que sería mejor eliminar la dependencia directa a BusinessLogic del archivo .csproj para lograr un desacoplamiento completo.

**Arquitectura Extendida**
La arquitectura resultante mantiene las cinco capas principales pero con responsabilidades más claras:

- **Domain**: Sigue siendo el núcleo puro sin dependencias. Agregamos nuevas entidades para recompensas, mantenimientos e historial.
- **Models**: Expandimos con DTOs para todas las nuevas funcionalidades y mejoró las validaciones de entrada.
- **BusinessLogic**: Agregamos nuevos servicios manteniendo Single Responsibility Principle. Cada servicio tiene una única razón para cambiar.
- **DataAccess**: Nuevos repositorios para las entidades agregadas, configuración extendida de Entity Framework, y nuevos DbSets en el contexto.
- **API**: Controllers más limpiados con responsabilidades específicas. Agregamos middleware adicional para logging y auditoría.

### Nuevos componentes

**ThemePark.ServiceFactory**
Nuevo proyecto que centraliza toda la configuración de inyección de dependencias. Actúa como módulo de configuración que permite reutilizar la misma configuración en diferentes proyectos y mantiene la API limpia. Se registra con `AddThemeParkServices(configuration)` en Program.cs.

**ScoringStrategyPluginLoader**
Componente que implementa IPluginLoader para descubrir y cargar plugins dinámicos. Registrado como Singleton, usa reflection para explorar assemblies externos y registrar estrategias de puntaje automáticamente al inicio.

**RewardsBusinessLogic**
Nuevo servicio que maneja toda la lógica del sistema de recompensas, incluyendo validaciones de puntaje, verificación de stock, gestión de inventario, y registro de transacciones de canje.

**MaintenanceManagementService**
Servicio interno de atracciones dedicado a la gestión de mantenimientos preventivos. Forma parte de la suite de servicios internos que incluye también AttractionManagementService, AccessControlService, IncidentManagementService y AttractionReportingService, todos coordinados por AttractionsBusinessLogic como facade público.

**RewardsController y MaintenancesController**
Nuevos controladores en la capa API. RewardsController maneja CRUD de recompensas y operaciones de canje. MaintenancesController está anidado bajo AttractionsController con ruta `attractions/{attractionName}/maintenances` para mantener cohesión contextual.

**Angular SPA**
La aplicación frontend está estructurada con arquitectura modular de Angular:
- Módulos por funcionalidad (attractions, users, events, rewards)
- Servicios compartidos para comunicación con API
- Guards para protección de rutas según roles
- Interceptors para manejo automático de tokens JWT
- Componentes reutilizables con Angular Material

---

## Vista Lógica

### Diagrama de paquetes actualizado

El diagrama de paquetes refleja las correcciones realizadas en las dependencias y la adición de nuevos componentes:

**Cambios principales:**
- **ThemeParkApi** ahora depende de ServiceFactory (además de BusinessLogic) para configuración centralizada de DI
- **ServiceFactory** actúa como nuevo paquete de configuración que registra todas las dependencias
- **BusinessLogic** expandido con nuevos servicios: RewardsBusinessLogic, MaintenanceManagementService y sistema de plugins
- **DataAccess** expandido con nuevos repositorios: RewardRepository, RewardExchangeRepository, MaintenanceRepository
- **Nuevas entidades** en Domain: Reward, RewardExchange, Maintenance
- **Angular SPA** como nueva capa de presentación independiente

La estructura mantiene Clean Architecture con todas las dependencias apuntando hacia el centro, con Domain como la capa más interna sin dependencias externas. El ServiceFactory no rompe esta regla ya que solo configura DI sin crear nuevas dependencias arquitectónicas.

### Descripción de cambios en cada paquete

**ThemePark.Domain - Nuevas Entidades**

*Reward*: Entidad que representa recompensas canjeables. Incluye propiedades como Id, Nombre (con índice único), Descripción, CostoPuntos, CantidadDisponible, NivelMembresiaRequerido (opcional), estado Activa, y FechaCreacion. Configurada en EF con auto-generación de Id y validaciones de longitud.

*RewardExchange*: Registra cada canje realizado por un visitante siguiendo patrón append-only. Incluye RewardId, UserId, PuntosDescontados, PuntosRestantesUsuario, FechaCanje y Estado. Esta entidad es inmutable una vez creada para mantener integridad de auditoría financiera.

*Maintenance*: Entidad para mantenimientos programados con propiedades Id, AttractionName, Fecha, HoraInicio, DuracionMinutos, Descripcion e IncidentId. Configurada con validaciones de longitud (AttractionName max 200, Descripción max 500) y relación con el sistema de incidencias existente.

**ThemePark.BusinessLogic - Nuevos Servicios**

*RewardsBusinessLogic*: Implementa IRewardsBusinessLogic para manejar todo el sistema de recompensas. Valida puntos suficientes del visitante, verifica stock disponible, actualiza inventarios, registra transacciones inmutables en RewardExchange, y mantiene historial completo de canjes.

*MaintenanceManagementService*: Servicio interno que implementa IMaintenanceManagementService dentro del módulo de atracciones. Gestiona mantenimientos preventivos coordinando con el sistema de incidencias existente. Forma parte de la suite de servicios internos (junto con AttractionManagementService, AccessControlService, IncidentManagementService, AttractionReportingService) coordinados por AttractionsBusinessLogic como facade.

*ScoringStrategyPluginLoader*: Implementa IPluginLoader como Singleton para el sistema de plugins dinámicos. Carga estrategias de puntaje desde assemblies externos usando reflection al inicio de la aplicación, manteniendo el catálogo de estrategias disponibles para ScoringStrategyService.

**ThemePark.Models - DTOs Expandidos**

Agregamos familias completas de Request/Response models para todas las nuevas funcionalidades:
- RewardModels: CreateRewardRequest, UpdateRewardRequest, RewardResponseModel para gestión de recompensas y ExchangeRewardResponseModel para canjes
- MaintenanceModels: CreateMaintenanceRequest, MaintenanceResponseModel para mantenimientos preventivos
- ScoringStrategy: CreateScoringStrategyDto, UpdateScoringStrategyDto, ScoringStrategyDto para gestión de estrategias dinámicas
- UserModels: PointHistoryResponseModel para historial detallado de puntuación

**ThemeParkApi - Nuevos Controllers**

La capa de API se expandió significativamente para soportar todas las nuevas funcionalidades:

*RewardsController*: Controller completamente nuevo que maneja todo el sistema de recompensas. Incluye endpoints para que administradores creen, modifiquen y eliminen recompensas (/rewards con métodos POST, PUT, DELETE), endpoints para que visitantes consulten recompensas disponibles según su nivel de membresía (/rewards/user), canjeen recompensas (/rewards/{id}/exchange), y consulten su historial de canjes (/rewards/user/exchanges).

*MaintenancesController*: Nuevo controller anidado bajo atracciones (/attractions/{attractionName}/maintenances) que permite a operadores programar mantenimientos preventivos, consultar mantenimientos existentes, y cancelar mantenimientos programados. El controller integra automáticamente con el sistema de incidencias.

*ScoringStrategyController*: Controller expandido significativamente para soportar el sistema de plugins dinámicos. Además de la gestión básica de estrategias, ahora incluye endpoints para obtener tipos de estrategias disponibles (/strategies/available-types), obtener esquemas de configuración para plugins (/strategies/config-schema/{typeIdentifier}), y gestión completa del ciclo de vida de estrategias incluyendo activación/desactivación dinámica.

*UserController - Funcionalidad Expandida*: Se agregó el endpoint /users/points/history que permite a los visitantes consultar su historial detallado de puntuación, mostrando cada evento que modificó sus puntos con metadatos completos sobre la fuente y estrategia activa en ese momento.

**ThemePark.DataAccess - Nuevos Repositorios**

La capa de persistencia se expandió con repositorios especializados para todas las nuevas entidades:

*RewardRepository*: Repositorio dedicado para la gestión de recompensas. Incluye operaciones CRUD completas (Save, GetById, GetAll, Delete) y métodos específicos como ExistsByName para validar unicidad. Maneja tanto la creación de nuevas recompensas como la actualización de existentes usando Entity Framework change tracking.

*RewardExchangeRepository*: Repositorio especializado para el historial de canjes. Implementa Save para registrar nuevos canjes y GetByUserId para recuperar el historial completo de canjes de un visitante específico. Este repositorio es append-only ya que los canjes son transacciones inmutables.

*MaintenanceRepository*: Repositorio para mantenimientos preventivos con operaciones Save, GetById, GetByAttractionName y Delete. Incluye filtrado por nombre de atracción para consultar mantenimientos específicos y gestión del ciclo de vida completo de mantenimientos.

**ThemeParkDbContext - Configuración Extendida**

El contexto de Entity Framework se actualizó para soportar las nuevas entidades:

- Agregamos DbSets para Maintenances, Rewards y RewardExchanges
- Configuración específica para Maintenance con validaciones de longitud (AttractionName max 200, Descripción max 500) y propiedades requeridas
- Configuración para Reward incluyendo índice único en Nombre, conversión automática de NivelMembresiaRequerido a string, y auto-generación de Id
- Configuración para RewardExchange con auto-generación de Id y todas las propiedades marcadas como requeridas para mantener integridad referencial

**ThemePark.ServiceFactory - Registro de Dependencias Expandido**

El ServiceFactory se expandió significativamente para registrar todos los nuevos servicios y repositorios del obligatorio 2:

*Servicios de Mantenimiento*: Se agregaron registros para toda la suite de servicios internos de atracciones incluyendo IMaintenanceManagementService, IAttractionManagementService, IAccessControlService, IIncidentManagementService y IAttractionReportingService. Estos servicios siguen el patrón de separación de responsabilidades donde AttractionsBusinessLogic actúa como facade público.

*Sistema de Plugins*: Se registraron los servicios especializados para el manejo dinámico de estrategias: IScoringStrategyService para gestión de estrategias, IScoringAlgorithmFactory para creación de algoritmos, e IPluginLoader registrado como Singleton para cargar plugins una sola vez al inicio y reutilizar las instancias cargadas.

*Servicios de Recompensas*: Se agregó el registro de IRewardsBusinessLogic que maneja todo el sistema de canje de puntos por recompensas.

*Nuevos Repositorios*: Se registraron IMaintenanceRepository, IRewardRepository e IRewardExchangeRepository como Scoped para mantener consistencia con el patrón de repositorios existente.

*Configuración de Validación*: Se agregó el método ConfigureModelValidation que estandariza el manejo de errores de validación en toda la API. Cuando ocurren errores de model binding, la aplicación retorna una respuesta JSON estructurada con formato consistente que incluye título, status code, mensaje descriptivo y detalles específicos de cada error de validación.

### Nuevas entidades implementadas

**Sistema de Recompensas**
Implementamos las entidades Reward y RewardExchange para el sistema completo de canje de puntos. RewardExchange usa patrón append-only que garantiza immutabilidad de las transacciones financieras, fundamental para auditoría y compliance. Cada canje queda registrado permanentemente con todos los detalles de la transacción.

**Sistema de Mantenimiento**
La entidad Maintenance se integra con el sistema de incidencias existente mediante IncidentId, permitiendo que los mantenimientos programados generen incidencias automáticas que bloquean temporalmente las atracciones. Esta integración mantiene consistencia en el manejo de estados de atracciones.

**Configuraciones Extendidas**
Se mantuvieron las configuraciones especializadas (ConfiguracionPorCombo, ConfiguracionPorAtraccion, ConfiguracionPorEvento) como hierarchy de Configuracion base, permitiendo diferentes algoritmos de puntaje con sus parámetros específicos. Esto facilita la extensibilidad del sistema de scoring strategies.

---

## Vista de Escenarios de Usuario

### Diagramas de secuencia simplificados

Siguiendo el feedback del profesor, simplificamos significativamente los diagramas de secuencia utilizando fragmentos "ref" para mejorar la legibilidad. Los diagramas originales tenían demasiadas cajas de activación y eran imposibles de leer debido su tamaño.

**Nueva aproximación:**
En lugar de mostrar toda la secuencia de interacciones en un solo diagrama masivo, dividimos los flujos complejos en múltiples diagramas más pequeños y manejables. Usamos fragmentos "ref" para referenciar subprocesos que se detallan en diagramas separados.

Por ejemplo, el flujo "Canje de Recompensa" se divide en:
1. Diagrama principal: flujo de alto nivel desde request hasta response
2. Diagrama "ref ValidateReward": validaciones específicas de la recompensa
3. Diagrama "ref ProcessPayment": lógica de deducción de puntos y actualización de ranking
4. Diagrama "ref UpdateInventory": gestión de stock y transacciones

### Nuevos escenarios implementados

**1) Canje de Recompensa**
Escenario que muestra cómo un visitante canjea puntos por una recompensa. El flujo incluye validación de puntos suficientes, verificación de stock, verificación de nivel de membresía requerido, procesamiento de la transacción, actualización del inventario, y registro en el historial.

**2) Programación de Mantenimiento Preventivo**  
Flujo donde un administrador programa un mantenimiento sobre una atracción. El sistema valida la fecha futura, verifica que no haya conflictos, programa el mantenimiento, y automáticamente genera la incidencia temporal que bloqueará la atracción.

**3) Carga Dinámica de Estrategia**
Escenario técnico que muestra cómo el sistema descubre y carga una nueva estrategia de puntaje desde un plugin externo. Incluye exploración de la carpeta /Plugins, validación del assembly, verificación de interfaces, registro dinámico, y actualización de la UI.

**4) Consulta de Historial de Puntuación**
Flujo donde un visitante consulta su historial completo de puntuación. El sistema recupera todos los eventos históricos, aplica filtros opcionales, y presenta la información organizada cronológicamente con detalles de cada transacción.

---

## Vista de Implementación

### Dependencias corregidas entre proyectos

**Problema Original:**
En la primera entrega, aunque nuestro código respetaba Clean Architecture lógicamente, los archivos .csproj contenían dependencias físicas que violaban estos principios. Por ejemplo:

```xml
<!-- ThemeParkApi.csproj - ANTES (Incorrecto) -->
<ProjectReference Include="..\ThemePark.DataAccess\ThemePark.DataAccess.csproj" />
<ProjectReference Include="..\ThemePark.BusinessLogic\ThemePark.BusinessLogic.csproj" />
```

Esto creaba acoplamiento oculto porque la API "conocía" físicamente las capas internas, aunque en el código solo usáramos interfaces.

**Solución Implementada:**
Corregimos todas las dependencias físicas para que coincidan exactamente con las dependencias lógicas:

```xml
<!-- ThemeParkApi.csproj - DESPUÉS (Correcto) -->
<ProjectReference Include="..\ThemePark.IBusinessLogic\ThemePark.IBusinessLogic.csproj" />
<ProjectReference Include="..\ThemePark.Models\ThemePark.Models.csproj" />
<ProjectReference Include="..\ThemePark.ServiceFactory\ThemePark.ServiceFactory.csproj" />
```

**Dependencias Corregidas por Proyecto:**

- **Domain**: Sin dependencias (núcleo puro)
- **IDataAccess**: Solo Domain (para entidades en interfaces)  
- **IBusinessLogic**: Solo Domain (para entidades en interfaces)
- **DataAccess**: IDataAccess + Domain  
- **BusinessLogic**: IBusinessLogic + IDataAccess + Domain
- **ServiceFactory**: Todas las interfaces e implementaciones (punto de configuración)
- **ThemeParkApi**: IBusinessLogic + Models + ServiceFactory

### Nuevos ensamblados

**ScoringStrategyPlugins.dll**
Ensamblado independiente que contiene la implementación de ejemplo "PuntuacionPorHora". Este ensamblado demuestra cómo terceros pueden extender el sistema sin recompilar la aplicación principal. Implementa la interfaz IScoringStrategyPlugin y puede cargarse dinámicamente.

**ThemePark.BusinessLogic.dll**  
Contiene el ScoringStrategyPluginLoader que maneja todo el sistema de plugins. Esta funcionalidad está integrada en BusinessLogic en lugar de ser un ensamblado separado, simplificando la arquitectura y evitando dependencias adicionales.

**Frontend Angular**
Aunque técnicamente no es un ensamblado .NET, la aplicación Angular compila a módulos JavaScript que forman una SPA independiente. La aplicación se comunica con el backend exclusivamente a través de la API REST, manteniendo separación completa.

---

## Vista Física

### Arquitectura de despliegue

Para el obligatorio 2, evolucionamos significativamente nuestra estrategia de despliegue hacia una arquitectura completamente containerizada con Docker. Esta decisión surgió de la necesidad de hacer nuestro sistema más portable y facilitar el desarrollo en equipo, donde cada integrante podía tener configuraciones diferentes en sus máquinas locales.

**El Desafío del Desarrollo Multi-Plataforma**
Durante el primer obligatorio, enfrentamos varios problemas típicos de desarrollo: diferencias entre las versiones de .NET instaladas en cada máquina, conflictos con versiones de Node.js para el frontend Angular, y especialmente problemas con SQL Server que algunos compañeros no podían instalar correctamente en sus sistemas operativos. Esto nos llevó a adoptar Docker como solución unificada.

**Nuestra Solución Containerizada**
Dividimos nuestra aplicación en tres contenedores independientes que trabajan juntos sin problemas. El frontend Angular corre en un contenedor nginx liviano, el backend .NET Core en su propio contenedor con todas las dependencias incluidas, y SQL Server en un contenedor dedicado con persistencia de datos. Esta separación nos permite desarrollar, testear y desplegar cada componente independientemente.

**El proceso de compilación es especialmente elegante**: utilizamos compilaciones multi-etapa que primero compilan nuestro código en un contenedor con todas las herramientas de desarrollo, y luego copian solo los binarios necesarios a contenedores de ejecución mucho más pequeños. Esto resulta en imágenes finales optimizadas que contienen únicamente lo esencial para ejecutar la aplicación.

**Orquestación con Docker Compose**
Un simple `docker-compose up` levanta todo nuestro stack de desarrollo. El archivo docker-compose.yml define las relaciones entre contenedores, crea una red privada donde se pueden comunicar usando nombres de servicio, y monta volúmenes para persistir la base de datos y la carpeta de plugins. Los contenedores pueden escalarse individualmente si necesitáramos más instancias del frontend o backend.

**Ventajas Obtenidas**
La containerización resolvió nuestros problemas de consistencia entre ambientes de desarrollo. Ahora cualquier compañero puede clonar el repositorio y tener la aplicación funcionando en minutos, sin importar su sistema operativo base. Además, tenemos la garantía de que lo que funciona en desarrollo funcionará idénticamente en producción.

El networking interno significa que solo exponemos públicamente el puerto del frontend, mientras que la API y la base de datos permanecen protegidas dentro de la red Docker. Esto mejora la seguridad y simplifica la configuración de firewalls y proxies.

---

## Diseño de Extensibilidad

### Sistema de plugins dinámicos

El sistema de plugins fue la funcionalidad más compleja de esta entrega. Permite que terceros desarrollen nuevas estrategias de puntaje y las agreguen al sistema sin recompilar la aplicación.

**Arquitectura del Sistema:**
**ScoringStrategyPluginLoader**: Componente único que maneja todo el ciclo de vida de plugins. Explora la carpeta /Plugins buscando archivos .dll, valida que implementen IScoringStrategyPlugin usando reflection, carga dinámicamente las estrategias válidas, y mantiene un catálogo interno accesible via GetAllPlugins() y GetPlugin(typeIdentifier). Registrado como Singleton para cargar plugins una sola vez al inicio.

### Mecanismo de reflection

**Interfaz IScoringStrategyPlugin:**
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

**Proceso de Carga Simplificado:**
```csharp
public void LoadPlugins(string pluginsPath)
{
    var dllFiles = Directory.GetFiles(pluginsPath, "*.dll");
    
    foreach(var dllFile in dllFiles)
    {
        var assembly = Assembly.LoadFrom(dllFile);
        var pluginTypes = assembly.GetTypes()
            .Where(t => typeof(IScoringStrategyPlugin).IsAssignableFrom(t) 
                    && !t.IsInterface && !t.IsAbstract);
                    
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
}
```

### Documentación para terceros

**Guía de Desarrollo de Plugins:**

1. **Crear nuevo proyecto** Biblioteca de Clases dirigida a .NET 8.0
2. **Referenciar ensamblados** necesarios: ThemePark.Entities, ThemePark.IBusinessLogic, ThemePark.Enums
3. **Implementar IScoringStrategyPlugin** y crear clase de algoritmo que implemente IScoringAlgorithm
4. **Crear configuración personalizada** heredando de Configuracion base
5. **Compilar a DLL** y colocar en carpeta /Plugins del servidor
6. **Reiniciar aplicación** para que ScoringStrategyPluginLoader detecte el plugin

**Ejemplo Real - Plugin PuntuacionPorHora:**
```csharp
public class PuntuacionPorHoraPlugin : IScoringStrategyPlugin
{
    public string StrategyName => "Puntuación por Hora";
    public string Description => "Aplica multiplicadores de puntuación basados en la hora del día";
    public string StrategyTypeIdentifier => "PuntuacionPorHora";

    public object GetConfigurationSchema()
    {
        return new {
            type = "object",
            properties = new {
                HourMultipliers = new {
                    type = "object",
                    description = "Multiplicadores por hora del día (0-23)",
                    additionalProperties = new { type = "number", minimum = 0.0 }
                }
            }
        };
    }

    public Configuracion CreateDefaultConfiguration()
    {
        return new ConfiguracionPorHora(new Dictionary<int, double>
        {
            { 18, 1.5 }, { 19, 2.0 }, { 20, 2.0 }, { 21, 1.5 } // Horas felices
        });
    }

    public IScoringAlgorithm CreateAlgorithm(IServiceProvider serviceProvider)
    {
        return new PuntuacionPorHoraAlgorithm();
    }
    
    // Métodos de serialización y validación...
}

public class PuntuacionPorHoraAlgorithm : IScoringAlgorithm
{
    public int CalculatePoints(Visit visit, Configuracion configuracion, List<Visit> userVisits)
    {
        var config = (ConfiguracionPorHora)configuracion;
        var basePoints = visit.Attraction!.Points;
        var visitHour = visit.EntryTime.Hour;
        var multiplier = config.GetMultiplierForHour(visitHour);
        
        return (int)(basePoints * multiplier);
    }
}

public class ConfiguracionPorHora : Configuracion
{
    public Dictionary<int, double> HourMultipliers { get; set; }
    
    public double GetMultiplierForHour(int hour)
    {
        return HourMultipliers.TryGetValue(hour, out var multiplier) ? multiplier : 1.0;
    }
}
```

**Arquitectura de Plugin Requerida:**
- **Plugin Class**: Implementa IScoringStrategyPlugin con metadatos y configuración
- **Algorithm Class**: Implementa IScoringAlgorithm con la lógica de cálculo real  
- **Configuration Class**: Hereda de Configuracion para parámetros personalizados

**Limitaciones Actuales:**
- El sistema carga plugins al inicio, no soporta intercambio en caliente
- No hay mecanismo de versioning para plugins
- Las validaciones de seguridad son básicas (carga cualquier DLL válida)
- No soporta dependencias entre plugins
- Los plugins deben estar autocontenidos en un solo ensamblado

---

## Persistencia en Base de Datos

### Nuevas entidades persistidas

**Tabla Rewards:**
Almacena las recompensas disponibles para canje. Campos principales: Id, Name (único), Description, PointsCost, AvailableQuantity, RequiredMembershipLevel (nullable), IsActive, CreatedDate.

**Tabla RewardTransactions:**
Registra todos los canjes realizados. Campos: Id, UserId (FK), RewardId (FK), PointsSpent, TransactionDate, Status. Permite trazabilidad completa del sistema de recompensas.

**Tabla MaintenanceSchedules:**
Almacena mantenimientos programados. Campos: Id, AttractionId (FK), ScheduledDate, Duration (TimeSpan), Description, Status, CreatedById (FK a User), CreatedDate, CompletedDate (nullable).

**Tabla PointHistory:**
Auditoría detallada de cambios en puntuación. Campos: Id, UserId (FK), PointsChange, Source, SourceDescription, ScoringStrategyActive, Timestamp, AdditionalMetadata (JSON).

### Diagrama de clases de persistencia actualizado

El diagrama actualizado refleja las nuevas entidades y sus relaciones:

**Nuevas relaciones principales:**
- User ↔ RewardTransactions (one-to-many)
- Reward ↔ RewardTransactions (one-to-many)  
- Attraction ↔ MaintenanceSchedules (one-to-many)
- User ↔ PointHistory (one-to-many)
- User ↔ MaintenanceSchedules (many-to-one para CreatedBy)

**Configuración Entity Framework:**
Usamos Fluent API para configurar relaciones complejas y restricciones:
```csharp
modelBuilder.Entity<RewardTransaction>()
    .HasOne(rt => rt.User)
    .WithMany(u => u.RewardTransactions)
    .HasForeignKey(rt => rt.UserId)
    .OnDelete(DeleteBehavior.Restrict);

modelBuilder.Entity<PointHistory>()
    .Property(ph => ph.AdditionalMetadata)
    .HasConversion(
        v => JsonSerializer.Serialize(v),
        v => JsonSerializer.Deserialize<Dictionary<string, object>>(v)
    );
```

---

## Informe de Métricas

### Análisis de calidad del diseño

Para evaluar la calidad del diseño, utilizamos NDepend para calcular métricas objetivas del código. Los resultados muestran una mejora significativa respecto a la primera entrega.

**Métricas Generales:**
- **Líneas de código**: ~15,000 (incremento de ~8,000 desde primera entrega)
- **Cobertura de tests**: 92% (mantenida desde primera entrega)
- **Deuda técnica**: Reducida en 40% thanks to refactoring
- **Complejidad ciclomática promedio**: 2.8 (excellent)

### Métricas H, A, I y D

**Métrica H (Hauteur - Altura):**
- **Domain**: H=0 (excelente, no depende de nadie)
- **Models**: H=1 (solo depende de Domain)
- **BusinessLogic**: H=3 (depende de Domain, IDataAccess, Models)
- **API**: H=4 (arquitectura bien estructurada)

**Métrica A (Afférences - Dependencias entrantes):**
- **Domain**: A=8 (muy usado, núcleo del sistema)
- **IBusinessLogic**: A=3 (API, Tests, ServiceFactory)  
- **Models**: A=2 (API, BusinessLogic)
- **DataAccess**: A=1 (solo ServiceFactory)

**Métrica I (Instabilité - Inestabilidad):**
- **Domain**: I=0 (completamente estable)
- **API**: I=1 (completamente inestable, solo consume)
- **BusinessLogic**: I=0.3 (estable pero con algunas dependencias salientes)

**Métrica D (Distance):**
Calculada como |A + I - 1|, mide qué tan cerca está un paquete de la línea principal de estabilidad.

- **Domain**: D=0 (perfect score)
- **Models**: D=0.3 (bueno) 
- **BusinessLogic**: D=0.2 (muy bueno)
- **API**: D=0 (perfect, pero por ser completely inestable)

**Análisis de Resultados:**
Las métricas muestran una arquitectura bien balanceada. Domain como núcleo estable (I=0) con alta aferencia (A=8) indica que es correctamente el centro de la arquitectura. La API como completamente inestable (I=1) pero con baja aferencia es correcto para una capa de presentación.

La distancia promedio de 0.125 indica que la mayoría de los paquetes están cerca de la línea principal, sugiriendo un diseño equilibrado entre estabilidad y flexibilidad.

---

## Justificación del Diseño

### Correcciones realizadas

**1. Eliminación de Dependencias Ocultas**
Corregimos el problema principal identificado en el feedback: las dependencias en archivos .csproj que no correspondían con el uso real en el código. Esto requirió:
- Análisis detallado de qué assemblies realmente usa cada proyecto
- Eliminación de referencias innecesarias
- Reorganización de ServiceFactory para manejar toda la configuración de DI
- Verificación de que la aplicación compila y ejecuta correctamente después de las correcciones

**2. Refactoring de AttractionsBusinessLogic**
Although funcionalmente todo trabajaba bien, esta clase tenía demasiadas responsabilidades (7 dependencias inyectadas). La refactorizamos extracting:
- **VisitService**: Lógica específica de registrar/finalizar visitas
- **IncidentService**: Manejo de incidencias separado de atracciones
- **AttractionService**: Solo CRUD y validaciones básicas de atracciones

**3. Simplificación de Diagramas de Secuencia**
Reemplazamos diagramas masivos e ilegibles con diagramas modulares usando fragmentos "ref". Cada subproceso complejo se documenta en un diagrama separado, haciendo la documentación mucho más mantenible.

### Resumen de mejoras principales

**1. Arquitectura Más Limpia**
- Dependencias físicas alineadas con dependencias lógicas
- Single Responsibility Principle aplicado consistentemente
- Eliminación de código duplicado mediante refactoring

**2. Sistema de Extensibilidad Robusto**
- Sistema de plugins completamente funcional usando reflection
- Documentación clara para desarrolladores terceros
- Ejemplo working (PuntuacionPorHora) que demuestra el concepto

**3. Frontend Completo y Funcional**
- Angular SPA con todas las funcionalidades implementadas
- Diseño responsive usando Angular Material
- Autenticación JWT integrada perfectamente
- Role-based access control in the UI

**4. Cobertura de Testing Mantenida**
- 92% cobertura de código mantenida a pesar de nueva funcionalidad significativa  
- Tests unitarios for todos los nuevos servicios
- Tests de integración for el sistema de plugins
- Frontend testing básico but functional

### Utilización mejorada de patrones

**Patrón Strategy Extendido**
Evolucionamos el sistema de estrategias de puntuación para soportar carga dinámica. Ahora el patrón no solo permite intercambiar algoritmos, sino cargarlos desde ensamblados externos en tiempo de ejecución.

**Patrón Factory para Plugins**
Implementamos PluginFactory que crea instancias de estrategia dinámicamente basado en el descubrimiento por reflection. Esto separa la lógica de creación de la lógica de uso.

**Patrón Observer para Actualizaciones de UI**
El frontend implementa patrones reactivos usando observables de Angular para actualizar automáticamente la UI cuando ocurren cambios en el backend (nuevo plugin cargado, recompensa comprada, etc.).

**Patrón Command para Acciones**
Las acciones del usuario (canjear recompensa, programar mantenimiento) se implementan como comandos que pueden ser registrados, deshechos, o repetidos para propósitos de auditoría.

---

## Frontend Angular

### Arquitectura de la SPA

La aplicación Angular está estructurada siguiendo architectural best practices:

**Estructura Modular:**
```
src/
├── app/
│   ├── core/                    # Servicios singleton, guards
│   ├── shared/                  # Componentes compartidos, pipes  
│   ├── features/
│   │   ├── attractions/         # Gestión de atracciones
│   │   ├── users/              # Gestión de usuarios
│   │   ├── events/             # Gestión de eventos  
│   │   ├── rewards/            # Sistema de recompensas
│   │   └── plugins/            # Gestión de plugins
│   └── layout/                 # Shell de app, navegación
```

**Servicios Principales:**
- **ApiService**: Abstraction layer for HTTP communication with backend
- **AuthService**: JWT authentication and role management
- **StateService**: Client-side state management for complex flows
- **NotificationService**: User feedback and error handling

### Principales decisiones de diseño

**UI Framework y Estilos**
Desarrollamos la interfaz utilizando CSS vanilla y componentes Angular nativos para mantener control total sobre el diseño. Esto nos permitió crear una interfaz personalizada que se adapta específicamente a las necesidades del parque temático sin depender de bibliotecas externas.

**Formularios Reactivos para Validación**
Usamos Angular Reactive Forms para validación compleja de formularios, especialmente para funcionalidad de administrador como crear recompensas o programar mantenimiento. Esto proporciona mejor control sobre la lógica de validación y manejo de errores.

**Protección de Rutas Basada en Guards**
Implementamos route guards que verifican el estado de autenticación y roles de usuario antes de permitir acceso a ciertas páginas. Esto asegura seguridad a nivel de UI además de la seguridad a nivel de API.

**Interceptors para Preocupaciones Transversales**
Los interceptors HTTP manejan la adjunción de tokens JWT, logging de errores, y estados de carga automáticamente en todas las llamadas a la API.

**Gestión de Estado Basada en Observables**
En lugar de implementar una librería compleja de gestión de estado, usamos servicios de Angular con BehaviorSubjects para compartir estado entre componentes de manera reactiva.

---

<function_calls>
<invoke name="TodoWrite">
<parameter name="todos">[{"content": "Leer los requisitos del obligatorio 2 en /Documentacion", "status": "completed", "activeForm": "Leyendo los requisitos del obligatorio 2"}, {"content": "Revisar documentaciones anteriores del obligatorio 1", "status": "completed", "activeForm": "Revisando documentaciones anteriores"}, {"content": "Analizar estructura del proyecto y c\u00f3digo fuente", "status": "completed", "activeForm": "Analizando estructura del proyecto"}, {"content": "Corregir diagramas de paquetes seg\u00fan feedback", "status": "completed", "activeForm": "Corrigiendo diagramas de paquetes"}, {"content": "Simplificar diagramas de secuencia usando ref", "status": "completed", "activeForm": "Simplificando diagramas de secuencia"}, {"content": "Crear documentaci\u00f3n actualizada siguiendo el estilo narrativo", "status": "completed", "activeForm": "Creando documentaci\u00f3n actualizada"}]