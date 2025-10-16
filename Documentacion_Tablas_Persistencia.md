# Descripción de las Tablas de la Base de Datos

Cuando diseñamos el esquema, buscamos representar todo el flujo del parque desde que un usuario se registra hasta que acumula puntos visitando atracciones. Después de varias iteraciones con migraciones, llegamos a estas 14 tablas.

**Users** guarda los datos básicos: nombre, apellido, email único, contraseña hasheada, fecha de nacimiento, y un código de identificación de 8 caracteres para las pulseras NFC. Ambos (email y código) tienen índices únicos porque son las formas principales de buscar usuarios.

**Roles** es una tabla separada con relación uno-a-muchos desde Users porque un usuario puede tener múltiples roles. Usa TPH con discriminador `TipoRol` que diferencia entre Visitante, Administrador y Operador. Solo los visitantes tienen la columna adicional `NivelMembresia`.

**Attractions** usa el nombre como primary key (decisión controversial pero alineada con el dominio). Almacena tipo, edad mínima, capacidad máxima, aforo actual, y el flag `TieneIncidenciaActiva` que bloquea ingresos cuando está en true.

**Visits** registra cada entrada/salida con FKs a Users y Attractions. El campo `ExitTime` es nullable: se crea null cuando entra y se actualiza cuando sale. Así sabemos quién está dentro y calculamos aforo actual.

**Incidents** maneja atracciones fuera de servicio con FK a Attractions. Tiene descripción, fechas de creación/resolución, y flag `IsActive`. Cuando se crea, actualiza automáticamente el flag en Attractions.

**Events** almacena eventos especiales con nombre único, fecha, hora, aforo y costo adicional. Se relaciona many-to-many con Attractions mediante la tabla de unión **EventAttractions** que Entity Framework genera automáticamente.

**Tickets** usa TPH con discriminador `TipoTicket`. Los GeneralTicket solo tienen los campos base (código QR único, fecha de visita, código de usuario, fecha de compra). Los EventTicket agregan FK `EventoId`.

**ScoringStrategies** define estrategias de puntuación con nombre único, tipo (enum a string), descripción, flag activa, y relación uno-a-uno con Configuraciones.

**Configuraciones** es la tabla base para tres subtipos en tablas separadas: **ConfiguracionesPorCombo** (ventana temporal, bonus, mínimo atracciones), **ConfiguracionesPorAtraccion** (diccionario JSON mapeando atracciones a puntos), y **ConfiguracionesPorEvento** (puntos fijos por evento).

**Sessions** maneja JWT con UserId, token único con índice, fecha de creación y expiración. Se crea al login, se borra al logout o expiración.

**SystemDateTimes** tiene una sola fila con `CurrentDateTime` nullable. Si es null, usa fecha real. Si tiene valor, simula el tiempo del sistema. Útil para testing.

**__EFMigrationsHistory** es la tabla automática de Entity Framework que registra qué migraciones se aplicaron. No la tocamos manualmente.

Lo más complicado fue manejar la integridad referencial en cascada. Borrar un usuario elimina sus roles, sesiones y visitas. Para producción usaríamos soft deletes, pero para el obligatorio funciona así.
