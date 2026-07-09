# CitasApp

**Alumno:** Sergio Orion Huerta Martinez  
**Grupo:** 3B  
**Materia:** Arquitectura de Software  
**Institución:** Instituto Tecnológico de Software  

---

## Descripción

CitasApp es un sistema web de gestión de citas médicas desarrollado con ASP.NET Core MVC. Permite administrar pacientes, médicos y citas de forma sencilla. Esta versión del proyecto ha sido refactorizada hacia una **Arquitectura Hexagonal (Puertos y Adaptadores)**, lo que permite una clara separación de responsabilidades aislando la lógica de negocio (dominio) de los detalles técnicos como la interfaz de usuario y la persistencia de datos.

---

## Funcionalidades

<img width="1440" height="811" alt="image" src="https://github.com/user-attachments/assets/e9e193ac-783b-4b49-86f5-b32146d99ec3" />
<img width="1440" height="814" alt="image" src="https://github.com/user-attachments/assets/e0ed0334-760f-4ba3-98c8-47cc18d1a3f6" />
<img width="1440" height="812" alt="image" src="https://github.com/user-attachments/assets/6eb5f109-ee55-4aea-979d-2af760dcf343" />
<img width="1440" height="811" alt="image" src="https://github.com/user-attachments/assets/75dc6735-9c64-4691-951e-b3cb72feb6e2" />
<img width="1440" height="803" alt="image" src="https://github.com/user-attachments/assets/f48cb352-96ff-4469-b2a0-8c70359c43fe" />

### Pacientes
- Listar todos los pacientes registrados en tarjetas visuales.
- Ver el detalle individual de cada paciente.
- Registrar nuevos pacientes.

### Médicos
- Listar médicos con su especialidad.
- Ver el detalle de cada médico.
- Registrar nuevos médicos.

### Citas
- Listar citas mostrando el nombre del paciente, médico asignado, fecha, hora y estado.
- Ver el detalle completo de cada cita.
- Registrar nuevas citas seleccionando paciente, médico, fecha, hora, motivo y estado.

---

## ¿Por qué Arquitectura Hexagonal?

La decisión de migrar de un MVC tradicional a una **Arquitectura Hexagonal** (también conocida como Puertos y Adaptadores) responde a tres beneficios fundamentales para la calidad y escalabilidad del software:

1. **Aislamiento del Dominio:** Las reglas de negocio (las entidades médicas, citas, y servicios) son el núcleo de la aplicación. Al aislarlas, aseguramos que cambios en la interfaz gráfica (Bootstrap) o en la base de datos (pasar de JSON a SQLite o SQL Server) no afecten la lógica central.
2. **Alta Testabilidad:** Al depender de interfaces (puertos) en lugar de implementaciones concretas, es posible crear pruebas unitarias (Mocks) para la lógica de negocio sin necesidad de conectarse a una base de datos real o montar un servidor web.
3. **Mantenibilidad a largo plazo:** Si mañana se requiere desarrollar una API REST o una aplicación móvil, la capa de `Core` permanecerá intacta; simplemente se añadiría un nuevo *Adaptador de Entrada*.

### Diagrama de la Arquitectura CitasApp

```mermaid
flowchart LR
    subgraph Presentacion ["Capa de Presentación (Web)"]
        MVC[Controladores MVC y Vistas Razor]
    end

    subgraph Core ["Capa de Dominio y Aplicación (El Hexágono)"]
        direction TB
        IS[Puertos Entrada: IServices]
        Serv[Servicios: Casos de Uso]
        Ent[Entidades: Paciente, Cita, Medico]
        IR[Puertos Salida: IRepositories]
        
        IS -.->|Implementa| Serv
        Serv -->|Usa| Ent
        Serv -->|Define contrato| IR
    end

    subgraph Infraestructura ["Capa de Infraestructura"]
        Repo[Adaptadores: Repositorios JSON / EF Core]
    end

    MVC -->|Invoca| IS
    Repo -.->|Implementa| IR
```
