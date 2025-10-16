# Guía para Replicar el Diagrama de Secuencia en Astah UML

## Archivo Generado
- **Archivo PlantUML**: `registrar_visita_secuencia.puml`
- **Funcionalidad**: Registrar Visita con Cálculo de Puntos (Happy Path)

---

## 📋 Elementos del Diagrama

### **Participantes (de izquierda a derecha)**

**IMPORTANTE**: Los participantes deben usar nombres de instancia (como aparecen en el código)

1. **Actor**: `Operador Atracción` (usar icono de actor)

2. **controller:AttractionsController** (objeto)

3. **_attractionsBusinessLogic:IAttractionsBusinessLogic** (interfaz)

4. **attractionsBusinessLogic:AttractionsBusinessLogic** (implementación concreta)

5. **_attractionRepository:IAttractionRepository** (interfaz)

6. **attractionRepository:AttractionRepository** (implementación concreta)

7. **_userRepository:IUserRepository** (interfaz)

8. **userRepository:UserRepository** (implementación concreta)

9. **_ticketsRepository:ITicketsRepository** (interfaz)

10. **ticketsRepository:TicketsRepository** (implementación concreta)

11. **_visitRepository:IVisitRepository** (interfaz)

12. **visitRepository:VisitRepository** (implementación concreta)

13. **_scoringStrategyRepository:IScoringStrategyRepository** (interfaz)

14. **scoringStrategyRepository:ScoringStrategyRepository** (implementación concreta)

15. **_algorithmFactory:IScoringAlgorithmFactory** (interfaz)

16. **algorithmFactory:ScoringAlgorithmFactory** (implementación concreta)

17. **algorithm:IScoringAlgorithm** (objeto - se crea durante la ejecución)

18. **attraction:Attraction** (objeto - obtenido del repositorio)

19. **visit:Visit** (objeto - se crea durante la ejecución)

20. **tempVisit:Visit** (objeto temporal - se crea para cálculo)

---

## 🎯 Convenciones UML Utilizadas

### **Tipos de Líneas**

1. **Línea sólida con flecha cerrada** (→): Llamada síncrona
2. **Línea punteada con flecha abierta** (⇢): Retorno de mensaje
3. **Línea punteada vertical**: Lifeline (línea de vida)
4. **Rectángulo delgado sobre lifeline**: Activación (objeto activo)

### **Estereotipos**

- **`<<create>>`**: Creación de instancia (sobre flecha hacia nuevo objeto)

### **Elementos Especiales**

- **`alt`**: Combined Fragment de alternativa (if-else) - **CADA IF DEBE TENER SU PROPIO ALT**
- **`opt`**: Fragment opcional (if sin else)
- **`note`**: Notas explicativas

### **Flujo de Interfaces**

**IMPORTANTE**: Cada llamada debe pasar por la interfaz primero:

```
Controller → IBusinessLogic → BusinessLogic → IRepository → Repository
```

---

## 📝 Pasos para Replicar en Astah UML

### **Paso 1: Crear Participantes**

1. Abrir Astah UML
2. Crear "Sequence Diagram" nuevo
3. Agregar **Actor** (primer participante):
   - Nombre: `Operador Atracción`
   - Tipo: Actor (icono de muñeco)

4. Agregar **Objetos** (botón "Lifeline") **CON NOMBRES DE INSTANCIA**:
   - `controller:AttractionsController`
   - `_attractionsBusinessLogic:IAttractionsBusinessLogic`
   - `attractionsBusinessLogic:AttractionsBusinessLogic`
   - `_attractionRepository:IAttractionRepository`
   - `attractionRepository:AttractionRepository`
   - `_userRepository:IUserRepository`
   - `userRepository:UserRepository`
   - `_ticketsRepository:ITicketsRepository`
   - `ticketsRepository:TicketsRepository`
   - `_visitRepository:IVisitRepository`
   - `visitRepository:VisitRepository`
   - `_scoringStrategyRepository:IScoringStrategyRepository`
   - `scoringStrategyRepository:ScoringStrategyRepository`
   - `_algorithmFactory:IScoringAlgorithmFactory`
   - `algorithmFactory:ScoringAlgorithmFactory`
   - `algorithm:IScoringAlgorithm`
   - `attraction:Attraction`
   - `visit:Visit`
   - `tempVisit:Visit`

   **Nota**: Los objetos creados durante ejecución (algorithm, visit, tempVisit)
   se agregan después con mensaje `<<create>>`

