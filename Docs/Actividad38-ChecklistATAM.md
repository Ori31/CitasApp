# Actividad #38 – Práctica .NET: Checklist simplificado de ATAM

**Sistema evaluado:** CitasApp (ASP.NET Core MVC, .NET 10)
**Método:** ATAM (Architecture Tradeoff Analysis Method) — versión simplificada
**Fecha:** 2026-08-05

---

## 1. Presentación del ATAM y contexto

El ATAM es un método de evaluación de arquitecturas basado en escenarios que permite identificar riesgos, puntos de sensibilidad y tradeoffs antes de que la arquitectura esté completamente construida o evolucione.

### Checklist — Paso 1: Contexto y preparación

- [x] ¿Se definió el alcance de la evaluación (sistema completo, módulos críticos)?
- [x] ¿Se identificaron los stakeholders (desarrolladores, usuarios, docente, equipo de operaciones)?
- [x] ¿Se fijaron los atributos de calidad prioritarios?
- [x] ¿Se dispone de los documentos arquitectónicos y del código fuente?

**Contexto del sistema:** Aplicación MVC para gestionar pacientes, médicos y citas médicas. Arquitectura en capas: `Controllers` → `Services` → `Repositories` → `Models`, con datos simulados en memoria y enlaces hacia `wwwroot`/vistas Razor. Incorpora DI, validación de modelos y un pipeline CI (GitHub Actions).

---

## 2. Drivers del negocio

### Checklist — Paso 2: Drivers de negocio

- [x] ¿Se identificaron los objetivos de negocio?
- [x] ¿Se identificaron los usuarios y su perfil?
- [x] ¿Se priorizaron las restricciones (tiempo, presupuesto, tecnología)?

| Driver | Descripción | Prioridad |
|--------|-------------|-----------|
| Registro de pacientes y médicos | Alta de registros con validación | Alta |
| Consulta de citas | Visualización del historial de citas por paciente | Alta |
| Facilidad de evolución | Requisitos de la práctica (pruebas, CI, análisis) | Alta |
| Costo de infraestructura | Datos en memoria, sin base de datos externa | Media |
| Corrección y mantenibilidad | Refactorización para eliminar code smells | Alta |

---

## 3. Presentación de la arquitectura

### Checklist — Paso 3: Vista arquitectónica

- [x] ¿Se documentó la estructura en capas?
- [x] ¿Se identificaron los componentes y sus responsabilidades?
- [x] ¿Se documentaron las interacciones principales (diagrama de secuencia mental)?

```
┌─────────────────────────────────────────────────────────┐
│  Cliente (Navegador)                                     │
└──────────────┬──────────────────────────────────────────┘
               ▼
┌─────────────────────────── Controllers ─────────────────┐
│  PacienteController · MedicoController · CitaController │
└──────────────┬──────────────────────────────────────────┘
               ▼
┌──────────────────────────── Services ───────────────────┐
│  CitaService (vincula Citas ↔ Paciente ↔ Médico)        │
└──────────────┬──────────────────────────────────────────┘
               ▼
┌────────────────────────── Repositories ─────────────────┐
│  PacienteRepository · MedicoRepository · CitaRepository │
└──────────────┬──────────────────────────────────────────┘
               ▼
┌───────────────────────────── Models ────────────────────┐
│  Paciente · Medico · Cita · EstadoCita · ErrorViewModel │
└─────────────────────────────────────────────────────────┘
```

**Aproximaciones arquitectónicas identificadas:**
1. Arquitectura en capas (presentación / aplicación / datos).
2. Inversión de dependencias mediante interfaces de repositorio y servicio.
3. Inyección de dependencias (Singleton) en `Program.cs`.
4. Patrón Repository y Patrón Service (separación de responsabilidades).
5. Vistas Razor con Tag Helpers y validación del lado del servidor (`[Required]`, `[EmailAddress]`).
6. Datos simulados en memoria (no persistente).
7. Pipeline CI con GitHub Actions para build + test.

---

## 4. Identificación de aproximaciones arquitectónicas

### Checklist — Paso 4: Aproximaciones clave

- [x] ¿Se listaron los patrones y estilos usados?
- [x] ¿Se relacionó cada aproximación con los atributos de calidad que impacta?

| Aproximación | Atributos impactados |
|--------------|----------------------|
| Capas + Repository | Mantenibilidad, Testabilidad, Modificabilidad |
| Service (CitaService) | Cohesión, Eliminación de duplicación |
| Inyección de dependencias | Testabilidad, Bajo acoplamiento |
| Datos en memoria | Simplicidad, Rendimiento (pero limita Escalabilidad/Persistencia) |
| Validación de modelos | Correctitud, Seguridad |
| CI (GitHub Actions) | Confiabilidad del proceso, Repetibilidad |

---

## 5. Árbol de utilidad (Utility Tree)

### Checklist — Paso 5: Atributos de calidad priorizados

- [x] ¿Se seleccionaron 3–5 atributos de calidad?
- [x] ¿Cada atributo tiene escenarios medibles (fuente, estímulo, respuesta, medida)?

| Atributo | Refinamiento | Escenario (estímulo → respuesta → medida) | Prioridad |
|----------|--------------|-------------------------------------------|-----------|
| **Modificabilidad** | Agregar entidad | Nuevo requisito → agregar modelo + repositorio + servicio → impacto confinado a capas | Alta |
| **Testabilidad** | Aislar lógica | Ejecutar `dotnet test` → repositorios/servicios se prueban sin HTTP → 26 pruebas en verde | Alta |
| **Confiabilidad** | Fallo de datos | Paciente inexistente → `NotFound` / "Desconocido" → sin excepciones | Alta |
| **Seguridad** | Entrada maliciosa | Form POST con datos inválidos → `ModelState.IsValid` rechaza → sin inyección/validación de antiforgery | Media |
| **Rendimiento** | Consultas frecuentes | Listar citas → datos en memoria → respuesta < 100 ms | Media |
| **Escalabilidad** | Crecimiento de datos | Volumen creciente → datos en memoria + Singleton → **limitado** (tradeoff) | Baja |

