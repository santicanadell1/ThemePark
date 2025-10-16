# Diagrama de Secuencia - Registrar Visita con Cálculo de Puntos

## Happy Path - ValidateTicketAndRegisterAccess

```mermaid
sequenceDiagram
    actor Operador as Operador<br/>Atracción
    participant Controller as :AttractionsController
    participant BL as :AttractionsBusinessLogic
    participant AttrRepo as :AttractionRepository
    participant UserRepo as :UserRepository
    participant TicketRepo as :TicketsRepository
    participant VisitRepo as :VisitRepository
    participant StrategyRepo as :ScoringStrategyRepository
    participant Factory as :ScoringAlgorithmFactory
    participant Algorithm as :IScoringAlgorithm
    participant Attraction as attraction:Attraction
    participant Visit as visit:Visit

    Note over Operador,Visit: Registro de Acceso a Atracción con Cálculo de Puntos

    Operador->>+Controller: POST /attractions/{nombre}/access<br/>(AccessAttractionRequest)

    Controller->>Controller: request.ToEntity()
    activate Controller
    Controller-->>Controller: (tipoEntrada, codigo)
    deactivate Controller

    Controller->>+BL: ValidateTicketAndRegisterAccess(nombre, tipoEntrada, codigo)

    Note over BL,AttrRepo: Validaciones de Atracción

    BL->>+AttrRepo: ExistsByName(nombre)
    AttrRepo-->>-BL: true

    BL->>+AttrRepo: GetByName(nombre)
    AttrRepo-->>-BL: attraction

    BL->>+Attraction: TieneIncidenciaActiva
    Attraction-->>-BL: false

    BL->>+Attraction: AforoActual >= CapacidadMaxima
    Attraction-->>-BL: false

    Note over BL,UserRepo: Obtener Usuario y Ticket

    alt tipoEntrada == "QR"
        BL->>+TicketRepo: GetByQRCode(qrCode)
        TicketRepo-->>-BL: ticket

        BL->>+UserRepo: GetByCodigoIdentificacion(ticket.CodigoIdentificacionUsuario)
        UserRepo-->>-BL: user
    else tipoEntrada == "NFC"
        BL->>+UserRepo: GetByCodigoIdentificacion(codigo)
        UserRepo-->>-BL: user

        BL->>+TicketRepo: GetByCodigoIdentificacionUsuario(codigo)
        TicketRepo-->>-BL: ticket
    end

    Note over BL: Validaciones de Usuario

    BL->>BL: CalculateAge(user.FechaNacimiento, entryTime)
    activate BL
    BL-->>BL: edad
    deactivate BL

    BL->>+Attraction: EdadMinima
    Attraction-->>-BL: edadMinima

    BL->>+VisitRepo: GetActiveVisitByUserAndAttraction(user.Id, nombre)
    VisitRepo-->>-BL: null

    rect rgb(173, 216, 230)
        Note over BL,Algorithm: CÁLCULO DE PUNTOS CON ESTRATEGIA ACTIVA

        BL->>+StrategyRepo: GetActiveStrategy()
        StrategyRepo-->>-BL: activeStrategy

        opt activeStrategy != null
            BL->>+Factory: CreateAlgorithm(activeStrategy.Type)
            Factory->>Algorithm: <<create>>
            Factory-->>-BL: algorithm

            BL->>+VisitRepo: GetVisitsByUserAndDate(user.Id, entryTime.Date)
            VisitRepo-->>-BL: userVisitsToday

            BL->>BL: new Visit(user.Id, attraction, entryTime)
            activate BL
            Note right of BL: tempVisit creado
            BL-->>BL: tempVisit
            deactivate BL

            BL->>+Algorithm: CalculatePoints(tempVisit, activeStrategy.ConfiguracionTyped, userVisitsToday)

            Algorithm->>+Attraction: Tipo
            Attraction-->>-Algorithm: tipoAtraccion

            Algorithm->>Algorithm: Evaluar configuración<br/>y tipo de atracción
            activate Algorithm
            Algorithm-->>Algorithm: points
            deactivate Algorithm

            Algorithm-->>-BL: points
        end
    end

    rect rgb(144, 238, 144)
        Note over BL,Visit: CREACIÓN DE VISITA CON PUNTOS

        BL->>BL: new Visit(user.Id, nombre, entryTime, points)
        activate BL
        BL->>Visit: <<create>>(user.Id, nombre, entryTime, points)
        BL-->>BL: visit
        deactivate BL
    end

    Note over BL,VisitRepo: Persistencia

    BL->>+VisitRepo: Save(visit)
    VisitRepo-->>-BL: void

    BL->>+Attraction: IncrementarAforo()
    Attraction->>Attraction: AforoActual++
    Attraction-->>-BL: void

    BL->>+AttrRepo: Save(attraction)
    AttrRepo-->>-BL: void

    BL-->>-Controller: visit

    Controller->>Controller: VisitResponseModel.FromVisit(visit)
    activate Controller
    Controller-->>Controller: visitResponse
    deactivate Controller

    Controller-->>-Operador: 201 Created<br/>(VisitResponseModel)

    Note over Operador,Visit: Visita registrada exitosamente con puntos calculados
```