### **Paso 2: Mensajes Principales**

#### **1. Inicio del flujo**
```
Operador → controller:AttractionsController
Mensaje: "POST /attractions/{nombre}/access (AccessAttractionRequest)"
```

#### **2. Llamada interna (self-call)**
```
controller → controller
Mensaje: "request.ToEntity()"
Retorno: "(tipoEntrada, codigo)"
```

#### **3. Llamada a Business Logic (VÍA INTERFAZ)**
```
controller → _attractionsBusinessLogic:IAttractionsBusinessLogic
Mensaje: "ValidateTicketAndRegisterAccess(nombre, tipoEntrada, codigo)"

_attractionsBusinessLogic → attractionsBusinessLogic:AttractionsBusinessLogic
Mensaje: "ValidateTicketAndRegisterAccess(nombre, tipoEntrada, codigo)"
```

#### **4. Validación ExistsByName (VÍA INTERFAZ)**
```
attractionsBusinessLogic → _attractionRepository:IAttractionRepository
Mensaje: "ExistsByName(nombre)"

_attractionRepository → attractionRepository:AttractionRepository
Mensaje: "ExistsByName(nombre)"
Retorno: "true" (línea punteada)

_attractionRepository → attractionsBusinessLogic
Retorno: "true" (línea punteada)
```

#### **5. ALT #1: Validar que atracción existe**

**En Astah**: Insertar → Combined Fragment → ALT

**Operand 1** [attraction does not exist]:
```
attractionsBusinessLogic → attractionsBusinessLogic
Mensaje: "throw BusinessLogicException.AttractionNotFound(nombre)"
```

**Operand 2** [attraction exists]:
*(Continúa el flujo normal)*

```
attractionsBusinessLogic → _attractionRepository
Mensaje: "GetByName(nombre)"

_attractionRepository → attractionRepository
Mensaje: "GetByName(nombre)"
Retorno: "attraction"

_attractionRepository → attractionsBusinessLogic
Retorno: "attraction"
```

#### **6. ALT #2: Validar incidencia (ANIDADO dentro de "attraction exists")**

**Operand 1** [attraction.TieneIncidenciaActiva == true]:
```
attractionsBusinessLogic → attractionsBusinessLogic
Mensaje: "throw BusinessLogicException.AttractionOutOfService()"
```

**Operand 2** [no tiene incidencia activa]:
*(Continúa el flujo normal)*

#### **7. ALT #3: Validar aforo (ANIDADO dentro de "no tiene incidencia")**

**Operand 1** [attraction.AforoActual >= attraction.CapacidadMaxima]:
```
attractionsBusinessLogic → attractionsBusinessLogic
Mensaje: "throw BusinessLogicException.AttractionCapacityReached()"
```

**Operand 2** [aforo disponible]:
*(Continúa el flujo normal)*

#### **8. ALT #4: QR vs NFC (ANIDADO dentro de "aforo disponible")**

**Operand 1** [tipoEntrada == "QR"]:
```
attractionsBusinessLogic → _ticketsRepository:ITicketsRepository
Mensaje: "GetByQRCode(qrCode)"

_ticketsRepository → ticketsRepository:TicketsRepository
Mensaje: "GetByQRCode(qrCode)"
Retorno: "ticket"

_ticketsRepository → attractionsBusinessLogic
Retorno: "ticket"

attractionsBusinessLogic → _userRepository:IUserRepository
Mensaje: "GetByCodigoIdentificacion(ticket.CodigoIdentificacionUsuario)"

_userRepository → userRepository:UserRepository
Mensaje: "GetByCodigoIdentificacion(ticket.CodigoIdentificacionUsuario)"
Retorno: "user"

_userRepository → attractionsBusinessLogic
Retorno: "user"
```

