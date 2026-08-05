# Actividad #35 – Práctica .NET: Pruebas y pipeline CI

## 1. Proyecto de pruebas

Se creó el proyecto **`tests/CitasApp.Tests`** (xUnit, `net10.0`) y se agregó a la solución `CitasApp.slnx`.

### Estructura de pruebas

| Archivo | Sujeto bajo prueba | Casos |
|---------|-------------------|-------|
| `Repositories/PacienteRepositoryTests.cs` | `PacienteRepository` | Listado, búsqueda por id, alta con asignación de id |
| `Repositories/MedicoRepositoryTests.cs` | `MedicoRepository` | Listado, búsqueda por id, alta con asignación de id |
| `Repositories/CitaRepositoryTests.cs` | `CitaRepository` | Listado, filtrado por paciente |
| `Services/CitaServiceTests.cs` | `CitaService` | Vinculación paciente/médico, filtrado, nombre de paciente |
| `Controllers/PacienteControllerTests.cs` | `PacienteController` | Index, Detalle (ok/NotFound), Create POST |
| `Controllers/MedicoControllerTests.cs` | `MedicoController` | Index, Detalle (ok/NotFound), Create POST |
| `Controllers/CitaControllerTests.cs` | `CitaController` | Index con datos vinculados, PorPaciente + ViewBag |

**Total: 26 pruebas**, todas en verde.

> Nota: se excluyó la carpeta `tests/**` del proyecto web (`CitasApp.csproj`) para evitar que el SDK de `Microsoft.NET.Sdk.Web` la compile como parte de la aplicación.

## 2. Pipeline CI

Se creó el workflow **`.github/workflows/ci.yml`** (GitHub Actions) con un job `build-and-test`:

1. **Checkout** del repositorio (`actions/checkout@v4`).
2. **Setup .NET** 10.0.x (`actions/setup-dotnet@v4`).
3. **Restore** de paquetes: `dotnet restore CitasApp.slnx`.
4. **Build** en Release: `dotnet build ... --configuration Release`.
5. **Test**: `dotnet test ... --logger "trx;LogFileName=test-results.trx"`.
6. **Upload** de resultados de pruebas como artefacto (retención 7 días).

Se dispara en `push` y `pull_request` sobre la rama `master`.

### Validación local de los comandos del pipeline

```
dotnet build CitasApp.slnx --configuration Release  -> Compilación correcta (0 errores)
dotnet test CitasApp.slnx --no-build --configuration Release -> 26 correctas, 0 errores
```

## 3. Resultado

- La capa de datos, servicios y controladores quedan cubiertos por pruebas unitarias.
- El pipeline CI compila y ejecuta las pruebas automáticamente en cada push/PR.
- El código refactorizado en la Actividad #32 fue la condición para que estas pruebas fueran posibles (los repositorios y servicios son testeables de forma aislada).
