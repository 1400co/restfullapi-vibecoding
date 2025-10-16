# Guía de Logging - DummyApiRest

## 📋 Descripción General

La API utiliza **Serilog** como sistema de logging, configurado para escribir logs diarios en archivos locales dentro de la carpeta `Logger/`.

## ⚙️ Configuración

### Paquetes Instalados

```xml
<PackageReference Include="Serilog.AspNetCore" Version="9.0.0" />
<PackageReference Include="Serilog.Sinks.File" Version="7.0.0" />
```

### Ubicación de Logs

```
Api/
└── Logger/
    ├── log-20251016.txt    ← Log de hoy
    ├── log-20251015.txt    ← Log de ayer
    └── log-20251014.txt    ← Logs anteriores
```

### Configuración en appsettings.json

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "Microsoft.AspNetCore": "Warning",
        "System": "Warning"
      }
    },
    "WriteTo": [
      {
        "Name": "File",
        "Args": {
          "path": "Logger/log-.txt",
          "rollingInterval": "Day",
          "fileSizeLimitBytes": 10485760,
          "retainedFileCountLimit": 30,
          "rollOnFileSizeLimit": true
        }
      },
      {
        "Name": "Console"
      }
    ]
  }
}
```

### Características de la Configuración

- **📁 Archivos Diarios**: Un nuevo archivo cada día (formato: `log-20251016.txt`)
- **📊 Límite de Tamaño**: 10 MB por archivo
- **🗂️ Retención**: Mantiene los últimos 30 archivos
- **🔄 Rotación**: Crea nuevo archivo si alcanza el límite de tamaño
- **🖥️ Console + File**: Los logs se escriben en consola Y archivo

## 📝 Niveles de Log

Serilog soporta los siguientes niveles (de menor a mayor severidad):

| Nivel | Uso | Ejemplo |
|-------|-----|---------|
| **Verbose** | Información muy detallada | Valores de variables en loops |
| **Debug** | Información de depuración | Estado interno de objetos |
| **Information** | Eventos importantes | Login exitoso, inicio de app |
| **Warning** | Situaciones anormales pero manejables | Login fallido, validación |
| **Error** | Errores que no detienen la app | Excepción capturada |
| **Fatal** | Errores críticos | App no puede continuar |

## 🔧 Cómo Usar el Logger

### 1. Inyectar el Logger en tu Controlador

```csharp
public class MiController : ControllerBase
{
    private readonly ILogger<MiController> _logger;

    public MiController(ILogger<MiController> logger)
    {
        _logger = logger;
    }
}
```

### 2. Escribir Logs

#### Information - Eventos Normales

```csharp
_logger.LogInformation("Usuario {Username} inició sesión correctamente", username);
```

#### Warning - Situaciones Anormales

```csharp
_logger.LogWarning("Intento de login fallido para usuario: {Username} desde IP: {IpAddress}", 
    username, ipAddress);
```

#### Error - Errores Capturados

```csharp
try
{
    // código
}
catch (Exception ex)
{
    _logger.LogError(ex, "Error al procesar solicitud para usuario {Username}", username);
    return StatusCode(500, "Error interno del servidor");
}
```

#### Fatal - Errores Críticos

```csharp
_logger.LogFatal(ex, "La aplicación no puede continuar");
```

### 3. Logs con Propiedades Estructuradas

❌ **Evitar - String Interpolation**:
```csharp
// MAL - No estructurado
_logger.LogInformation($"Usuario {username} hizo login");
```

✅ **Usar - Structured Logging**:
```csharp
// BIEN - Estructurado y buscable
_logger.LogInformation("Usuario {Username} hizo login", username);
```

### 4. Múltiples Propiedades

```csharp
_logger.LogInformation(
    "Orden {OrderId} creada por {Username} con total {Total:C}", 
    orderId, 
    username, 
    totalAmount
);
```

### 5. Formateo de Valores

```csharp
// Moneda
_logger.LogInformation("Total: {Amount:C}", 1234.56);  // Total: $1,234.56

