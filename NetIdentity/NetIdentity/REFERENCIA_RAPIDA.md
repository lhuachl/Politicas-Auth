# ?? Referencia Rápida - Sistema de Autenticación

## ?? Tabla de Contenidos
1. [Login/Logout](#loginlogout)
2. [Proteger Controladores](#proteger-controladores)
3. [Inyección de Dependencias](#inyección-de-dependencias)
4. [Verificar Permisos](#verificar-permisos)
5. [Acceder a Datos del Usuario](#acceder-a-datos-del-usuario)

---

## Login/Logout

### Mostrar Formulario de Login
```html
<a asp-controller="Account" asp-action="Login">Iniciar Sesión</a>
```

### Mostrar Formulario de Registro
```html
<a asp-controller="Account" asp-action="Register">Registrarse</a>
```

### Cerrar Sesión
```html
<form method="post" asp-controller="Account" asp-action="Logout">
    <button type="submit">Cerrar Sesión</button>
</form>
```

---

## Proteger Controladores

### Opción 1: Solo Autenticados
```csharp
[Authorize]
public IActionResult MyAction()
{
    return View();
}
```

### Opción 2: Solo Admins
```csharp
[Authorize(Policy = "SoloAdmin")]
public IActionResult AdminPanel()
{
    return View();
}
```

### Opción 3: Múltiples Roles
```csharp
[Authorize(Policy = "AdminOUsuario")]
public IActionResult ProtectedArea()
{
    return View();
}
```

### Opción 4: Por Edad
```csharp
[Authorize(Policy = "menoresEdad")]
public IActionResult ContentForKids()
{
    return View();
}
```

### Opción 5: Por Género
```csharp
[Authorize(Policy = "SoloMasculino")]
public IActionResult MenOnly()
{
    return View();
}
```

### Opción 6: Público (Sin Protección)
```csharp
[AllowAnonymous]
public IActionResult PublicPage()
{
    return View();
}
```

---

## Inyección de Dependencias

### En Constructor
```csharp
private readonly IUserAuthorizationService _authService;
private readonly UserManager<ApplicationUser> _userManager;
private readonly ILogger<MyController> _logger;

public MyController(
    IUserAuthorizationService authService,
    UserManager<ApplicationUser> userManager,
    ILogger<MyController> logger)
{
    _authService = authService;
    _userManager = userManager;
    _logger = logger;
}
```

### Ejemplo de Uso
```csharp
public async Task<IActionResult> MyAction()
{
    var user = await _userManager.GetUserAsync(User);
    var age = _authService.GetUserAge(user);
    var perms = await _authService.GetUserPermissionsAsync(user);
    
    _logger.LogInformation($"Usuario: {user.Email}, Edad: {age}");
    
    return View();
}
```

---

## Verificar Permisos

### En Controlador

#### Es Admin?
```csharp
var user = await _userManager.GetUserAsync(User);
bool isAdmin = await _authService.IsAdminAsync(user);
```

#### Edad del Usuario?
```csharp
int age = _authService.GetUserAge(user);
if (age < 18)
{
    // Acciones para menores
}
```

#### Género del Usuario?
```csharp
bool isMasculino = _authService.IsUserGenero(user, "M");
bool isFemenino = _authService.IsUserGenero(user, "F");
```

#### Permisos del Usuario?
```csharp
var perms = await _authService.GetUserPermissionsAsync(user);
if (perms.Contains("manage_users"))
{
    // Mostrar opciones de administración
}
```

---

## En Vista (Razor)

### Verificar si está Autenticado
```razor
@if (User.Identity?.IsAuthenticated == true)
{
    <p>Bienvenido, @User.Identity.Name</p>
}
else
{
    <a asp-controller="Account" asp-action="Login">Login</a>
}
```

### Verificar si es Admin
```razor
@if (User.IsInRole("Admin"))
{
    <a href="/admin">Panel Admin</a>
}
```

### Verificar Claim
```razor
@{
    var edad = User.FindFirst("FechaNacimiento")?.Value;
}
<p>Fecha de nacimiento: @edad</p>
```

### Con Seguridad (Null-safe)
```razor
@{
    var claims = User.Claims.Where(c => c.Type == "Genero").FirstOrDefault();
    var genero = claims?.Value ?? "No especificado";
}
<p>Género: @genero</p>
```

---

## Acceder a Datos del Usuario

### Obtener Usuario Actual
```csharp
var user = await _userManager.GetUserAsync(User);
```

### Acceder a Propiedades
```csharp
string email = user.Email;
string nombre = user.NombreCompleto;
DateTime fechaNac = user.FechaNacimiento;
string genero = user.genero;
```

### Obtener Roles
```csharp
var roles = await _userManager.GetRolesAsync(user);
foreach (var role in roles)
{
    Console.WriteLine($"Rol: {role}");
}
```

### Obtener Claims
```csharp
var claims = await _userManager.GetClaimsAsync(user);
foreach (var claim in claims)
{
    Console.WriteLine($"{claim.Type}: {claim.Value}");
}
```

---

## ?? Ejemplos Completos

### Ejemplo 1: Dashboard Personalizado
```csharp
[Authorize(Policy = "AdminOUsuario")]
public async Task<IActionResult> Dashboard()
{
    var user = await _userManager.GetUserAsync(User);
    var isAdmin = await _authService.IsAdminAsync(user);
    var perms = await _authService.GetUserPermissionsAsync(user);
    
    ViewBag.IsAdmin = isAdmin;
    ViewBag.Permissions = perms;
    
    return View(user);
}
```

### Ejemplo 2: Validación de Acceso en Controlador
```csharp
[Authorize]
public async Task<IActionResult> EditProfile(string userId)
{
    var currentUser = await _userManager.GetUserAsync(User);
    bool isAdmin = await _authService.IsAdminAsync(currentUser);
    
    // Solo admin o el mismo usuario pueden editar
    if (currentUser.Id != userId && !isAdmin)
    {
        return Forbid();
    }
    
    var user = await _userManager.FindByIdAsync(userId);
    return View(user);
}
```

### Ejemplo 3: Logging de Actividades
```csharp
[Authorize]
public async Task<IActionResult> SensitiveAction()
{
    var user = await _userManager.GetUserAsync(User);
    _logger.LogWarning(
        "Usuario {Email} accedió a acción sensible", 
        user?.Email
    );
    
    return View();
}
```

---

## ?? Configuraciones Comunes

### En Program.cs

#### Cambiar ruta de login
```csharp
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Auth/Login"; // cambiar ruta
});
```

#### Cambiar tiempo de expiración
```csharp
builder.Services.ConfigureApplicationCookie(options =>
{
    options.ExpireTimeSpan = TimeSpan.FromHours(1); // 1 hora
});
```

#### Requerir email confirmado
```csharp
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = true; // activar
});
```

---

## ?? Errores Comunes

### Error 1: "No tenant specified"
**Solución:** Verificar que `ApplicationDbContext` esté registrado

### Error 2: Atributo [Authorize] no funciona
**Solución:** Verificar que `app.UseAuthentication()` esté en `Program.cs`

### Error 3: Usuario no tiene claims
**Solución:** Verificar que se agregaron en el registro

### Error 4: Política no reconocida
**Solución:** Verificar que esté configurada en `Program.cs`

---

## ?? Checklist de Implementación

- [ ] Usuarios pueden registrarse
- [ ] Usuarios pueden iniciar sesión
- [ ] Usuarios pueden cerrar sesión
- [ ] Las contraseñas requieren complejidad
- [ ] Las políticas se aplican correctamente
- [ ] Los roles se asignan correctamente
- [ ] Se pueden ver los permisos del usuario
- [ ] Se loguean las actividades importantes
- [ ] Las vistas protegidas se redirigen a login
- [ ] La página de acceso denegado funciona

---

## ?? Documentación Completa

- Ver `DOCUMENTATION.md` para documentación completa
- Ver `RUTAS_Y_PRUEBAS.md` para rutas y plan de pruebas