---

## Descripción del Flujo

### 1. **Inicio del Proceso**
- **Actor**: Operador de Atracción
- **Endpoint**: `POST /attractions/{nombre}/access`
- **Request**: `AccessAttractionRequest` con `tipoEntrada` (NFC/QR) y `codigo`

### 2. **Validaciones Iniciales**
- Verificar que la atracción existe
- Verificar que no tiene incidencia activa
- Verificar que el aforo no está completo

### 3. **Obtención de Usuario**
- **Modo QR**: Buscar ticket por QR code → obtener usuario del ticket
- **Modo NFC**: Buscar usuario directamente → obtener ticket válido del día

### 4. **Validaciones de Acceso**
- Calcular edad del usuario
- Verificar que cumple edad mínima
- Verificar que no tiene visita activa en la atracción
- Validar fechas del ticket

### 5. **Cálculo de Puntos** ⭐
- Obtener estrategia de scoring activa
- Crear instancia del algoritmo según tipo de estrategia
- Obtener visitas previas del usuario en el día
- Crear visita temporal para cálculo
- Ejecutar algoritmo: evalúa tipo de atracción, configuración y visitas previas
- **Resultado**: Puntos calculados según estrategia

### 6. **Creación de Visita**
- Crear objeto `Visit` con:
  - ID del usuario
  - Nombre de atracción
  - Hora de entrada
  - **Puntos calculados**

### 7. **Persistencia**
- Guardar visita en base de datos
- Incrementar aforo de la atracción
- Actualizar atracción en base de datos

### 8. **Respuesta**
- Convertir `Visit` (Domain) → `VisitResponseModel` (API)
- Retornar HTTP 201 Created con datos de la visita

---

## Elementos Clave del Diagrama UML

### **Participantes**
- **1 Actor**: Operador de Atracción
- **11 Objetos**: Controller, BusinessLogic, 5 Repositories, Factory, Algorithm, Attraction, Visit
- **1 Objeto temporal**: tempVisit (para cálculo de puntos)

### **Mensajes**
- **~45 mensajes** en total
- **3 creaciones** con `<<create>>`: Algorithm, tempVisit, Visit
- **1 Combined Fragment ALT**: QR vs NFC
- **1 Combined Fragment OPT**: Cálculo de puntos si hay estrategia activa

### **Secciones Destacadas**
1. **Rectángulo Azul**: Cálculo de Puntos con Estrategia Activa
2. **Rectángulo Verde**: Creación de Visita con Puntos

### **Patrones de Diseño Observados**
- **Repository Pattern**: Acceso a datos
- **Strategy Pattern**: Algoritmos de scoring intercambiables
- **Factory Pattern**: Creación de algoritmos según tipo
- **Clean Architecture**: Separación Controller → BusinessLogic → Domain

---

## Objetos Creados Durante la Ejecución

| Objeto | Creador | Momento | Propósito |
|--------|---------|---------|-----------|
| `:IScoringAlgorithm` | `:ScoringAlgorithmFactory` | Durante cálculo de puntos | Ejecutar algoritmo específico de scoring |
| `tempVisit:Visit` | `:AttractionsBusinessLogic` | Durante cálculo de puntos | Visita temporal para evaluar puntos |
| `visit:Visit` | `:AttractionsBusinessLogic` | Después de cálculo | Visita real que se persiste en BD |

---

## Datos Calculados

### **Puntos de la Visita**
El cálculo de puntos considera:

1. **Tipo de atracción** (Familiar, Extrema, Acuática, etc.)
2. **Configuración de la estrategia activa**
   - `PuntuacionPorAtraccion`: Puntos según tipo
   - `PuntuacionCombo`: Bonificación por visitar múltiples tipos
   - `PuntuacionPorEvento`: Puntos extras en eventos especiales
3. **Visitas previas del usuario ese día** (para combos)

### **Ejemplo de Cálculo**
```
- Atracción: "Montaña Rusa" (tipo: Extrema)
- Estrategia activa: PuntuacionPorAtraccion
- Configuración: { "Extrema": 50, "Familiar": 20, "Acuática": 30 }
- Resultado: visit.Points = 50
```

---

## Referencias de Código

- **Controller**: `ThemePark.Api/Controllers/AttractionsController.cs:36-41`
- **Business Logic**: `ThemePark.BusinessLogic/AttractionsBusinessLogic.cs:60-144`
- **Cálculo de Puntos**: `ThemePark.BusinessLogic/AttractionsBusinessLogic.cs:125-135`
- **Algoritmo**: `ThemePark.BusinessLogic/Algorithms/PuntuacionPorAtraccionAlgorithm.cs`
- **Domain Entity**: `ThemePark.Domain/Entities/Visit.cs`
