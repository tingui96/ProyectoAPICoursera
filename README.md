# User Management API

API REST para gestión de usuarios desarrollada en **ASP.NET Core (.NET 10)** como proyecto final del curso de Coursera.

## Características

- **CRUD completo**: GET, POST, PUT y DELETE para usuarios
- **Validación de datos**: mediante `DataAnnotations` en los modelos
- **Middleware de logging**: registra método, ruta, código de respuesta y tiempo de cada petición
- **Middleware de autenticación**: protege los endpoints con API Key (`X-Api-Key` header)
- **Swagger UI**: documentación interactiva disponible en la raíz (`/`)

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Ejecutar el proyecto

```bash
dotnet run
```

Luego abre `http://localhost:5000` para ver la interfaz de Swagger.

## Autenticación

Todos los endpoints de `/api/*` requieren el header:

```
X-Api-Key: coursera-api-key-2024
```

## Endpoints

| Método | Ruta                  | Descripción                  |
|--------|-----------------------|------------------------------|
| GET    | `/api/users`          | Obtener todos los usuarios   |
| GET    | `/api/users/{id}`     | Obtener usuario por ID       |
| POST   | `/api/users`          | Crear un nuevo usuario       |
| PUT    | `/api/users/{id}`     | Actualizar usuario existente |
| DELETE | `/api/users/{id}`     | Eliminar usuario             |

## Ejemplo de uso

### Crear usuario
```bash
curl -X POST http://localhost:5000/api/users \
  -H "Content-Type: application/json" \
  -H "X-Api-Key: coursera-api-key-2024" \
  -d '{"name":"Ana García","email":"ana@example.com","age":28,"role":"user"}'
```

### Obtener todos los usuarios
```bash
curl http://localhost:5000/api/users \
  -H "X-Api-Key: coursera-api-key-2024"
```

## Estructura del proyecto

```
├── Controllers/
│   └── UsersController.cs       # Endpoints CRUD
├── Middleware/
│   ├── ApiKeyAuthMiddleware.cs  # Autenticación por API Key
│   └── RequestLoggingMiddleware.cs # Logging de peticiones
├── Models/
│   ├── User.cs                  # Modelo principal con validaciones
│   └── UpdateUserRequest.cs     # DTO para actualizaciones parciales
├── Services/
│   ├── IUserService.cs          # Interfaz del servicio
│   └── UserService.cs           # Implementación en memoria
└── Program.cs                   # Configuración de la aplicación
```
