# Guía de Autenticación JWT - DummyApiRest

## 📋 Descripción General

Se ha implementado autenticación JWT (JSON Web Token) en la API siguiendo Clean Architecture. La implementación incluye generación de tokens, validación y protección de endpoints.

## 🏗️ Estructura de Archivos Implementados

### Core (Capa de Aplicación)
```
Core/
├── Application/
│   ├── DTOs/
│   │   ├── LoginRequest.cs          # DTO para solicitud de login
│   │   ├── LoginResponse.cs         # DTO para respuesta con token
│   │   └── TokenValidationResult.cs # DTO para validación de tokens
│   ├── Interfaces/
│   │   ├── IAuthService.cs          # Contrato del servicio de autenticación
│   │   └── IJwtService.cs           # Contrato del servicio JWT
│   ├── Services/
│   │   └── AuthService.cs           # Implementación del servicio de autenticación
│   └── Settings/
│       └── JwtSettings.cs           # Configuración de JWT
```

### Infrastructure (Capa de Infraestructura)
```
Infrastructure/
├── Services/
│   └── JwtService.cs                # Implementación del servicio JWT
```

### Api (Capa de Presentación)
```
Api/
├── Controllers/
│   └── AuthController.cs            # Controlador de autenticación
├── appsettings.json                 # Configuración JWT
└── Program.cs                       # Configuración de JWT en pipeline
```

## ⚙️ Configuración

### appsettings.json
```json
{
  "JwtSettings": {
    "SecretKey": "MySuper$ecretKey123!ForJWT@DummyApiRest2025#SecureToken",
    "Issuer": "DummyApiRest",
    "Audience": "DummyApiRestUsers",
    "ExpirationMinutes": 60
  }
}
```

**⚠️ IMPORTANTE**: En producción, la `SecretKey` debe:
- Almacenarse en variables de entorno o Azure Key Vault
- Tener al menos 256 bits (32 caracteres)
- Ser única y compleja

## 🔐 Usuarios de Prueba

Actualmente hay usuarios hardcodeados para demostración:

| Username | Password  | Descripción |
|----------|-----------|-------------|
| admin    | admin123  | Usuario administrador |
| user     | user123   | Usuario normal |

**📝 TODO**: Reemplazar con validación real contra base de datos con contraseñas hasheadas.

## 🚀 Endpoints Disponibles

### 1. Login (POST /api/auth/login)

Autentica un usuario y devuelve un token JWT.

**Request:**
```json
{
  "username": "admin",
  "password": "admin123"
}
```

**Response (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "username": "admin",
  "expiresAt": "2025-10-16T20:30:00Z"
}
```

**Response (401 Unauthorized):**
```json
{
  "message": "Credenciales inválidas"
}
```

### 2. Obtener Usuario Actual (GET /api/auth/me)

Endpoint protegido que retorna información del usuario autenticado.

**Request:**
```
GET /api/auth/me
Authorization: Bearer {token}
```

**Response (200 OK):**
```json
{
  "username": "admin",
  "userId": "guid-here",
  "claims": [
    { "type": "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", "value": "admin" },
    { "type": "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier", "value": "guid" }
  ]
}
```

## 📖 Cómo Usar JWT en tus Controladores

### Proteger un Endpoint

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    // Endpoint protegido - requiere autenticación
    [HttpGet]
    [Authorize]
    public IActionResult GetAll()
    {
        var username = User.Identity?.Name;
        // ... tu código aquí
        return Ok(products);
    }

    // Endpoint público - no requiere autenticación
    [HttpGet("public")]
    [AllowAnonymous]
    public IActionResult GetPublic()
    {
        return Ok(publicProducts);
    }
}
```

### Obtener Información del Usuario Autenticado

```csharp
[HttpGet("profile")]
[Authorize]
public IActionResult GetProfile()
{
    // Obtener el nombre de usuario
    var username = User.Identity?.Name;
    
    // Obtener el ID del usuario
    var userId = User.Claims
        .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
    
    // Obtener todos los claims
    var claims = User.Claims.Select(c => new { c.Type, c.Value });
    
    return Ok(new { username, userId, claims });
}
```

### Agregar Claims Personalizados

En el servicio de autenticación:

```csharp
var additionalClaims = new List<Claim>
{
    new Claim(ClaimTypes.Role, "Admin"),
    new Claim("Department", "IT"),
    new Claim("EmployeeId", "12345")
};

var token = _jwtService.GenerateToken(
    username, 
    userId, 
    additionalClaims
);
```

### Autorización por Roles

```csharp
// Solo usuarios con rol Admin
[Authorize(Roles = "Admin")]
[HttpDelete("{id}")]
public IActionResult Delete(int id)
{
    // ...
}

// Múltiples roles
[Authorize(Roles = "Admin,Manager")]
[HttpPut("{id}")]
public IActionResult Update(int id)
{
    // ...
}
```

## 🧪 Probar con Postman/Thunder Client

### 1. Login
```
POST https://localhost:5001/api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "admin123"
}
```

### 2. Copiar el Token
Copia el valor del campo `token` de la respuesta.

### 3. Usar el Token
```
GET https://localhost:5001/api/auth/me
Authorization: Bearer {pega_aquí_tu_token}
```

## 🔒 Seguridad - Mejores Prácticas

### ✅ Implementado
- ✅ Tokens firmados con HS256
- ✅ Validación de Issuer y Audience
- ✅ Validación de tiempo de expiración
- ✅ ClockSkew = 0 (sin tolerancia de tiempo)

### 📝 TODO - Recomendaciones para Producción
- [ ] Implementar refresh tokens
- [ ] Guardar SecretKey en variables de entorno
- [ ] Implementar validación contra base de datos real
- [ ] Usar hash de contraseñas (BCrypt/Argon2)
- [ ] Implementar rate limiting
- [ ] Agregar logging de intentos de login fallidos
- [ ] Implementar blacklist de tokens
- [ ] Agregar CORS específico

## 🛠️ Troubleshooting

### Error: "No authenticationScheme was specified"
**Solución**: Asegúrate de que `UseAuthentication()` esté antes de `UseAuthorization()` en `Program.cs`.

### Error: 401 Unauthorized en endpoint protegido
**Verificar**:
1. El token está en el header: `Authorization: Bearer {token}`
2. El token no ha expirado
3. El token fue generado con la misma SecretKey

### Error: Token expirado
**Solución**: Genera un nuevo token haciendo login nuevamente.

## 📚 Referencias

- [JWT.io](https://jwt.io/) - Decodificar y verificar tokens
- [Microsoft Identity Platform](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/)
- [JWT Best Practices](https://tools.ietf.org/html/rfc8725)

---

**¡Autenticación JWT implementada exitosamente!** 🎉

