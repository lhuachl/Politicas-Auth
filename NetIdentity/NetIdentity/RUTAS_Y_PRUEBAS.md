## Guía de Rutas Disponibles

### 1. Autenticación (Public)

| Ruta | Método | Descripción |
|------|--------|-------------|
| `GET /Account/Login` | GET | Mostrar formulario de login |
| `POST /Account/Login` | POST | Procesar login |
| `GET /Account/Register` | GET | Mostrar formulario de registro |
| `POST /Account/Register` | POST | Procesar registro |
| `POST /Account/Logout` | POST | Cerrar sesión |
| `GET /Account/AccessDenied` | GET | Página de acceso denegado |

### 2. Home (Públicas)

| Ruta | Requisito | Descripción |
|------|-----------|-------------|
| `GET /` | Público | Página de inicio |
| `GET /Home/Privacy` | `[Authorize]` | Información privada |
| `GET /Home/Error` | Público | Página de error |

### 3. Políticas de Acceso (Protegidas)

| Ruta | Política | Descripción |
|------|---------|-------------|
| `GET /Policies/AdminOnly` | `SoloAdmin` | Solo para administradores |
| `GET /Policies/ContentForMinors` | `menoresEdad` | Solo menores de 18 años |
| `GET /Policies/ContentForMasculino` | `SoloMasculino` | Solo género masculino |
| `GET /Policies/ContentForFemenino` | `SoloFemenino` | Solo género femenino |
| `GET /Policies/UserDashboard` | `AdminOUsuario` | Admin o usuarios registrados |
| `GET /Policies/MyProfile` | `[Authorize]` | Perfil del usuario autenticado |
| `GET /Policies/PublicInfo` | `[AllowAnonymous]` | Información pública del sistema |

---

## Pruebas de Acceso

### Prueba 1: Acceso como Admin
```
1. Ir a /Account/Login
2. Email: admin@test.com
3. Contraseña: Admin123!
4. Ir a /Policies/AdminOnly (Debe funcionar)
5. Ir a /Policies/ContentForMinors (Debe denegar - no es menor)
```

### Prueba 2: Acceso como Menor (Masculino)
```
1. Ir a /Account/Login
2. Email: menor@test.com
3. Contraseña: Menor123!
4. Ir a /Policies/ContentForMinors (Debe funcionar)
5. Ir a /Policies/AdminOnly (Debe denegar)
6. Ir a /Policies/ContentForMasculino (Debe funcionar)
7. Ir a /Policies/ContentForFemenino (Debe denegar)
```

### Prueba 3: Acceso como Mayor (Femenino)
```
1. Ir a /Account/Login
2. Email: mayor@test.com
3. Contraseña: Mayor123!
4. Ir a /Policies/ContentForFemenino (Debe funcionar)
5. Ir a /Policies/ContentForMasculino (Debe denegar)
6. Ir a /Policies/ContentForMinors (Debe denegar - no es menor)
```

### Prueba 4: Acceso como Moderador (Otro género)
```
1. Ir a /Account/Login
2. Email: moderador@test.com
3. Contraseña: Moderador123!
4. Ir a /Policies/AdminOnly (Debe denegar)
5. Ir a /Policies/UserDashboard (Debe funcionar - rol Usuario/Moderador)
```

### Prueba 5: Sin autenticación
```
1. Ir a / (Debe mostrar opciones de login/registro)
2. Ir a /Account/AccessDenied (Debe permitir)
3. Ir a /Policies/PublicInfo (Debe permitir)
4. Ir a /Policies/AdminOnly (Debe redirigir a login)
```

---

## Configuración de Roles y Políticas

### Roles Disponibles
- `Admin` - Acceso total al sistema
- `Moderador` - Gestión de contenido
- `Usuario` - Acceso a funciones básicas

### Claims Disponibles
- `FechaNacimiento` - Formato: yyyy-MM-dd
- `Genero` - Valores: M (Masculino), F (Femenino), O (Otro)

### Políticas de Autorización

1. **SoloAdmin**
   - Requisito: Rol "Admin"
   - Uso: `[Authorize(Policy = "SoloAdmin")]`

2. **AdminOUsuario**
   - Requisito: Rol "Admin" O "Usuario"
   - Uso: `[Authorize(Policy = "AdminOUsuario")]`

3. **menoresEdad**
   - Requisito: Edad < 18 años
   - Uso: `[Authorize(Policy = "menoresEdad")]`

4. **SoloMasculino**
   - Requisito: Género = M
   - Uso: `[Authorize(Policy = "SoloMasculino")]`