**Operand 2** [tipoEntrada == "NFC"]:
```
attractionsBusinessLogic → _userRepository
Mensaje: "GetByCodigoIdentificacion(codigo)"

_userRepository → userRepository
Mensaje: "GetByCodigoIdentificacion(codigo)"
Retorno: "user"

_userRepository → attractionsBusinessLogic
Retorno: "user"

attractionsBusinessLogic → attractionsBusinessLogic (self-call)
Mensaje: "GetValidTicketForAttraction(codigo)"

Dentro del self-call:
  attractionsBusinessLogic → _ticketsRepository
  Mensaje: "GetByCodigoIdentificacionUsuario(codigo)"

  _ticketsRepository → ticketsRepository
  Mensaje: "GetByCodigoIdentificacionUsuario(codigo)"
  Retorno: "userTickets"

  _ticketsRepository → attractionsBusinessLogic
  Retorno: "userTickets"

Retorno: "ticket"
```

#### **9. Calcular edad**
```
attractionsBusinessLogic → attractionsBusinessLogic
Mensaje: "CalculateAge(user.FechaNacimiento, entryTime)"
Retorno: "edad"
```

#### **10. ALT #5: Validar edad mínima**

**Operand 1** [edad < attraction.EdadMinima]:
```
attractionsBusinessLogic → attractionsBusinessLogic
Mensaje: "throw AgeLimitException(attraction.Nombre, attraction.EdadMinima, edad)"
```

**Operand 2** [edad suficiente]:
*(Continúa el flujo)*

#### **11. ALT #6: Validar ticket no expirado (ANIDADO en "edad suficiente")**

**Operand 1** [ticket.FechaVisita.Date < entryTime.Date]:
```
attractionsBusinessLogic → attractionsBusinessLogic
Mensaje: "throw ExpiredTicketException(ticket.CodigoQR, ticket.FechaVisita)"
```

**Operand 2** [ticket válido por fecha]:
*(Continúa el flujo)*

#### **12. ALT #7: Validar fecha correcta (ANIDADO en "ticket válido por fecha")**

**Operand 1** [ticket.FechaVisita.Date != entryTime.Date]:
```
attractionsBusinessLogic → attractionsBusinessLogic
Mensaje: "throw TicketNotValidForDateException(ticket.CodigoQR, ticket.FechaVisita, entryTime)"
```

**Operand 2** [fecha correcta]:
*(Continúa el flujo)*

#### **13. Validar visita activa**
```
attractionsBusinessLogic → _visitRepository:IVisitRepository
Mensaje: "GetActiveVisitByUserAndAttraction(user.Id, nombre)"

_visitRepository → visitRepository:VisitRepository
Mensaje: "GetActiveVisitByUserAndAttraction(user.Id, nombre)"
Retorno: "null"

_visitRepository → attractionsBusinessLogic
Retorno: "null"
```

#### **14. ALT #8: Validar no hay visita activa (ANIDADO en "fecha correcta")**

**Operand 1** [existingVisit != null]:
```
attractionsBusinessLogic → attractionsBusinessLogic
Mensaje: "throw VisitAlreadyActiveException(attraction.Nombre)"
```

**Operand 2** [no hay visita activa]:
*(Continúa con CÁLCULO DE PUNTOS)*

---

### **SECCIÓN: CÁLCULO DE PUNTOS** (dentro de "no hay visita activa")

**Agregar Nota**:
```
Nota sobre attractionsBusinessLogic hasta algorithm
Texto: "Cálculo de Puntos con Estrategia Activa"
Color: Light Blue
```

```
attractionsBusinessLogic → _scoringStrategyRepository:IScoringStrategyRepository
Mensaje: "GetActiveStrategy()"

_scoringStrategyRepository → scoringStrategyRepository:ScoringStrategyRepository
Mensaje: "GetActiveStrategy()"
Retorno: "activeStrategy"

_scoringStrategyRepository → attractionsBusinessLogic
Retorno: "activeStrategy"
```

#### **15. ALT #9: Estrategia activa existe**

**Operand 1** [activeStrategy != null]:

```
attractionsBusinessLogic → _algorithmFactory:IScoringAlgorithmFactory
Mensaje: "CreateAlgorithm(activeStrategy.Type)"

_algorithmFactory → algorithmFactory:ScoringAlgorithmFactory
Mensaje: "CreateAlgorithm(activeStrategy.Type)"
```

