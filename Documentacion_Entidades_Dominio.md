# Entidades de Dominio y Jerarquías de Herencia

## Las Entidades del Sistema

Nuestro dominio tiene entidades que representan los conceptos centrales del parque temático: usuarios, atracciones, visitas, tickets, eventos, y el sistema de gamificación. Lo que nos pide el obligatorio es que justifiquemos específicamente las **tres jerarquías de herencia** que implementamos.

## Jerarquía 1: Roles

**¿Por qué necesitábamos herencia?** Un usuario puede tener múltiples roles en el sistema (Visitante, Administrador, Operador), y cada rol tiene comportamientos y propiedades específicas. Inicialmente consideramos poner el rol como un simple enum en User, pero nos dimos cuenta de que perdíamos flexibilidad: un Visitante tiene nivel de membresía (Estándar, Premium, VIP), mientras que los otros roles no.

La clase base `Rol` es abstracta con dos propiedades comunes: `Id` y `UserId` (FK hacia User). Lo importante es la propiedad abstracta `TipoRol` que obliga a cada subclase a identificarse. Las tres subclases concretas son:

- **RolVisitante**: agrega `NivelMembresia` que puede ser Estándar, Premium o VIP. Este nivel afecta los puntos que gana en visitas.
- **RolAdministradorParque**: no tiene propiedades adicionales, solo hereda las comunes.
- **RolOperadorAtraccion**: tampoco tiene propiedades adicionales.

**Justificación técnica**: Usamos herencia en lugar de composición porque conceptualmente un rol **es una** especialización de comportamiento del usuario, no **tiene una** relación. Además, esto mapea perfectamente a Table Per Hierarchy en Entity Framework, manteniendo todas las variantes en una sola tabla con discriminador.

## Jerarquía 2: Tickets

**¿Por qué necesitábamos herencia?** El parque vende dos tipos de tickets: generales (acceso normal al parque) y de eventos (acceso a un evento especial). Ambos comparten información básica (código QR, fecha de visita, identificación del usuario, fecha de compra), pero los tickets de evento necesitan referenciar a qué evento pertenecen.

La clase base `Ticket` es abstracta e incluye todas las validaciones comunes. Por ejemplo, valida que `FechaVisita` no esté en el pasado y que `CodigoIdentificacionUsuario` no esté vacío. Las validaciones en el constructor de la clase base garantizan que **ningún** ticket (general o de evento) pueda crearse en estado inválido.

Las dos subclases concretas son:

- **GeneralTicket**: no agrega propiedades, solo hereda las de Ticket.
- **EventTicket**: agrega `EventoId` con validación que impide Guid.Empty.

**Justificación técnica**: Aquí la herencia nos da dos beneficios clave. Primero, centraliza las validaciones comunes en la clase base (DRY principle). Segundo, permite que el código que valida tickets trabaje polimórficamente: el método `ValidateTicketAndRegisterAccess` recibe un `Ticket` sin importar si es general o de evento, y el comportamiento específico se resuelve en runtime.

## Jerarquía 3: Configuraciones de Scoring

**¿Por qué necesitábamos herencia?** El sistema de gamificación soporta tres estrategias completamente diferentes de cómo calcular puntos: por atracción visitada, por combo de atracciones, o por asistencia a eventos. Cada estrategia necesita configuración distinta, y conceptualmente todas son "configuraciones de scoring".

La clase base `Configuracion` es abstracta y minimalista: solo tiene `Id` y una propiedad abstracta `Tipo` que retorna el enum `TipoEstrategia`. Esto fuerza a cada subclase a declarar qué tipo de estrategia representa.

Las tres subclases concretas son:

- **ConfiguracionPorCombo**: tiene `VentanaTemporalMinutos`, `BonusMultiplicador` y `MinimoAtracciones`. Define combos como "si visitas X atracciones en Y minutos, multiplicas los puntos por Z".
- **ConfiguracionPorAtraccion**: tiene un `Dictionary<string, int>` que mapea nombres de atracciones a puntos específicos. Por ejemplo: {"Montaña Rusa": 100, "Rueda": 50}.
- **ConfiguracionPorEvento**: tiene `Puntos` fijos y el nombre del `Evento` que otorga esos puntos.

**Justificación técnica**: Esta es la jerarquía más interesante porque cada subclase tiene propiedades **totalmente diferentes**. No hay overlap más allá del Id. Esto justifica aún más el uso de herencia: si hubiéramos metido todas las propiedades en una sola clase con todo nullable, habría sido un desastre de validación y confusión. La herencia nos permite modelar correctamente que son **tipos distintos** de configuración con propiedades específicas. Además, la relación uno-a-uno con `ScoringStrategy` usa polimorfismo: una estrategia apunta a una `Configuracion` sin saber cuál subtipo es.

## Relaciones entre Entidades

Además de las jerarquías, las entidades principales tienen estas relaciones:

**User** tiene una colección de `Roles` (uno-a-muchos) y una colección de `Visits` (uno-a-muchos). Esto permite que un usuario tenga múltiples roles simultáneamente y que se registre su historial completo de visitas.

**Attraction** tiene una colección de `Visits` (uno-a-muchos) para saber quién la visitó, y está relacionada many-to-many con `Event` a través de una tabla de unión. También tiene relación con `Incident` (uno-a-muchos) para registrar todas las incidencias históricas.

**ScoringStrategy** tiene relación uno-a-uno con `Configuracion`. Aquí es donde el polimorfismo brilla: la estrategia apunta a la clase base pero en runtime puede ser cualquiera de los tres subtipos.

**Visit** conecta `User` con `Attraction` y guarda `EntryTime`, `ExitTime` (nullable mientras está activa), y `Points` calculados según la estrategia activa.

## ¿Por qué no más herencias?

Es válido preguntarse por qué otras entidades no usan herencia. Por ejemplo, `Attraction` podría tener subclases por tipo (Montaña Rusa, Rueda, Show). No lo hicimos porque todas las atracciones tienen exactamente las mismas propiedades y comportamientos. El tipo es simplemente un enum, no justifica crear clases separadas. Lo mismo con `User`: todos los usuarios tienen las mismas propiedades, lo que varía son sus roles (y esos sí usan herencia).

La herencia la aplicamos solo donde realmente agregaba valor: cuando los subtipos tienen **propiedades o validaciones específicas** que no tienen sentido en el tipo base.
