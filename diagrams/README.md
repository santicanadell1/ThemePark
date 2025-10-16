# Diagramas de Secuencia - ThemePark

## 📁 Archivos Generados

### 1. **registrar_visita_secuencia.puml**
- Formato: PlantUML
- Contenido: Diagrama de secuencia completo en notación UML 2.5
- Uso:
  - Renderizar en https://www.planttext.com/
  - Renderizar en http://www.plantuml.com/plantuml/uml/
  - Generar imagen con PlantUML CLI
  - **Usar como referencia para replicar en Astah UML**

### 2. **GUIA_ASTAH_UML.md**
- Formato: Markdown
- Contenido: Guía paso a paso para replicar el diagrama en Astah UML
- Incluye:
  - Lista completa de participantes
  - Todos los mensajes en orden secuencial
  - Instrucciones para Combined Fragments (ALT, OPT)
  - Instrucciones para creación de objetos con `<<create>>`
  - Tips de formato y activaciones
  - Checklist de validación

### 3. **registrar_visita_secuencia.md**
- Formato: Markdown con Mermaid
- Contenido: Visualización del diagrama + documentación completa
- Incluye:
  - Diagrama renderizable en GitHub/Markdown viewers
  - Descripción del flujo completo
  - Tabla de objetos creados
  - Explicación del cálculo de puntos
  - Referencias al código fuente

---

## 🎯 Funcionalidad Documentada

**Registrar Visita con Cálculo de Puntos**

- **Endpoint**: `POST /attractions/{nombre}/access`
- **Método**: `ValidateTicketAndRegisterAccess`
- **Flujo**: Happy Path (sin excepciones)
- **Características destacadas**:
  - Validaciones completas (atracción, aforo, edad, incidencias)
  - Soporte para acceso por NFC y QR
  - **Cálculo de puntos usando Strategy Pattern**
  - Creación de visita con puntos asignados
  - Actualización de aforo automática

---

## 📊 Elementos del Diagrama

### Participantes
- **1 Actor**: Operador de Atracción
- **11 Objetos**:
  - Controller
  - Business Logic
  - 5 Repositories (Attraction, User, Tickets, Visit, ScoringStrategy)
  - Algorithm Factory
  - Algorithm
  - Attraction entity
  - Visit entity (final)

### Mensajes
- **~45 interacciones** totales
- **3 creaciones** con `<<create>>`
- **2 Combined Fragments** (ALT para QR/NFC, OPT para scoring)
- **2 secciones destacadas** con notas (Cálculo de Puntos, Creación de Visita)

---

## 🚀 Cómo Usar

### Opción 1: Visualizar PlantUML Online
1. Abrir https://www.planttext.com/
2. Copiar contenido de `registrar_visita_secuencia.puml`
3. Pegar en el editor
4. Ver diagrama renderizado

### Opción 2: Visualizar Mermaid
1. Abrir `registrar_visita_secuencia.md` en GitHub
2. O usar https://mermaid.live/
3. Copiar el bloque Mermaid
4. Ver diagrama renderizado

### Opción 3: Replicar en Astah UML ⭐
1. Abrir Astah UML
2. Crear nuevo Sequence Diagram
3. Seguir **GUIA_ASTAH_UML.md** paso a paso
4. Validar con checklist al final de la guía

### Opción 4: Generar Imagen (PlantUML CLI)
```bash
# Requiere Java + PlantUML instalado
java -jar plantuml.jar registrar_visita_secuencia.puml
# Genera: registrar_visita_secuencia.png
```

---

## 📝 Convenciones UML Seguidas

- ✅ Líneas sólidas para llamadas síncronas
- ✅ Líneas punteadas para retornos
- ✅ Activaciones (barras verticales) correctas
- ✅ `<<create>>` para creación de instancias
- ✅ Combined Fragments (ALT, OPT) con condiciones
- ✅ Notas para secciones importantes
- ✅ Self-calls para lógica interna
- ✅ Lifelines empiezan después de `<<create>>` para objetos nuevos

---

## 🎨 Secciones Destacadas

### 1. Cálculo de Puntos (Azul)
- Obtención de estrategia activa
- Creación dinámica de algoritmo
- Evaluación de tipo de atracción
- Consideración de visitas previas
- **Resultado**: Puntos calculados

### 2. Creación de Visita (Verde)
- Instanciación de Visit con puntos
- Persistencia en base de datos
- Incremento de aforo
- Retorno de visita creada

---

## 🔗 Referencias

- **Código fuente**: `ThemePark/ThemeParkApi/Controllers/AttractionsController.cs:36-41`
- **Business Logic**: `ThemePark/ThemePark.BusinessLogic/AttractionsBusinessLogic.cs:60-144`
- **Algoritmo de scoring**: `ThemePark/ThemePark.BusinessLogic/Algorithms/PuntuacionPorAtraccionAlgorithm.cs`
- **Domain entities**:
  - `ThemePark/ThemePark.Domain/Entities/Visit.cs`
  - `ThemePark/ThemePark.Domain/Entities/Attraction.cs`
  - `ThemePark/ThemePark.Domain/Entities/User.cs`

---

## ❓ Preguntas Frecuentes

### ¿Por qué hay un tempVisit y un visit?
- **tempVisit**: Objeto temporal creado solo para calcular puntos
- **visit**: Objeto final que se persiste en la base de datos

### ¿Cómo funciona el cálculo de puntos?
1. Se obtiene la estrategia de scoring activa
2. Se crea el algoritmo correspondiente (Factory Pattern)
3. El algoritmo evalúa: tipo de atracción + configuración + visitas previas
4. Retorna los puntos calculados

### ¿Qué pasa si no hay estrategia activa?
- Los puntos se calculan como 0
- La visita se crea normalmente

### ¿Qué diferencia hay entre QR y NFC?
- **QR**: Se busca primero el ticket, luego el usuario
- **NFC**: Se busca primero el usuario, luego su ticket válido del día
- Ambos flujos convergen en las mismas validaciones

---

## ✅ Checklist para Astah

Antes de dar por terminado tu diagrama en Astah, verifica:

- [ ] Todos los participantes están presentes
- [ ] Orden de participantes es correcto (izquierda a derecha)
- [ ] Activaciones están bien posicionadas
- [ ] Mensajes de creación usan `<<create>>`
- [ ] Retornos usan líneas punteadas
- [ ] Combined Fragment ALT tiene 2 operandos (QR/NFC)
- [ ] Combined Fragment OPT para scoring opcional
- [ ] Notas destacan secciones clave
- [ ] Self-calls están representadas
- [ ] Lifelines de objetos creados empiezan tras `<<create>>`

---

**Creado por**: Claude Code
**Fecha**: 2025-10-07
**Proyecto**: ThemePark - Obligatorio DA2
