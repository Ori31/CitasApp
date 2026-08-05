# Actividad #32 – Práctica .NET: Detectar code smells y refactorizar

## Código original analizado

El proyecto `CitasApp` es una aplicación ASP.NET Core MVC que gestiona pacientes, médicos y citas médicas con datos simulados en memoria.

## Code smells detectados

| # | Smell | Ubicación | Descripción |
|---|-------|-----------|-------------|
| 1 | **Estado global mutable** | `PacienteController`, `MedicoController`, `CitaController` | Las listas de datos viven como campos `static` dentro de los controladores, mezclando acceso a datos con presentación. |
| 2 | **Acoplamiento entre controladores (Inappropriate Intimacy)** | `CitaController.Index` y `PorPaciente` | `CitaController` accede directamente a `PacienteController.Pacientes` y `MedicoController.Medicos`, creando dependencias cruzadas entre controladores. |
| 3 | **Código duplicado (Duplicated Code)** | `CitaController.Index` y `PorPaciente` | El bucle `foreach` que vincula `Paciente` y `Medico` a cada cita está duplicado en ambas acciones. |
| 4 | **Magic strings** | `CitaController`, vistas | Los estados `"Confirmada"` y `"Pendiente"` y el texto `"No asignado"` están hardcodeados en el código y en las vistas. |
| 5 | **Malas convenciones de nombres** | Modelos `Paciente`, `Medico`, `Cita` | Propiedades en minúscula (`nombre`, `email`, `telefono`, `especialidad`) violan la convención PascalCase de C#. |
| 6 | **Código muerto / funcionalidad incompleta** | Vistas `Paciente/Create` y `Medico/Create` | Existían vistas y botones "Registrar Nuevo…" pero las acciones `Create` no estaban implementadas. |
| 7 | **Código orgánico / formato inconsistente** | Modelos | Indentación irregular, líneas en blanco aleatorias y propiedades no inicializadas (nullable enabled) sin valores por defecto. |
| 8 | **God object latente** | Controladores | Cada controlador acumulaba datos + acceso a datos + lógica de negocio + presentación. |

## Refactorización aplicada

1. **Modelos** (`Models/`)
   - Propiedades renombradas a PascalCase: `Nombre`, `Email`, `Telefono`, `Especialidad`, `PacienteId`, `MedicoId`, `Fecha`, `Hora`, `Motivo`, `Estado`.
   - Propiedades inicializadas con `= string.Empty;` para cumplir con `Nullable enable`.
   - Atributos de validación `[Required]` y `[EmailAddress]` añadidos.
   - Nueva clase `EstadoCita` con constantes `Confirmada`, `Pendiente`, `Cancelada` (elimina magic strings).

2. **Capa de datos** (`Data/Repositories/`)
   - Interfaces `IPacienteRepository`, `IMedicoRepository`, `ICitaRepository` e implementaciones en memoria.
   - Los datos salen de los controladores y pasan a los repositorios.
   - Los repositorios son `Singleton` registrados mediante inyección de dependencias en `Program.cs`.

3. **Capa de servicios** (`Services/CitaService.cs`)
   - `ICitaService` encapsula el "join" entre citas, pacientes y médicos.
   - Elimina el código duplicado y el acoplamiento entre controladores (`VincularDatos` es un único método privado).
   - `ObtenerNombrePaciente` centraliza el fallback "Desconocido".

4. **Controladores** (`Controllers/`)
   - Reciben sus dependencias por constructor (inyección de dependencias).
   - Ya no exponen datos estáticos ni dependen de otros controladores.
   - Se implementaron las acciones `Create` (GET/POST) que faltaban, con `ModelState.IsValid`.

5. **Program.cs**
   - Registro de repositorios y servicios en el contenedor de DI.

## Resultado

- Los controladores quedan delgados: solo orquestan la interacción HTTP.
- La lógica de datos y negocio es testeable de forma aislada (repositorios y servicios).
- El código sigue la convención de nomenclatura de .NET.
- Sin código duplicado ni acoplamiento entre controladores.
- Base lista para la Actividad #35 (pruebas y CI).
