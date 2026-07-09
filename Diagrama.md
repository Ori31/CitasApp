```markdown
# Diagrama de Arquitectura: CitasApp

Este documento ilustra la arquitectura base sobre la cual está construida la aplicación `CitasApp`, utilizando el patrón de **Arquitectura Hexagonal (Puertos y Adaptadores)**.

## Representación Visual (Mermaid)

```mermaid
graph TD
    %% Estilos de las capas
    classDef presentacion fill:#e3f2fd,stroke:#1e88e5,stroke-width:2px;
    classDef core fill:#e8f5e9,stroke:#43a047,stroke-width:2px;
    classDef infraestructura fill:#fff3e0,stroke:#fb8c00,stroke-width:2px;

    subgraph Presentacion ["Adaptadores de Entrada (Capa Web)"]
        A[Controladores ASP.NET MVC]:::presentacion
        B[Vistas Razor .cshtml]:::presentacion
    end

    subgraph Core ["El Hexágono (Dominio y Aplicación)"]
        C(Puertos de Entrada: IServices):::core
        D{Casos de Uso / Services}:::core
        E[(Entidades del Dominio)]:::core
        F(Puertos de Salida: IRepositories):::core
        
        C -.->|Implementados por| D
        D -->|Orquestan| E
        D -->|Dependen de| F
    end

    subgraph Infraestructura ["Adaptadores de Salida (Persistencia)"]
        G[Repositorios JSON]:::infraestructura
        H[Repositorios EF Core / SQLite]:::infraestructura
    end

    %% Relaciones entre capas
    A -->|Inyectan| C
    B -.->|Renderizados por| A
    G -.->|Implementan| F
    H -.->|Implementan| F

```
