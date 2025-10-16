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
- **JWT Authentication** (Bearer Token)
- **Swagger UI** con autenticación JWT integrada
- **Serilog** para logging estructurado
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
✅ **Autenticación JWT implementada**  
✅ **Swagger UI con soporte JWT**  
✅ **Sistema de logging con Serilog**  
✅ Logs diarios en archivos locales  
✅ Documentación XML automática  

## 🔐 Autenticación JWT

La API incluye autenticación JWT completamente configurada.

### Endpoints de Autenticación

#### Login
```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "admin123"
}
```

**Respuesta:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "username": "admin",
  "expiresAt": "2025-10-16T20:30:00Z"
}
```

#### Verificar Autenticación
```http
GET /api/auth/me
Authorization: Bearer {tu_token_aquí}
```

### Usuarios de Prueba

| Username | Password  |
|----------|-----------|
| admin    | admin123  |
| user     | user123   |

### 📖 Guía Completa

Para información detallada sobre cómo usar JWT en tus controladores, ver:
- **[JWT-AUTH-GUIDE.md](JWT-AUTH-GUIDE.md)** - Guía completa de autenticación
- **[Api/Auth.http](Api/Auth.http)** - Ejemplos de peticiones HTTP

### Proteger Endpoints

```csharp
[Authorize]  // Requiere autenticación
[HttpGet]
public IActionResult GetSecureData()
{
    var username = User.Identity?.Name;
    return Ok($"Hola {username}!");
}
```

## 📊 Swagger UI

La API incluye Swagger UI completamente configurado con soporte para autenticación JWT.

### Acceder a Swagger

1. Ejecuta la API:
   ```bash
   cd Api
   dotnet run
   ```

2. Abre tu navegador en:
   ```
   https://localhost:5001/swagger
   ```

### Probar con JWT en Swagger

1. **Login**: Usa el endpoint `POST /api/auth/login` con las credenciales
2. **Copiar Token**: Copia el token de la respuesta
3. **Autorizar**: Haz clic en el botón "Authorize" 🔓 en la esquina superior derecha
4. **Ingresar Token**: Escribe `Bearer {tu_token}` y autoriza
5. **Probar Endpoints**: Ahora puedes probar todos los endpoints protegidos

### 📖 Guía Detallada de Swagger

Para más información sobre cómo usar Swagger:
- **[SWAGGER-QUICKSTART.md](SWAGGER-QUICKSTART.md)** ⚡ - Inicio rápido (3 pasos)
- **[SWAGGER-GUIDE.md](SWAGGER-GUIDE.md)** - Guía completa de Swagger UI

### Características de Swagger

✅ Prueba endpoints directamente desde el navegador  
✅ Autenticación JWT integrada  
✅ Documentación automática de todos los endpoints  
✅ Generación de comandos cURL  
✅ Validación de modelos en tiempo real  
✅ Visualización de schemas y DTOs

## 📝 Sistema de Logging

La API incluye **Serilog** configurado para logging estructurado con archivos diarios.

### Características del Logger

- **📁 Archivos Diarios**: Un archivo por día en `Api/Logger/log-YYYYMMDD.txt`
- **🔄 Rotación Automática**: Crea nuevo archivo cada día y al alcanzar 10MB
- **📊 Retención**: Mantiene los últimos 30 archivos
- **🖥️ Dual Output**: Logs en consola y archivo simultáneamente
- **🏗️ Structured Logging**: Logs estructurados y buscables

### Ejemplo de Uso

```csharp
public class MiController : ControllerBase
{
    private readonly ILogger<MiController> _logger;

    public MiController(ILogger<MiController> logger)
    {
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRequest request)
    {
        _logger.LogInformation("Creando recurso {Name} por usuario {User}", 
            request.Name, 
            User.Identity?.Name);

        try
        {
            // tu código aquí
            _logger.LogInformation("Recurso {Id} creado exitosamente", result.Id);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear recurso {Name}", request.Name);
            return StatusCode(500, "Error interno del servidor");
        }
    }
}
```

### Ubicación de Logs

```
Api/
└── Logger/
    ├── log-20251016.txt    ← Hoy
    ├── log-20251015.txt    ← Ayer
    └── log-20251014.txt    ← Logs anteriores
```

### Formato de Log

```
2025-10-16 15:30:45.123 +00:00 [INF] [Api.Controllers.AuthController] Login attempt for user: admin from IP: ::1
2025-10-16 15:30:46.456 +00:00 [INF] [Api.Controllers.AuthController] Successful login for user: admin
2025-10-16 15:31:15.234 +00:00 [WRN] [Api.Controllers.AuthController] Failed login attempt for user: hacker
```

### 📖 Guía Completa de Logging

Para información detallada sobre cómo usar el logger:
- **[LOGGER-GUIDE.md](LOGGER-GUIDE.md)** - Guía completa de logging

### Niveles de Log

| Nivel | Uso |
|-------|-----|
| **Information** | Eventos importantes (login, creación) |
| **Warning** | Situaciones anormales (login fallido) |
| **Error** | Errores que no detienen la app |
| **Fatal** | Errores críticos |

---

**Creado con VibeCoding** 🎯
