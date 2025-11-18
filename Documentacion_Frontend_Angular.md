# Frontend Angular

## Decisión de implementar una SPA

Para este segundo obligatorio, transformamos completamente la experiencia de usuario desarrollando una Single Page Application (SPA) con Angular 19. La decisión de usar Angular vino de que queríamos un framework robusto que nos obligara a seguir buenas prácticas desde el principio. Angular tiene opiniones fuertes sobre cómo estructurar el código, y eso nos ayudó a mantener consistencia en todo el proyecto.

Lo más importante fue que la SPA nos permitió crear una experiencia fluida donde los usuarios pueden navegar por todo el parque temático sin recargas de página. Un visitante puede ver atracciones, comprar tickets, canjear recompensas y revisar su historial de puntos sin interrupciones. Un administrador puede gestionar estrategias de puntuación, crear recompensas y programar mantenimientos desde una única interfaz integrada.

## Arquitectura y Estructura de Carpetas

Seguimos las convenciones recomendadas por Angular y organizamos el código en tres carpetas principales bajo `src/app/`:

### Carpeta `core/` - Lógica compartida globalmente

Esta carpeta contiene todo el código lógico que se usa a lo largo de toda la aplicación. Aquí viven los servicios singleton, interceptors HTTP, guards de autenticación y modelos base. La regla que seguimos fue: si un servicio se usa en múltiples features, va en core.

Contiene: servicios globales (StorageService, ApiService, AuthService), route guards (AuthGuard), HTTP interceptors (AuthInterceptor) y modelos TypeScript compartidos.

### Carpeta `features/` - Módulos por funcionalidad

Acá separamos de forma modular el contenido específico para cada feature del parque. Cada feature es independiente y tiene todo lo que necesita: componentes, servicios, modelos y rutas propias. Esto nos facilitó muchísimo el desarrollo porque diferentes miembros del equipo podían trabajar en features distintas sin pisarse.

Los features implementados incluyen: autenticación, atracciones, eventos, tickets, recompensas, estrategias de puntuación, panel administrativo, perfil de usuario y páginas de error.

Dentro de cada feature mantuvimos una estructura consistente con subcarpetas `components/` (componentes reutilizables), `pages/` (componentes ruteables), `services/` (lógica específica) y `models/` (DTOs).

### Carpeta `layouts/` - Estructuras de página

Los layouts envuelven a otros componentes y definen cómo se distribuyen en pantalla. Por ejemplo, tenemos un `MainLayout` con navbar y footer que se mantiene a lo largo de toda la aplicación, mientras vamos cambiando el contenido central según la ruta.

## Buenas Prácticas Aplicadas

### Tipado Estricto - Sin `any`

Una regla que nos pusimos desde el día uno fue evitar completamente el tipo `any` en TypeScript. Cada variable, parámetro y retorno de función tiene su tipo específico. Esto nos salvó de muchísimos bugs durante el desarrollo porque TypeScript nos avisaba inmediatamente cuando algo no cerraba.

### Componentes Reutilizables

Identificamos patrones repetitivos y los convertimos en componentes compartidos. Por ejemplo, en lugar de copiar y pegar el mismo botón en 15 lugares, creamos componentes reutilizables en `shared/` para botones, inputs, cards y modales. Esto no solo redujo código duplicado sino que garantizó consistencia visual en toda la aplicación.

### Single Responsibility Principle

Cada componente o servicio va en su propio archivo y tiene una única responsabilidad clara. Nos pusimos un límite autoimpuesto de máximo 400 líneas por archivo. Si un componente crecía más allá de eso, era señal de que debíamos refactorizar y separar responsabilidades.

### Convenciones de Nombres

Seguimos estrictamente las convenciones de Angular:

- **Archivos**: `feature.type.ts` (ejemplo: `login-form.component.ts`, `auth.service.ts`)
- **Clases**: UpperCamelCase + sufijo de tipo (ejemplo: `LoginFormComponent`, `AuthService`)

Evitamos abreviaturas confusas como `.svc` o `.srv`, siempre usando nombres completos.

## Servicios Principales

**ApiService** centraliza toda la comunicación con el backend. Maneja la construcción de URLs, serialización/deserialización JSON, y manejo de errores. Todos los demás servicios dependen de ApiService en lugar de usar HttpClient directamente.

**AuthService** maneja login, logout, registro y persistencia de tokens JWT. Cuando un usuario hace login exitosamente, el servicio guarda el token en localStorage y emite un evento a través de un BehaviorSubject para que toda la app se entere del cambio de estado de autenticación.

**StorageService** abstrae el acceso a localStorage/sessionStorage, centralizando el almacenamiento local y dándonos flexibilidad para cambiar la estrategia de persistencia en el futuro.

## Guards e Interceptors

**AuthGuard** verifica el estado de autenticación antes de permitir acceso a rutas protegidas. Si un usuario no autenticado intenta acceder a rutas privadas, el guard lo redirige automáticamente a login. También valida roles específicos para rutas de admin y operador.

**AuthInterceptor** captura todos los requests salientes y automáticamente adjunta el token JWT en el header `Authorization`. También maneja el caso de token expirado: si el backend responde 401, el interceptor limpia la sesión y redirige a login.

## Gestión de Estado

En lugar de implementar una librería compleja de gestión de estado como NgRx, usamos servicios con RxJS BehaviorSubjects para compartir estado reactivamente entre componentes. Por ejemplo, el `AuthService` expone un observable `currentUser$` que emite cada vez que cambia el usuario logueado, permitiendo que componentes se suscriban y actualicen su UI automáticamente.

Este patrón nos dio suficiente reactividad sin la complejidad de una solución completa de state management.

## Validación de Formularios

Usamos Angular Reactive Forms para todos los formularios complejos (crear recompensa, programar mantenimiento, configurar estrategia de puntuación). Esto nos dio control total sobre validaciones custom y manejo de errores. Las validaciones se ejecutan en tiempo real mientras el usuario escribe, mostrando mensajes de error específicos debajo de cada campo.

## Decisiones de Diseño UI

**Sin Librería de Componentes UI**: Tomamos la decisión de NO usar una librería externa como Angular Material. En cambio, construimos todos los componentes visuales desde cero con CSS vanilla. Esto nos dio control total sobre el diseño y nos permitió crear una identidad visual única para el parque temático.

**Diseño Responsive**: Toda la aplicación es responsive y funciona bien en desktop, tablet y mobile usando media queries CSS para adaptar el layout según el tamaño de pantalla.

## Testing

Como mencionaron los profesores, todos los componentes de UI están sin tests unitarios. Nos enfocamos en testear exhaustivamente el backend (92% de cobertura) y dejamos el frontend sin tests por una decisión consciente de priorizar funcionalidad sobre cobertura en esta entrega.

## Integración con Backend

La integración con el backend .NET fue directa gracias a que diseñamos los DTOs de forma consistente. Cada Response Model del backend mapea limpiamente a un modelo TypeScript en el frontend. Todo el flujo de comunicación se maneja de forma asíncrona usando observables, manteniendo la UI responsiva incluso durante operaciones lentas.
