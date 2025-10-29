using Microsoft.AspNetCore.Identity;
using NetIdentity.Models;

namespace NetIdentity.Services
{
    /// <summary>
    /// Implementación del servicio de autorización de usuario
    /// Principio DRY: Centraliza la lógica de autorización
    /// </summary>
    public class UserAuthorizationService : IUserAuthorizationService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserAuthorizationService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<bool> IsAdminAsync(ApplicationUser user)
        {
            return await _userManager.IsInRoleAsync(user, "Admin");
        }

        public int GetUserAge(ApplicationUser user)
        {
            var age = DateTime.Today.Year - user.FechaNacimiento.Year;
            if (user.FechaNacimiento.Date > DateTime.Today.AddYears(-age))
                age--;
            return age;
        }

        public bool IsUserGenero(ApplicationUser user, string genero)
        {
            return user.genero.Equals(genero, StringComparison.OrdinalIgnoreCase);
        }

        public async Task<List<string>> GetUserPermissionsAsync(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var permissions = new List<string>();

            // Mapear roles a permisos
            foreach (var role in roles)
            {
                permissions.AddRange(role switch
                {
                    "Admin" => new[] { "read", "write", "delete", "manage_users" },
                    "Moderador" => new[] { "read", "write", "manage_comments" },
                    "Usuario" => new[] { "read", "write_own" },
                    _ => new[] { "read" }
                });
            }

            // Agregar permisos basados en edad
            if (GetUserAge(user) < 18)
            {
                permissions.Add("restricted_content");
            }

            return permissions.Distinct().ToList();
        }
    }
}