**Crear objeto algorithm** (desde Factory):
```
algorithmFactory → algorithm:IScoringAlgorithm
Mensaje: "<<create>>"
Tipo de línea: Línea punteada
```

```
algorithmFactory → _algorithmFactory
Retorno: "algorithm"

_algorithmFactory → attractionsBusinessLogic
Retorno: "algorithm"
```

```
attractionsBusinessLogic → _visitRepository
Mensaje: "GetVisitsByUserAndDate(user.Id, entryTime.Date)"

_visitRepository → visitRepository
Mensaje: "GetVisitsByUserAndDate(user.Id, entryTime.Date)"
Retorno: "userVisitsToday"

_visitRepository → attractionsBusinessLogic
Retorno: "userVisitsToday"
```

**Crear tempVisit** (self-call):
```
attractionsBusinessLogic → attractionsBusinessLogic
Mensaje: "new Visit(user.Id, attraction, entryTime)"

attractionsBusinessLogic → tempVisit:Visit
Mensaje: "<<create>>(user.Id, attraction, entryTime)"
Tipo de línea: Línea punteada

Retorno: "tempVisit"
```

```
attractionsBusinessLogic → algorithm:IScoringAlgorithm
Mensaje: "CalculatePoints(tempVisit, activeStrategy.ConfiguracionTyped, userVisitsToday)"

algorithm → algorithm (self-call)
Mensaje: "Evaluar configuración y tipo de atracción"
Retorno: "points"

algorithm → attractionsBusinessLogic
Retorno: "points"
```

**Operand 2** [activeStrategy == null]:
```
attractionsBusinessLogic → attractionsBusinessLogic
Mensaje: "points = 0"
```

---

### **SECCIÓN: CREACIÓN DE VISITA** (después del ALT de estrategia)

**Agregar Nota**:
```
Nota sobre attractionsBusinessLogic hasta visit
Texto: "Creación de Visita con Puntos"
Color: Light Green
```

**Crear Visit** (self-call):
```
attractionsBusinessLogic → attractionsBusinessLogic
Mensaje: "new Visit(user.Id, nombre, entryTime, points)"

attractionsBusinessLogic → visit:Visit
Mensaje: "<<create>>(user.Id, nombre, entryTime, points)"
Tipo de línea: Línea punteada

Retorno: "visit"
```

#### **16. Persistencia**
```
attractionsBusinessLogic → _visitRepository
Mensaje: "Save(visit)"

_visitRepository → visitRepository
Mensaje: "Save(visit)"
Retorno: "void"

_visitRepository → attractionsBusinessLogic
Retorno: "void"
```

```
attractionsBusinessLogic → attraction:Attraction
Mensaje: "IncrementarAforo()"

attraction → attraction (self-call)
Mensaje: "AforoActual++"
Retorno: "void"

attraction → attractionsBusinessLogic
Retorno: "void"
```

```
attractionsBusinessLogic → _attractionRepository
Mensaje: "Save(attraction)"

_attractionRepository → attractionRepository
Mensaje: "Save(attraction)"
Retorno: "void"

_attractionRepository → attractionsBusinessLogic
Retorno: "void"
```

#### **17. Retornar visit (PASANDO POR INTERFAZ)**
```
attractionsBusinessLogic → _attractionsBusinessLogic:IAttractionsBusinessLogic
Retorno: "visit" (línea punteada)

_attractionsBusinessLogic → controller:AttractionsController
Retorno: "visit" (línea punteada)
```

---

### **SECCIÓN: RESPONSE**

#### **18. Convertir a Response Model**
```
controller → controller
Mensaje: "VisitResponseModel.FromVisit(visit)"
Retorno: "visitResponse"

controller → Operador
Mensaje: "201 Created (VisitResponseModel)"
```

---

## 🎨 Tips de Formato en Astah

### **Activaciones (Focus of Control)**
- Hacer click derecho sobre lifeline → "Show Activation"
- Ajustar altura de cada rectángulo de activación según duración
- **IMPORTANTE**: Cada interfaz tiene su propia activación breve que delega a la implementación

### **Mensajes de Retorno**
- Usar línea punteada con flecha abierta
- Etiqueta opcional (ej: "true", "visit", "points")
- **IMPORTANTE**: Retornos deben pasar por interfaces en orden inverso