---

## 6. Análisis de escenarios

### Checklist — Paso 6: Escenarios evaluados

- [x] ¿Se validó el escenario de modificabilidad (agregar una entidad "Especialidad")?
- [x] ¿Se validó el escenario de testabilidad?
- [x] ¿Se validó el escenario de fallo (datos inexistentes)?
- [x] ¿Se validó el escenario de persistencia (reinicio del servidor)?

| Escenario | Resultado | ¿Aproximación que lo satisface? |
|-----------|-----------|-------------------------------|
| Agregar entidad nueva | Extensible: `Model` + `IRepo` + `Repo` + `Service` + controlador | Sí (capas + Repository) |
| Probar lógica de negocio | `CitaService` y repositorios cubiertos por 26 pruebas unitarias | Sí (interfaces + DI) |
| Paciente/médico inexistente | `NotFound()` y fallback "Desconocido" | Sí (manejo de casos nulos) |
| Reinicio del servidor | **Los datos se pierden** (en memoria) | No — riesgo conocido |
| Alta concurrencia | Singleton mutable compartido entre peticiones | Riesgo (condición de carrera) |

---

## 7. Lluvia de ideas de escenarios (brainstorming)

### Checklist — Paso 7: Escenarios de riesgo adicionales

- [x] ¿Se exploraron escenarios extremos (picos de carga, datos corruptos, persistencia)?
- [x] ¿Se incluyó un escenario de seguridad?

1. **Persistencia:** El sistema pierde los datos al reiniciar → decisión de diseño aceptada (simulado), pero impide uso productivo real.
2. **Concurrencia:** Repositorios Singleton mutables → dos `POST Create` simultáneos podrían asignar el mismo `Id` (condición de carrera). La lista `List<T>` no es thread-safe.
3. **Crecimiento:** Listas en memoria → sin índice ni paginación → degradación de rendimiento con muchos registros.
4. **Seguridad del formulario:** El token antiforgery se requiere en `Create`; el resto de acciones son `GET` de solo lectura.

---

## 8. Análisis de tradeoffs y riesgos

### Checklist — Paso 8: Riesgos, sensibilidades y tradeoffs

- [x] ¿Se listaron los riesgos arquitectónicos?
- [x] ¿Se identificaron puntos de sensibilidad?
- [x] ¿Se identificaron tradeoffs?

### Riesgos

| Riesgo | Probabilidad | Impacto | Mitigación sugerida |
|--------|--------------|---------|---------------------|
| Pérdida de datos al reiniciar | Alta | Medio | Migrar a EF Core + SQLite (fase siguiente) |
| Condición de carrera en Singleton mutable | Media | Medio | Hacer repositorios thread-safe o transient |
| Escalabilidad limitada | Alta (a futuro) | Bajo (práctica) | Paginación + base de datos |

### Puntos de sensibilidad

- El estado **mutable en memoria** (Singleton) es sensible al número de peticiones simultáneas.
- El acoplamiento de `CitaService` a tres repositorios hace que cambios en las entidades requieran tocar el servicio (módulo central).

### Tradeoffs

| Decisión | Ventaja | Costo |
|----------|---------|-------|
| Datos en memoria | Cero infraestructura, máximo rendimiento | No persistencia, sin concurrencia segura |
| Separación en capas + DI | Alta testabilidad y modificabilidad | Más archivos/más abstracciones para un sistema pequeño |
| Validación de servidor + antiforgery | Seguridad y correctitud | Trabajo adicional en cada formulario |
| CI con build + test | Calidad garantizada en cada cambio | Tiempo de ejecución y mantenimiento del workflow |

---

## 9. Presentación de resultados

### Checklist — Paso 9: Resultados y conclusiones

- [x] ¿Se documentaron los hallazgos?
- [x] ¿Se formularon recomendaciones priorizadas?

### Hallazgos

1. La arquitectura en capas es **apropiada** para el objetivo del sistema y su evolución.
2. La inyección de dependencias y los repositorios permiten **pruebas unitarias** sin servidor HTTP (26 pruebas).
3. La refactorización (Actividad #32) eliminó el acoplamiento entre controladores y el código duplicado, mejorando la mantenibilidad.
4. El mayor **riesgo arquitectónico** es el almacenamiento en memoria (no persistente y no thread-safe).

### Recomendaciones priorizadas

1. **Alta:** Sustituir los repositorios en memoria por persistencia real (EF Core + SQLite) manteniendo las interfaces actuales (el cambio es transparente para controladores y vistas).
2. **Media:** Inyectar repositorios como `Scoped` o añadir sincronización si el estado sigue en memoria.
3. **Media:** Añadir pruebas de integración con `WebApplicationFactory` para cubrir el flujo HTTP completo.
4. **Baja:** Añadir paginación y ordenamiento en los listados.

### Conclusión

El sistema **cumple** con los atributos de calidad priorizados (modificabilidad, testabilidad, confiabilidad) para el contexto de la práctica. Las decisiones de diseño actuales presentan tradeoffs aceptables mientras el sistema permanezca en un entorno académico; la persistencia es el primer punto a resolver para cualquier despliegue real.
