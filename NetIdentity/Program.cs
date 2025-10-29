using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using NetIdentity.Data;
using NetIdentity.Models;
using NetIdentity.Services;
using Microsoft.AspNetCore.Authorization;
using NetIdentity.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Configurar Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Configurar autenticación con cookies
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
});

// Registrar servicios de autorización (Inyección de dependencias)
builder.Services.AddScoped<IUserAuthorizationService, UserAuthorizationService>();

// Registrar el handler de autorización por género
builder.Services.AddSingleton<IAuthorizationHandler, GeneroAuthorizationHandler>();

// Configurar políticas de autorización
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("menoresEdad", policy =>
        policy.RequireAssertion(context =>
        {
            var user = context.User;
            if (user.Identity?.IsAuthenticated == true)
            {
                var birthDateClaim = user.FindFirst("FechaNacimiento");
                if (birthDateClaim != null && DateTime.TryParse(birthDateClaim.Value, out DateTime birthDate))
                {
                    var edad = DateTime.Today.Year - birthDate.Year;
                    if (birthDate.Date > DateTime.Today.AddYears(-edad)) edad--;
                    return edad < 18;
                }
            }
            return false;
        }));

    options.AddPolicy("SoloAdmin", policy => policy.RequireRole("Admin"));

    options.AddPolicy("AdminOUsuario", policy =>
        policy.RequireRole("Admin", "Usuario"));

    // Políticas de género
    options.AddPolicy("SoloMasculino", policy =>
        policy.Requirements.Add(new GeneroRequirement("Masculino", "M")));

    options.AddPolicy("SoloFemenino", policy =>
        policy.Requirements.Add(new GeneroRequirement("Femenino", "F")));

    options.AddPolicy("MasculinoOFemenino", policy =>
        policy.Requirements.Add(new GeneroRequirement("Masculino", "M", "Femenino", "F")));

    options.AddPolicy("TodosLosGeneros", policy =>
        policy.Requirements.Add(new GeneroRequirement("Masculino", "M", "Femenino", "F", "Otro", "O")));
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Inicializar datos de prueba
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await SeedData.Initialize(services);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Agregar autenticación y autorización
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