### **Combined Fragments - ALT (CADA IF ES UN ALT)**
- Insertar → Combined Fragment → ALT
- **9 ALT fragments en total** (todos anidados excepto el primero)
- Agregar condiciones en corchetes [condición]
- Cada ALT tiene 2 operandos (excepto si es un throw sin continuación)

### **Notas**
- Insertar → Note
- Conectar con línea punteada a elementos relevantes
- Cambiar color: Click derecho → Color
- **2 notas importantes**: Cálculo de Puntos (azul) y Creación de Visita (verde)

### **Crear Objetos Durante Ejecución**
- Agregar lifeline a la derecha
- Conectar con mensaje `<<create>>` desde creador
- Usar línea punteada para el create
- La lifeline del nuevo objeto empieza DESPUÉS del mensaje create
- **3 objetos creados**: algorithm, tempVisit, visit

### **Flujo Interfaz → Implementación**
- Cada llamada a repositorio o servicio pasa primero por la interfaz
- La interfaz delega inmediatamente a la implementación concreta
- El retorno sigue el camino inverso (implementación → interfaz → llamador)

---

## 📊 Orden de Participantes (Izquierda → Derecha)

```
Operador →
controller →
_attractionsBusinessLogic (interfaz) →
attractionsBusinessLogic (implementación) →
_attractionRepository (interfaz) →
attractionRepository (implementación) →
_userRepository (interfaz) →
userRepository (implementación) →
_ticketsRepository (interfaz) →
ticketsRepository (implementación) →
_visitRepository (interfaz) →
visitRepository (implementación) →
_scoringStrategyRepository (interfaz) →
scoringStrategyRepository (implementación) →
_algorithmFactory (interfaz) →
algorithmFactory (implementación) →
algorithm →
attraction →
visit
```

---

## ✅ Checklist de Validación

- [ ] Todos los participantes usan nombres de instancia (ej: `controller:AttractionsController`)
- [ ] Interfaces y implementaciones están separadas (IBusinessLogic y BusinessLogic)
- [ ] **CADA IF tiene su propio Combined Fragment ALT** (9 ALTs en total)
- [ ] Activaciones están correctamente posicionadas
- [ ] Mensajes de creación usan `<<create>>` y línea punteada (3 creates)
- [ ] Retornos usan línea punteada con flecha abierta
- [ ] Retornos pasan por interfaces en orden inverso
- [ ] ALTs están correctamente anidados según lógica del código
- [ ] Notas destacan secciones importantes (Cálculo de Puntos, Creación de Visita)
- [ ] Self-calls están representadas correctamente
- [ ] Lifelines de objetos creados empiezan después del `<<create>>`
- [ ] Flujo interfaz → implementación es consistente en todos los repositorios

---

## 🔢 Resumen de Elementos

- **20 participantes** (1 actor + 19 objetos/interfaces)
- **9 Combined Fragments ALT** (anidados)
- **3 creaciones con <<create>>** (algorithm, tempVisit, visit)
- **2 notas de sección** (Cálculo de Puntos, Creación de Visita)
- **~60 mensajes** incluyendo llamadas a interfaces
- **Anidación máxima**: 8 niveles de ALTs

---

## 🔗 Alternativa: Visualizar PlantUML Online

Si prefieres ver el diagrama antes de replicarlo en Astah:

1. Ve a: https://www.planttext.com/
2. Copia el contenido de `registrar_visita_secuencia.puml`
3. Pega en el editor
4. El diagrama se renderizará automáticamente

O usa:
- https://plantuml.com/es/sequence-diagram (documentación)
- http://www.plantuml.com/plantuml/uml/ (editor online oficial)

---

## 📝 Notas Adicionales

- El diagrama sigue estrictamente UML 2.5 Sequence Diagram notation
- Representa el **Happy Path** completo (con ALTs para validaciones que lanzan excepciones)
- Incluye el flujo completo de cálculo de puntos con Strategy Pattern
- **Muestra correctamente la separación Interfaz/Implementación** (Dependency Inversion)
- Duración estimada de replicación en Astah: **90-120 minutos** (debido a anidación de ALTs)

---

**¿Necesitas ayuda?** Si alguna parte no está clara o quieres ajustar algo del diagrama,
avísame y lo modifico!
