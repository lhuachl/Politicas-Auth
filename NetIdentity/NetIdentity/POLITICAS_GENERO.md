# Políticas de Autorización por Género

## Descripción

Este sistema implementa políticas de autorización basadas en el género del usuario registrado. Es simple, escalable y fácil de mantener.

## Componentes

### 1. **GeneroRequirement.cs**
Define el requisito de autorización que acepta uno o más géneros permitidos.

### 2. **GeneroAuthorizationHandler.cs**
Handler que valida si el usuario tiene un género permitido según el claim "Genero".

### 3. **Políticas Predefinidas** (en Program.cs)

- **SoloMasculino**: Solo usuarios con género "Masculino" o "M"
- **SoloFemenino**: Solo usuarios con género "Femenino" o "F"
- **MasculinoOFemenino**: Solo géneros binarios
- **TodosLosGeneros**: Incluye "Masculino", "Femenino" y "Otro"

## Uso

### Aplicar en Controladores

```csharp
[Authorize(Policy = "SoloMasculino")]
public IActionResult MiAccion()
{
    return View();
}
```

### Aplicar en Acciones Específicas

```csharp
public class MiController : Controller
{
    [Authorize(Policy = "SoloFemenino")]
    public IActionResult AccionFemenina()
    {
        return View();
    }

    [Authorize(Policy = "TodosLosGeneros")]
    public IActionResult AccionGeneral()
    {
        return View();
    }
}
```

## Crear Nuevas Políticas

Para agregar nuevas políticas personalizadas, edita `Program.cs`:

```csharp
builder.Services.AddAuthorization(options =>
{
    // Política personalizada para géneros específicos
    options.AddPolicy("MiPoliticaCustom", policy =>
        policy.Requirements.Add(new GeneroRequirement("Masculino", "Femenino", "Otro")));
});
```

## Géneros Soportados

El sistema acepta los siguientes valores en el campo género:
- **Masculino** o **M**
- **Femenino** o **F**
- **Otro** o **O**

Puedes extender fácilmente agregando más valores al enum o campo string.

## Escalabilidad

Para agregar más géneros:

1. Actualiza las opciones del formulario de registro (`Register.cshtml`)
2. Crea nuevas políticas en `Program.cs` según sea necesario
3. El handler automáticamente validará cualquier género que definas

## Ejemplo Completo

```csharp
// En cualquier controlador
[Authorize(Policy = "SoloMasculino")]
public IActionResult DeportesVaroniles()
{
    return View();
}

[Authorize(Policy = "SoloFemenino")]
public IActionResult DeportesFemeniles()
{
    return View();
}

[Authorize(Policy = "TodosLosGeneros")]
public IActionResult DeportesMixtos()
{
    return View();
}
```

## Notas Importantes

- El claim "Genero" se establece automáticamente durante el registro
- Los usuarios deben estar autenticados para que las políticas funcionen
- Si un usuario no tiene el género permitido, será redirigido a `/Account/AccessDenied`
