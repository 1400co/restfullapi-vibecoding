# 🚀 Swagger - Inicio Rápido

## ⚡ 3 Pasos para Probar tu API

### 1️⃣ Iniciar la API

```bash
cd Api
dotnet run
```

Espera ver:
```
✅ info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
```

### 2️⃣ Abrir Swagger

En tu navegador, ve a:
```
https://localhost:5001/swagger
```

### 3️⃣ Probar con JWT

```
┌─────────────────────────────────────────────────────────────┐
│  Swagger UI - DummyApiRest                        🔓 Authorize │
├─────────────────────────────────────────────────────────────┤
│                                                               │
│  Auth                                                         │
│  ├─ POST /api/auth/login          ⬅️ PASO 1: Login aquí     │
│  │   ┌───────────────────────────────────────────────┐      │
│  │   │ {                                              │      │
│  │   │   "username": "admin",                         │      │
│  │   │   "password": "admin123"                       │      │
│  │   │ }                                              │      │
│  │   └───────────────────────────────────────────────┘      │
│  │   ✅ Respuesta: { "token": "eyJhbGc..." }                │
│  │                                                           │
│  └─ GET /api/auth/me              ⬅️ PASO 3: Probar aquí   │
│                                                               │
│  🔒 PASO 2: Clic en "Authorize" arriba ⬆️                   │
│     Pegar: Bearer {tu_token}                                 │
│                                                               │
└─────────────────────────────────────────────────────────────┘
```

## 📋 Flujo Completo

```
1. 🔵 POST /api/auth/login (público)
   ├─ Input: username + password
   └─ Output: TOKEN ✅

2. 🔓 Clic en botón "Authorize"
   ├─ Input: Bearer {TOKEN}
   └─ Estás autenticado! 🔒

3. 🟢 GET /api/auth/me (protegido)
   ├─ Headers: Authorization: Bearer {TOKEN}
   └─ Output: Información del usuario ✅

4. 🔵 Cualquier endpoint protegido
   └─ Usará automáticamente el token configurado
```

## 🎯 Usuarios de Prueba

| Usuario | Contraseña | Rol |
|---------|------------|-----|
| admin   | admin123   | Administrador |
| user    | user123    | Usuario normal |

## 🔥 Ejemplo Visual

### Antes de Autorizar (🔓)
```
POST /api/auth/login     ✅ Funciona (público)
GET /api/auth/me         ❌ 401 Unauthorized
```

### Después de Autorizar (🔒)
```
POST /api/auth/login     ✅ Funciona
GET /api/auth/me         ✅ Funciona
GET /api/cualquier       ✅ Funciona
```

## 💡 Tips Rápidos

### Token Expirado?
```
1. Login nuevamente → Nuevo token
2. Authorize → Reemplazar token
3. Listo! ✅
```

### Ver Request cURL?
```
1. Ejecuta cualquier endpoint
2. Scroll down
3. Copia el comando "Curl" 📋
```

### Logout?
```
1. Clic en "Authorize"
2. Clic en "Logout"
3. Ahora estás desautenticado 🔓
```

## 🎨 Colores en Swagger

- **🔵 Azul (GET)**: Obtener datos
- **🟢 Verde (POST)**: Crear/Login
- **🟠 Naranja (PUT)**: Actualizar
- **🔴 Rojo (DELETE)**: Eliminar
- **🔓 Abierto**: Sin autenticación
- **🔒 Cerrado**: Autenticado con JWT

## ⚠️ Troubleshooting Rápido

**❌ 401 Unauthorized**
```
✅ Solución: Hacer clic en "Authorize" y pegar el token
```

**❌ Token inválido**
```
✅ Solución: Hacer login nuevamente y obtener nuevo token
```

**❌ Swagger no carga**
```
✅ Solución: Verificar que la API esté corriendo en modo Development
```

## 📚 Más Información

- **Guía Completa**: Ver [SWAGGER-GUIDE.md](SWAGGER-GUIDE.md)
- **JWT Info**: Ver [JWT-AUTH-GUIDE.md](JWT-AUTH-GUIDE.md)
- **README**: Ver [README.md](README.md)

---

**¡Empieza a probar tu API en segundos!** ⚡