// Fecha
_logger.LogInformation("Fecha: {Date:yyyy-MM-dd}", DateTime.Now);

// JSON (serialización completa)
_logger.LogInformation("Usuario: {@User}", userObject);  // Serializa el objeto
```

## 📊 Ejemplo de Archivo de Log

```
Logger/log-20251016.txt
```

```
2025-10-16 15:30:45.123 +00:00 [INF] [DummyApiRest] Iniciando DummyApiRest...
2025-10-16 15:30:46.456 +00:00 [INF] [Api.Controllers.AuthController] Login attempt for user: admin from IP: ::1
2025-10-16 15:30:46.789 +00:00 [INF] [Api.Controllers.AuthController] Successful login for user: admin - Token expires at: 10/16/2025 4:30:46 PM
2025-10-16 15:31:15.234 +00:00 [INF] [Api.Controllers.AuthController] User admin accessed /me endpoint
2025-10-16 15:32:00.567 +00:00 [WRN] [Api.Controllers.AuthController] Failed login attempt for user: hacker from IP: 192.168.1.100
2025-10-16 15:33:22.890 +00:00 [ERR] [Api.Controllers.ProductsController] Error al obtener productos
System.Exception: Database connection failed
   at Api.Controllers.ProductsController.GetAll() in C:\...\ProductsController.cs:line 42
```

## 🎯 Ejemplos Prácticos

### Ejemplo 1: Controller con Logging Completo

```csharp
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ILogger<ProductsController> _logger;
    private readonly IProductService _productService;

    public ProductsController(
        ILogger<ProductsController> logger,
        IProductService productService)
    {
        _logger = logger;
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("Obteniendo todos los productos");
        
        try
        {
            var products = await _productService.GetAllAsync();
            _logger.LogInformation("Se obtuvieron {Count} productos", products.Count());
            return Ok(products);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener productos");
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest request)
    {
        _logger.LogInformation(
            "Creando producto {ProductName} por usuario {Username}", 
            request.Name, 
            User.Identity?.Name);

        try
        {
            var product = await _productService.CreateAsync(request);
            _logger.LogInformation("Producto {ProductId} creado exitosamente", product.Id);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning(
                "Validación fallida al crear producto: {Error}", 
                ex.Message);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear producto {ProductName}", request.Name);
            return StatusCode(500, "Error interno del servidor");
        }
    }
}
```

### Ejemplo 2: Service con Logging

```csharp
public class ProductService : IProductService
{
    private readonly ILogger<ProductService> _logger;
    private readonly IProductRepository _repository;

    public ProductService(
        ILogger<ProductService> logger,
        IProductRepository repository)
    {
        _logger = logger;
        _repository = repository;
    }

    public async Task<Product> CreateAsync(CreateProductRequest request)
    {
        _logger.LogDebug("Validando producto {ProductName}", request.Name);
        
        // Validación
        if (string.IsNullOrEmpty(request.Name))
        {
            _logger.LogWarning("Intento de crear producto sin nombre");
            throw new ValidationException("El nombre es requerido");
        }

        _logger.LogDebug("Guardando producto en base de datos");
        var product = await _repository.AddAsync(new Product { Name = request.Name });
        
        _logger.LogInformation(
            "Producto {ProductId} guardado: {@Product}", 
            product.Id, 
            product);
            
        return product;
    }
}
```

### Ejemplo 3: Middleware con Logging

```csharp
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var startTime = DateTime.UtcNow;
        
        _logger.LogInformation(
            "Iniciando request: {Method} {Path} desde {IpAddress}",
            context.Request.Method,
            context.Request.Path,
            context.Connection.RemoteIpAddress);

        await _next(context);

        var duration = DateTime.UtcNow - startTime;
        
        _logger.LogInformation(
            "Request completado: {Method} {Path} - Status: {StatusCode} - Duración: {Duration}ms",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            duration.TotalMilliseconds);
    }
}
```

## 🔍 Buscar en Logs

### Buscar por Usuario

```bash
# Windows PowerShell
Select-String -Path "Logger\log-*.txt" -Pattern "admin"

