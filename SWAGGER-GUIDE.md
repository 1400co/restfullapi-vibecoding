# Guía de Swagger UI - DummyApiRest

## 📖 Introducción

Swagger UI está completamente configurado con soporte para autenticación JWT, permitiéndote probar todos los endpoints directamente desde el navegador.

## 🚀 Acceder a Swagger UI

### 1. Ejecutar la API

```bash
cd Api
dotnet run
```

### 2. Abrir Swagger UI

Una vez que la API esté corriendo, abre tu navegador y navega a:

```
https://localhost:5001/swagger
```

O también:

```
http://localhost:5000/swagger
```

## 🔐 Autenticación JWT en Swagger

### Paso 1: Realizar Login

1. En Swagger UI, busca el endpoint **POST /api/auth/login**
2. Haz clic en "Try it out"
3. Ingresa las credenciales de prueba:

```json
{
  "username": "admin",
  "password": "admin123"
}
```

4. Haz clic en "Execute"
5. **Copia el token** de la respuesta (el valor del campo `token`)

### Paso 2: Autorizar en Swagger

1. En la parte superior derecha de Swagger UI, verás un botón **"Authorize" 🔓**
2. Haz clic en él
3. En el campo de texto, ingresa: `Bearer {tu_token_aquí}`
   - **IMPORTANTE**: Debe incluir la palabra "Bearer" seguida de un espacio y luego tu token
   - Ejemplo: `Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...`
4. Haz clic en "Authorize"
5. Cierra el diálogo
6. Ahora el candado cambiará a **🔒** indicando que estás autenticado

### Paso 3: Probar Endpoints Protegidos

1. Busca el endpoint **GET /api/auth/me**
2. Haz clic en "Try it out"
3. Haz clic en "Execute"
4. Deberías ver tu información de usuario en la respuesta

## 📋 Características de Swagger UI

### Exploración de API

- **Documentación Automática**: Todos los endpoints están documentados automáticamente
- **Modelos/Schemas**: Ver la estructura de los DTOs y modelos
- **Códigos de Respuesta**: Ver todos los códigos HTTP posibles para cada endpoint

### Pruebas Interactivas

- **Try it out**: Probar cualquier endpoint directamente desde el navegador
- **Ejemplos**: Ver ejemplos de request/response
- **Validación**: Validación automática de campos requeridos

### Documentación XML

Los comentarios XML en el código se reflejan en Swagger:

```csharp
/// <summary>
/// Este comentario aparece en Swagger UI
/// </summary>
/// <param name="id">Descripción del parámetro</param>
/// <returns>Descripción de lo que retorna</returns>
[HttpGet("{id}")]
public IActionResult GetById(int id)
{
    // ...
}
```

## 🎨 Interfaz de Swagger

### Secciones Principales

1. **Header**: Título y descripción de la API
2. **Schemas**: Modelos de datos (DTOs, entities)
3. **Endpoints**: Agrupados por controlador
   - **GET** (azul): Obtener datos
   - **POST** (verde): Crear datos
   - **PUT** (naranja): Actualizar datos
   - **DELETE** (rojo): Eliminar datos

### Para cada Endpoint

- **Summary**: Descripción breve
- **Parameters**: Parámetros de entrada
- **Request Body**: Estructura del cuerpo de la petición (para POST/PUT)
- **Responses**: Posibles respuestas con ejemplos
- **Execute**: Botón para probar el endpoint

## 💡 Tips y Trucos

### 1. Renovar Token Expirado

Si tu token expira (después de 60 minutos):
1. Ejecuta el endpoint `/api/auth/login` nuevamente
2. Copia el nuevo token
3. Vuelve a hacer clic en "Authorize"
4. Reemplaza el token anterior con el nuevo

### 2. Probar sin Autenticación

Para endpoints que no requieren autenticación:
- Simplemente haz clic en "Authorize" y luego en "Logout"
- O prueba los endpoints directamente sin autorizar

### 3. Ver Request Completo

Después de ejecutar un endpoint, puedes ver:
- **Request URL**: La URL completa generada
- **cURL**: El comando cURL equivalente
- **Request Headers**: Los headers enviados
- **Response**: La respuesta completa del servidor

### 4. Copiar cURL

Swagger genera automáticamente el comando cURL:
1. Después de ejecutar un endpoint
2. Busca la sección "Curl"
3. Copia el comando para usarlo en terminal

## 🔧 Personalización de Swagger

### Cambiar el Título

En `Program.cs`:

```csharp
options.SwaggerDoc("v1", new OpenApiInfo
{
    Title = "Mi API Personalizada",
    Version = "v2",
    Description = "Mi descripción personalizada"
});
```

### Agregar Información de Contacto

```csharp
Contact = new OpenApiContact
{
    Name = "Tu Nombre",
    Email = "tu@email.com",
    Url = new Uri("https://tuwebsite.com")
}
```

### Cambiar la Ruta de Swagger

En `Program.cs`:

```csharp
app.UseSwaggerUI(options =>
{
    options.RoutePrefix = "api-docs"; // Cambiar de /swagger a /api-docs
});
```

## 🐛 Troubleshooting

### Swagger no carga

**Problema**: La página de Swagger no se muestra

**Soluciones**:
1. Verifica que estás en modo Development
2. Asegúrate de estar accediendo a la URL correcta: `/swagger`
3. Revisa que no haya errores de compilación

### 401 Unauthorized en endpoints protegidos

**Problema**: Recibes 401 aunque ingresaste el token

**Soluciones**:
1. Verifica que incluiste "Bearer " antes del token
2. Comprueba que el token no haya expirado
3. Asegúrate de hacer clic en "Authorize" después de pegar el token

### Token no válido

**Problema**: El token es rechazado

**Soluciones**:
1. Genera un nuevo token haciendo login nuevamente
2. Copia el token completo (sin espacios adicionales)
3. Verifica que la SecretKey en appsettings.json no haya cambiado

### XML Comments no aparecen

**Problema**: Los comentarios XML no se muestran en Swagger

**Soluciones**:
1. Verifica que `GenerateDocumentationFile` esté en `true` en el `.csproj`
2. Recompila la solución: `dotnet build`
3. Reinicia la API

## 📊 Ejemplo de Flujo Completo

### 1. Login y Obtener Token
```
POST /api/auth/login
{
  "username": "admin",
  "password": "admin123"
}
```
✅ Respuesta: Copia el `token`

### 2. Autorizar
- Clic en "Authorize" 🔓
- Pegar: `Bearer {token}`
- Clic en "Authorize"

### 3. Probar Endpoint Protegido
```
GET /api/auth/me
```
✅ Respuesta: Información del usuario

### 4. Crear tus propios endpoints
```csharp
[HttpGet]
[Authorize]
public IActionResult MiEndpoint()
{
    return Ok("Protegido con JWT!");
}
```

## 📚 Recursos Adicionales

- [Swagger Official Documentation](https://swagger.io/docs/)
- [Swashbuckle.AspNetCore GitHub](https://github.com/domaindrivendev/Swashbuckle.AspNetCore)
- [OpenAPI Specification](https://spec.openapi.org/oas/latest.html)

---

**¡Swagger UI completamente configurado!** 🎉

Ahora puedes probar tu API de manera visual e interactiva sin necesidad de usar Postman o cURL.

