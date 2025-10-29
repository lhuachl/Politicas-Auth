using Microsoft.AspNetCore.Identity;
using NetIdentity.Models;
using System.Security.Claims;

namespace NetIdentity.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            context.Database.EnsureCreated();

            // Crear roles
            string[] roleNames = { "Admin", "Usuario", "Moderador" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Crear usuario Admin
            if (await userManager.FindByEmailAsync("admin@test.com") == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = "admin@test.com",
                    Email = "admin@test.com",
                    FechaNacimiento = DateTime.Now.AddYears(-30),
                    NombreCompleto = "Administrador Sistema",
                    genero = "M",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                    await userManager.AddClaimAsync(adminUser,
                        new Claim("FechaNacimiento", adminUser.FechaNacimiento.ToString("yyyy-MM-dd")));
                    await userManager.AddClaimAsync(adminUser,
                        new Claim("Genero", adminUser.genero));
                }
            }

            // Crear usuario menor de edad (masculino)
            if (await userManager.FindByEmailAsync("menor@test.com") == null)
            {
                var userMenor = new ApplicationUser
                {
                    UserName = "menor@test.com",
                    Email = "menor@test.com",
                    FechaNacimiento = DateTime.Now.AddYears(-15),
                    NombreCompleto = "Juan Menor",
                    genero = "M",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(userMenor, "Menor123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(userMenor, "Usuario");
                    await userManager.AddClaimAsync(userMenor,
                        new Claim("FechaNacimiento", userMenor.FechaNacimiento.ToString("yyyy-MM-dd")));
                    await userManager.AddClaimAsync(userMenor,
                        new Claim("Genero", userMenor.genero));
                }
            }

            // Crear usuario mayor de edad (femenino)
            if (await userManager.FindByEmailAsync("mayor@test.com") == null)
            {
                var userMayor = new ApplicationUser
                {
                    UserName = "mayor@test.com",
                    Email = "mayor@test.com",
                    FechaNacimiento = DateTime.Now.AddYears(-25),
                    NombreCompleto = "María Mayor",
                    genero = "F",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(userMayor, "Mayor123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(userMayor, "Usuario");
                    await userManager.AddClaimAsync(userMayor,
                        new Claim("FechaNacimiento", userMayor.FechaNacimiento.ToString("yyyy-MM-dd")));
                    await userManager.AddClaimAsync(userMayor,
                        new Claim("Genero", userMayor.genero));
                }
            }

            // Crear usuario moderador (otro género)
            if (await userManager.FindByEmailAsync("moderador@test.com") == null)
            {
                var userModerador = new ApplicationUser
                {
                    UserName = "moderador@test.com",
                    Email = "moderador@test.com",
                    FechaNacimiento = DateTime.Now.AddYears(-28),
                    NombreCompleto = "Alex Moderador",
                    genero = "O",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(userModerador, "Moderador123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(userModerador, "Moderador");
                    await userManager.AddClaimAsync(userModerador,
                        new Claim("FechaNacimiento", userModerador.FechaNacimiento.ToString("yyyy-MM-dd")));
                    await userManager.AddClaimAsync(userModerador,
                        new Claim("Genero", userModerador.genero));
                }
            }
        }
    }
}