# Git Bash / Linux
grep "admin" Logger/log-*.txt
```

### Buscar Errores

```bash
# Buscar solo errores
Select-String -Path "Logger\log-*.txt" -Pattern "\[ERR\]"

# Buscar errores y warnings
Select-String -Path "Logger\log-*.txt" -Pattern "\[ERR\]|\[WRN\]"
```

### Buscar por Fecha/Hora

```bash
# Buscar logs de una hora específica
Select-String -Path "Logger\log-20251016.txt" -Pattern "15:30"
```

## 📈 Mejores Prácticas

### ✅ DO - Hacer

1. **Usar logging estructurado**:
   ```csharp
   _logger.LogInformation("Usuario {Username} hizo login", username);
   ```

2. **Loggear eventos importantes**:
   - Inicio/fin de operaciones
   - Login/logout
   - Creación/actualización de datos
   - Errores y excepciones

3. **Incluir contexto relevante**:
   ```csharp
   _logger.LogError(ex, 
       "Error al procesar orden {OrderId} para usuario {Username}", 
       orderId, username);
   ```

4. **Usar el nivel apropiado**:
   - Information: Flujo normal
   - Warning: Situaciones anormales
   - Error: Excepciones

### ❌ DON'T - Evitar

1. **No usar string interpolation**:
   ```csharp
   // ❌ MAL
   _logger.LogInformation($"Usuario {username}");
   
   // ✅ BIEN
   _logger.LogInformation("Usuario {Username}", username);
   ```

2. **No loggear información sensible**:
   ```csharp
   // ❌ MAL
   _logger.LogInformation("Password: {Password}", password);
   
   // ✅ BIEN
   _logger.LogInformation("Usuario autenticado: {Username}", username);
   ```

3. **No loggear en loops sin control**:
   ```csharp
   // ❌ MAL - Genera miles de logs
   foreach (var item in items)
   {
       _logger.LogInformation("Procesando {Item}", item);
   }
   
   // ✅ BIEN
   _logger.LogInformation("Procesando {Count} items", items.Count);
   ```

4. **No capturar y solo loggear**:
   ```csharp
   // ❌ MAL
   try { }
   catch (Exception ex)
   {
       _logger.LogError(ex, "Error");
       // No hacer nada más
   }
   
   // ✅ BIEN
   try { }
   catch (Exception ex)
   {
       _logger.LogError(ex, "Error");
       return StatusCode(500, "Error interno");
   }
   ```

## 🛠️ Configuración Avanzada

### Cambiar Nivel de Log

En `appsettings.json`:

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Debug",  // Cambiar a Debug para más detalle
      "Override": {
        "Microsoft": "Warning"
      }
    }
  }
}
```

### Agregar Más Información

```json
{
  "Serilog": {
    "Enrich": [
      "FromLogContext",
      "WithMachineName",
      "WithThreadId",
      "WithEnvironmentName"
    ]
  }
}
```

### Múltiples Destinos

Puedes escribir logs en múltiples lugares:

```json
{
  "WriteTo": [
    { "Name": "File", "Args": { "path": "Logger/log-.txt" } },
    { "Name": "Console" },
    { "Name": "Seq", "Args": { "serverUrl": "http://localhost:5341" } }
  ]
}
```

## 📚 Recursos Adicionales

- [Serilog Documentation](https://serilog.net/)
- [Best Practices for Logging](https://serilog.net/best-practices/)
- [Structured Logging Concepts](https://messagetemplates.org/)

---

**¡Sistema de logging configurado y listo para usar!** 📝

Los logs se guardan automáticamente en `Api/Logger/` con rotación diaria.

