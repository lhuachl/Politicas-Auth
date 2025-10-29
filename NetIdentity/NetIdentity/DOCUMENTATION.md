# Documentación del Sistema de Autenticación y Autorización

## Descripción General

Este proyecto implementa un sistema completo de autenticación y autorización basado en ASP.NET Core Identity con políticas de acceso granulares.

## Características Principales

### 1. **Autenticación con Cookies**
- Configuración segura de sesiones
- Tiempo de expiración de 7 días
- Renovación automática de sesión (Sliding Expiration)

### 2. **Modelo de Usuario Personalizado (ApplicationUser)**
```csharp
public class ApplicationUser : IdentityUser
{
    public DateTime FechaNacimiento { get; set; }
    public string? NombreCompleto { get; set; }
    public string genero { get; set; } // M, F, O
}
```

### 3. **Roles Definidos**
- **Admin**: Acceso total al sistema
- **Moderador**: Gestión de contenido
- **Usuario**: Acceso a funciones básicas

### 4. **Políticas de Autorización Implementadas**

| Política | Descripción | Requisitos |
|----------|-------------|-----------|
| `SoloAdmin` | Solo administradores | Rol "Admin" |
| `AdminOUsuario` | Administradores o usuarios | Rol "Admin" o "Usuario" |
| `menoresEdad` | Menores de 18 años | Edad < 18 años |
| `SoloMasculino` | Solo género masculino | Género = M |
| `SoloFemenino` | Solo género femenino | Género = F |
| `MasculinoOFemenino` | Ambos géneros principales | Género = M o F |
| `TodosLosGeneros` | Todos los géneros | M, F, O |

### 5. **Claims Utilizados**
- `FechaNacimiento`: Fecha de nacimiento del usuario
- `Genero`: Género del usuario

## Estructura del Proyecto

```
NetIdentity/
??? Controllers/
?   ??? AccountController.cs       # Login, Register, Logout
?   ??? HomeController.cs          # Página de inicio
?   ??? PoliciesController.cs      # Ejemplo de políticas
?   ??? ...otros controladores
??? Models/
?   ??? ApplicationUser.cs         # Modelo de usuario personalizado
?   ??? ErrorViewModel.cs
??? Services/
?   ??? IAuthorizationService.cs   # Interfaz de autorización
?   ??? AuthorizationService.cs    # Implementación
??? Data/
?   ??? ApplicationDbContext.cs    # DbContext
?   ??? SeedData.cs                # Datos iniciales
?   ??? Migrations/
??? Views/
?   ??? Account/
?   ?   ??? Login.cshtml
?   ?   ??? Register.cshtml
?   ?   ??? AccessDenied.cshtml
?   ??? Policies/                  # Vistas de ejemplo
?   ?   ??? AdminOnly.cshtml
?   ?   ??? ContentForMinors.cshtml
?   ?   ??? MyProfile.cshtml
?   ?   ??? UserDashboard.cshtml
?   ?   ??? ContentForMasculino.cshtml
?   ?   ??? ContentForFemenino.cshtml
?   ?   ??? PublicInfo.cshtml
?   ??? ...
??? Authorization/
?   ??? GeneroRequirement.cs       # Requisito de género
?   ??? GeneroAuthorizationHandler.cs  # Handler
??? Program.cs                     # Configuración
```

## Uso de Servicios (Inyección de Dependencias)

### IAuthorizationService
Servicio centralizado para verificar permisos de usuarios.

```csharp
public interface IAuthorizationService
{
    Task<bool> IsAdminAsync(ApplicationUser user);
    int GetUserAge(ApplicationUser user);
    bool IsUserGenero(ApplicationUser user, string genero);
    Task<List<string>> GetUserPermissionsAsync(ApplicationUser user);
}
```

### Ejemplo de Uso en Controlador

```csharp
public class MyController : Controller
{
    private readonly IAuthorizationService _authService;
    
    public MyController(IAuthorizationService authService)
    {
        _authService = authService;
    }
    
    public async Task<IActionResult> MyAction()
    {
        var user = await _userManager.GetUserAsync(User);
        var age = _authService.GetUserAge(user);
        var perms = await _authService.GetUserPermissionsAsync(user);
        // ...
    }
}
```

## Aplicación de Políticas en Controladores

### Usando Atributo [Authorize]

```csharp
// Solo administradores
[Authorize(Policy = "SoloAdmin")]
public IActionResult AdminPanel() { ... }

// Menores de edad
[Authorize(Policy = "menoresEdad")]
public IActionResult ContentForMinors() { ... }

// Solo género masculino
[Authorize(Policy = "SoloMasculino")]
public IActionResult MasculinoOnly() { ... }

// Cualquier usuario autenticado
[Authorize]
public IActionResult ProtectedContent() { ... }

// Contenido público
[AllowAnonymous]
public IActionResult PublicInfo() { ... }
```

## Usuarios de Prueba

| Email | Contraseña | Rol | Género | Edad |
|-------|-----------|-----|--------|------|
| admin@test.com | Admin123! | Admin | M | 30 |
| menor@test.com | Menor123! | Usuario | M | 15 |
| mayor@test.com | Mayor123! | Usuario | F | 25 |
| moderador@test.com | Moderador123! | Moderador | O | 28 |

## Endpoints de Ejemplo

### Públicos
- `/` - Página de inicio
- `/Policies/PublicInfo` - Información de políticas

### Autenticación
- `/Account/Login` - Iniciar sesión
- `/Account/Register` - Registrarse
- `/Account/Logout` - Cerrar sesión
- `/Account/AccessDenied` - Acceso denegado

### Con Políticas
- `/Policies/AdminOnly` - Solo admin
- `/Policies/ContentForMinors` - Solo menores
- `/Policies/ContentForMasculino` - Solo masculino
- `/Policies/ContentForFemenino` - Solo femenino
- `/Policies/UserDashboard` - Admin o Usuario
- `/Policies/MyProfile` - Cualquier usuario autenticado

## Principios Aplicados

### DRY (Don't Repeat Yourself)
- Lógica de autorización centralizada en `IAuthorizationService`
- Políticas definidas una sola vez en `Program.cs`
- Handlers de autorización reutilizables

### SOLID
- **S**ingle Responsibility: Cada servicio tiene una responsabilidad
- **O**pen/Closed: Fácil de extender sin modificar código existente
- **L**iskov Substitution: Implementaciones intercambiables
- **I**nterface Segregation: Interfaces específicas
- **D**ependency Inversion: Inyección de dependencias

### Seguridad
- Contraseñas con validación fuerte
- Autenticación con cookies seguras
- Tokens de confirmación
- Expiración de sesiones
- Logs de actividades

## Migración de Base de Datos

```bash
# Agregar migración
dotnet ef migrations add NombreMigracion

# Actualizar base de datos
dotnet ef database update
```

## Extensiones Futuras

1. **Autenticación Multifactor (MFA)**
2. **OAuth 2.0 / OpenID Connect**
3. **Autorización basada en atributos**
4. **Auditoría detallada**
5. **Restricciones por IP**
6. **Controles de acceso granulares (ACL)**

## Referencias

- [ASP.NET Core Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity)
- [Authorization in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/introduction)
- [Dependency Injection in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection)
