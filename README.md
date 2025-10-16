# DummyApiRest

RESTful API creada con .NET 9 siguiendo Clean Architecture

## Estructura del Proyecto

La solución está organizada en tres proyectos siguiendo los principios de Clean Architecture:

### 📁 Api
Proyecto Web API que maneja las peticiones HTTP.
```
/Api
├── /Controllers          # Controladores de la API
├── Program.cs           # Punto de entrada y configuración
└── appsettings.json     # Configuración de la aplicación
```

### 📁 Core
Contiene toda la lógica de negocio y aplicación (sin dependencias externas).
```
/Core
├── /Domain
│   ├── /Entities        # Entidades del dominio (POCOs)
│   ├── /Interfaces      # Contratos de repositorios
│   └── /ValueObjects    # Objetos de valor
│
├── /Application
│   ├── /Interfaces      # Contratos de servicios de aplicación
│   ├── /Services        # Implementaciones de servicios
│   ├── /DTOs           # Data Transfer Objects
│   └── /QueryFilters   # Filtros para consultas (paginación, etc.)
│
└── /Extensions
    └── ServiceCollectionExtensions.cs  # DI para servicios del Core
```

### 📁 Infrastructure
Implementaciones concretas usando tecnologías específicas.
```
/Infrastructure
├── /Persistence
│   ├── /Configurations  # Configuraciones de EF Core
│   ├── /Repositories   # Implementaciones de repositorios
│   └── AppDbContext.cs # Contexto de Entity Framework
│
├── /Filters            # Filtros de ASP.NET Core
└── /Extensions
    └── ServiceCollectionExtensions.cs  # DI para Infrastructure
```

## Tecnologías Utilizadas

- **.NET 9.0**
- **ASP.NET Core Web API**
- **Entity Framework Core** (por configurar)
- **OpenAPI/Swagger** para documentación

## Dependencias entre Proyectos

```
Api → Core
Api → Infrastructure
Infrastructure → Core
Core → (sin dependencias)
```

## Comenzar

### Requisitos
- .NET 9 SDK

### Compilar la solución
```bash
dotnet build
```

### Ejecutar la API
```bash
cd Api
dotnet run
```

### Restaurar paquetes
```bash
dotnet restore
```

## Características

✅ Clean Architecture implementada  
✅ Inyección de dependencias configurada  
✅ Estructura modular y escalable  
✅ Separación clara de responsabilidades  

---

**Creado con VibeCoding** 🎯