5. **SoloFemenino**
   - Requisito: Género = F
   - Uso: `[Authorize(Policy = "SoloFemenino")]`

6. **MasculinoOFemenino**
   - Requisito: Género = M O F
   - Uso: `[Authorize(Policy = "MasculinoOFemenino")]`

7. **TodosLosGeneros**
   - Requisito: Género = M, F O O
   - Uso: `[Authorize(Policy = "TodosLosGeneros")]`

---

## Estructura de Carpetas del Proyecto

```
NetIdentity/
??? Controllers/
?   ??? AccountController.cs       ? Login, Register, Logout
?   ??? HomeController.cs          ? Inicio, Privacy
?   ??? PoliciesController.cs      ? Ejemplos de políticas
?   ??? ...otros
??? Models/
?   ??? ApplicationUser.cs         ? Usuario personalizado
?   ??? ErrorViewModel.cs
??? Services/
?   ??? IUserAuthorizationService.cs   ? Interfaz
?   ??? UserAuthorizationService.cs    ? Implementación
??? Data/
?   ??? ApplicationDbContext.cs    ? DbContext
?   ??? SeedData.cs                ? Datos iniciales
?   ??? Migrations/                ? Migraciones
??? Authorization/
?   ??? GeneroRequirement.cs       ? Requisito personalizado
?   ??? GeneroAuthorizationHandler.cs  ? Handler
??? Views/
?   ??? Account/
?   ?   ??? Login.cshtml           ?
?   ?   ??? Register.cshtml        ?
?   ?   ??? AccessDenied.cshtml    ?
?   ??? Home/
?   ?   ??? Index.cshtml           ?
?   ?   ??? Privacy.cshtml
?   ??? Policies/
?   ?   ??? AdminOnly.cshtml       ?
?   ?   ??? ContentForMinors.cshtml    ?
?   ?   ??? MyProfile.cshtml       ?
?   ?   ??? UserDashboard.cshtml   ?
?   ?   ??? ContentForMasculino.cshtml ?
?   ?   ??? ContentForFemenino.cshtml  ?
?   ?   ??? PublicInfo.cshtml      ?
?   ??? Shared/
?       ??? _Layout.cshtml
?       ??? _LoginPartial.cshtml
??? Program.cs                     ? Configuración principal
??? appsettings.json              ? Conexión BD

```

---

## Principios Implementados

### ? DRY (Don't Repeat Yourself)
- Lógica de autorización en `IUserAuthorizationService`
- Políticas centralizadas en `Program.cs`
- Handlers reutilizables

### ? SOLID
- **S**ingle Responsibility: Cada servicio una responsabilidad
- **O**pen/Closed: Fácil de extender
- **L**iskov Substitution: Implementaciones intercambiables
- **I**nterface Segregation: Interfaces específicas
- **D**ependency Inversion: Inyección de dependencias

### ? Inyección de Dependencias
- `IUserAuthorizationService` registrada en `Program.cs`
- `UserManager<ApplicationUser>` inyectado en controladores
- `ILogger<T>` para logging

---

## Cómo Extender el Sistema

### 1. Agregar Nueva Política

```csharp
// En Program.cs
options.AddPolicy("MiPolitica", policy =>
    policy.RequireAssertion(context => {
        // Lógica aquí
        return true;
    }));
```

### 2. Agregar Nuevo Role

```csharp
// En SeedData.cs
string[] roleNames = { "Admin", "Usuario", "Moderador", "MiRol" };
```

### 3. Usar en Controlador

```csharp
[Authorize(Policy = "MiPolitica")]
public IActionResult MiAccion()
{
    return View();
}
```

---

## Migración de Base de Datos

```bash
# Ver migraciones pendientes
dotnet ef migrations list

# Crear nueva migración
dotnet ef migrations add NombreMigracion

# Aplicar migraciones
dotnet ef database update

# Revertir última migración
dotnet ef database update <nombre_migracion_anterior>
```

---

## Variables de Entorno

En `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=NetIdentityDb;Trusted_Connection=true;"
  }
}
```

---

## Próximas Mejoras Sugeridas

1. ? Autenticación Multi-Factor (MFA)
2. ? Integración OAuth2/OIDC
3. ? Auditoría detallada de acciones
4. ? Restricciones por IP
5. ? Recuperación de contraseña
6. ? Confirmación de email
7. ? Dashboard administrativo completo

---

**Generado por:** Sistema de Autenticación y Autorización
**Versión:** 1.0
**Fecha:** 2024
